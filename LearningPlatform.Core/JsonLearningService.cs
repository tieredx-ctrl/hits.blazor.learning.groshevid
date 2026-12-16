using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace LearningPlatform.Core;

public class JsonLearningService : ILearningService
{
    private readonly string path;
    private readonly object gate = new object();
    private readonly JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
    private PlatformData data;
    public event DataChangedHandler? Changed;

    public JsonLearningService(string path, bool seed = true)
    {
        this.path = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(this.path)!);
        if (File.Exists(this.path))
        {
            try
            {
                data = JsonSerializer.Deserialize<PlatformData>(File.ReadAllText(this.path), options)
                    ?? throw new JsonException("Пустые данные.");
                if (data.SchemaVersion != 1) throw new JsonException("Неизвестная версия данных.");
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("Не удалось прочитать данные. Исходный файл сохранён. Проверьте копию platform.json.bak.", ex);
            }
        }
        else
        {
            data = seed ? SeedData.Create() : new PlatformData();
            Persist(data);
        }
    }

    private T Copy<T>(T value)
    {
        return JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value, options), options)!;
    }

    public PlatformData Read() { lock (gate) { return Copy(data); } }

    private void Persist(PlatformData next)
    {
        string temporary = path + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(next, options));
            if (File.Exists(path)) File.Copy(path, path + ".bak", true);
            File.Move(temporary, path, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

    private T Update<T>(Func<PlatformData, T> action)
    {
        T result;
        lock (gate)
        {
            PlatformData next = Copy(data);
            result = action(next);
            Persist(next);
            data = next;
        }
        DataChangedHandler? handlers = Changed;
        if (handlers != null)
            foreach (DataChangedHandler handler in handlers.GetInvocationList())
                try { handler(); } catch (Exception ex) { Console.Error.WriteLine(ex.Message); }
        return result;
    }

    private static void Validate(object value)
    {
        Validator.ValidateObject(value, new ValidationContext(value), true);
    }

    private static Course FindCourse(PlatformData d, int id)
    {
        return d.Courses.Find(c => c.Id == id) ?? throw new InvalidOperationException("Курс не найден.");
    }

    private static void CheckLearner(PlatformData d, int id)
    {
        if (!d.Learners.Exists(l => l.Id == id)) throw new InvalidOperationException("Выберите существующий профиль.");
    }

    public int SaveCourse(Course course)
    {
        Course input = Copy(course);
        Validate(input);
        if (!Enum.IsDefined(input.Level)) throw new ValidationException("Неверный уровень.");
        input.Color = new[] { "blue", "green", "orange" }.Contains(input.Color) ? input.Color : "blue";
        return Update(d =>
        {
            if (input.Id == 0) { input.Id = d.NextId++; d.Courses.Add(input); }
            else { FindCourse(d, input.Id); d.Courses[d.Courses.FindIndex(c => c.Id == input.Id)] = input; }
            return input.Id;
        });
    }

    public void DeleteCourse(int id)
    {
        Update(d =>
        {
            FindCourse(d, id);
            d.Courses.RemoveAll(c => c.Id == id);
            d.Lessons.RemoveAll(l => l.CourseId == id);
            d.Questions.RemoveAll(q => q.CourseId == id);
            d.Enrollments.RemoveAll(e => e.CourseId == id);
            d.Attempts.RemoveAll(a => a.CourseId == id);
            return true;
        });
    }

    public int SaveLesson(Lesson lesson)
    {
        Lesson input = Copy(lesson);
        Validate(input);
        if (string.IsNullOrWhiteSpace(input.PracticeQuestion) != string.IsNullOrWhiteSpace(input.PracticeAnswer))
            throw new ValidationException("Для практики заполните и вопрос, и ответ либо оставьте оба поля пустыми.");
        return Update(d =>
        {
            FindCourse(d, input.CourseId);
            if (input.Id == 0)
            {
                input.Id = d.NextId++;
                input.Position = d.Lessons.Count(l => l.CourseId == input.CourseId) + 1;
                d.Lessons.Add(input);
            }
            else
            {
                Lesson old = d.Lessons.Find(l => l.Id == input.Id && l.CourseId == input.CourseId)
                    ?? throw new InvalidOperationException("Урок не найден.");
                input.Position = old.Position;
                d.Lessons[d.Lessons.IndexOf(old)] = input;
            }
            return input.Id;
        });
    }

    public void DeleteLesson(int id)
    {
        Update(d =>
        {
            Lesson lesson = d.Lessons.Find(l => l.Id == id) ?? throw new InvalidOperationException("Урок не найден.");
            d.Lessons.Remove(lesson);
            foreach (Enrollment enrollment in d.Enrollments) enrollment.CompletedLessons.Remove(id);
            int position = 1;
            foreach (Lesson remaining in d.Lessons.Where(l => l.CourseId == lesson.CourseId).OrderBy(l => l.Position)) remaining.Position = position++;
            return true;
        });
    }

    public int SaveQuestion(Question question)
    {
        Question input = Copy(question);
        Validate(input);
        if (input.GetOptions().Select(o => o.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() != 3)
            throw new ValidationException("Варианты ответа должны отличаться.");
        return Update(d =>
        {
            FindCourse(d, input.CourseId);
            if (input.Id == 0) { input.Id = d.NextId++; d.Questions.Add(input); }
            else
            {
                int index = d.Questions.FindIndex(q => q.Id == input.Id && q.CourseId == input.CourseId);
                if (index < 0) throw new InvalidOperationException("Вопрос не найден.");
                d.Questions[index] = input;
            }
            return input.Id;
        });
    }

    public void DeleteQuestion(int id)
    {
        Update(d => { if (d.Questions.RemoveAll(q => q.Id == id) == 0) throw new InvalidOperationException("Вопрос не найден."); return true; });
    }

    public int AddLearner(string name)
    {
        Learner learner = new Learner { Name = name.Trim() };
        Validate(learner);
        return Update(d =>
        {
            if (d.Learners.Exists(l => string.Equals(l.Name, learner.Name, StringComparison.OrdinalIgnoreCase)))
                throw new ValidationException("Такой профиль уже существует.");
            learner.Id = d.NextId++; d.Learners.Add(learner); return learner.Id;
        });
    }

    public void DeleteLearner(int id)
    {
        Update(d =>
        {
            CheckLearner(d, id);
            if (d.Learners.Count == 1) throw new InvalidOperationException("Оставьте хотя бы один профиль.");
            d.Learners.RemoveAll(l => l.Id == id);
            d.Enrollments.RemoveAll(e => e.LearnerId == id);
            d.Attempts.RemoveAll(a => a.LearnerId == id);
            return true;
        });
    }

    private static Enrollment EnsureEnrollment(PlatformData d, int learnerId, int courseId)
    {
        CheckLearner(d, learnerId);
        Course course = FindCourse(d, courseId);
        if (!course.IsPublished) throw new InvalidOperationException("Курс пока не опубликован.");
        Enrollment? enrollment = d.Enrollments.Find(e => e.LearnerId == learnerId && e.CourseId == courseId);
        if (enrollment == null)
        {
            enrollment = new Enrollment { LearnerId = learnerId, CourseId = courseId };
            d.Enrollments.Add(enrollment);
        }
        return enrollment;
    }

    public void Enroll(int learnerId, int courseId) { Update(d => { EnsureEnrollment(d, learnerId, courseId); return true; }); }

    public void CompleteLesson(int learnerId, int lessonId)
    {
        Update(d =>
        {
            Lesson lesson = d.Lessons.Find(l => l.Id == lessonId) ?? throw new InvalidOperationException("Урок не найден.");
            EnsureEnrollment(d, learnerId, lesson.CourseId).CompletedLessons.Add(lessonId);
            return true;
        });
    }

    public QuizAttempt SubmitQuiz(int learnerId, int courseId, Dictionary<int, int> answers, List<Question>? expectedQuestions = null)
    {
        return Update(d =>
        {
            EnsureEnrollment(d, learnerId, courseId);
            List<Question> questions = d.Questions.FindAll(q => q.CourseId == courseId);
            if (expectedQuestions != null && JsonSerializer.Serialize(questions) != JsonSerializer.Serialize(expectedQuestions))
                throw new ValidationException("Вопросы изменились во время прохождения. Откройте тест заново.");
            if (questions.Count == 0) throw new InvalidOperationException("В этом курсе пока нет теста.");
            if (answers.Count != questions.Count || questions.Any(q => !answers.ContainsKey(q.Id) || answers[q.Id] < 0 || answers[q.Id] > 2))
                throw new ValidationException("Ответьте на все вопросы. Если тест изменился, откройте его заново.");
            QuizAttempt attempt = new QuizAttempt { Id = d.NextId++, LearnerId = learnerId, CourseId = courseId };
            foreach (Question q in questions)
                attempt.Answers.Add(new AnswerResult { Question = q.Text, Selected = q.GetOptions()[answers[q.Id]], Correct = q.GetOptions()[q.CorrectIndex], IsCorrect = answers[q.Id] == q.CorrectIndex, Explanation = q.Explanation });
            d.Attempts.Add(attempt);
            return Copy(attempt);
        });
    }
}
