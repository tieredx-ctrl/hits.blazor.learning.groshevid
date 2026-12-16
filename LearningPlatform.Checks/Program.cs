using LearningPlatform.Core;
using System.ComponentModel.DataAnnotations;

string directory = Path.Combine(Path.GetTempPath(), "LearningPlatformChecks-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(directory);
string file = Path.Combine(directory, "platform.json");
int passed = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new Exception("FAIL: " + name);
    passed++; Console.WriteLine("PASS: " + name);
}
void Reject(Action action, string name)
{
    try { action(); } catch (Exception ex) when (ex is ValidationException || ex is InvalidOperationException || ex is InvalidDataException) { passed++; Console.WriteLine("PASS: " + name); return; }
    throw new Exception("FAIL (ожидался отказ): " + name);
}
try
{
    ILearningService service = new JsonLearningService(file);
    PlatformData initial = service.Read();
    Check(initial.Courses.Count == 3 && initial.Lessons.Count == 9 && initial.Questions.Count == 12, "начальные учебные материалы");
    Check(File.Exists(file), "файл создан при первом запуске");
    int user = initial.Learners[0].Id;
    int course = initial.Courses[0].Id;
    Check(initial.Progress(user, course) == 33, "начальный прогресс 1/3");
    initial.Courses[0].Title = "Повреждено снаружи";
    Check(service.Read().Courses[0].Title == "Основы C#", "снимок не изменяет хранилище");
    int events = 0;
    DataChangedHandler observer = () => events++;
    service.Changed += observer;
    int secondUser = service.AddLearner("Новый учащийся");
    Check(events == 1, "событие после сохранения");
    Reject(() => service.AddLearner("новый УЧАЩИЙСЯ"), "повторное имя без учёта регистра");
    Reject(() => service.AddLearner("  "), "пустой профиль");
    Check(events == 1, "ошибки не вызывают событие");
    service.Enroll(secondUser, course);
    service.Enroll(secondUser, course);
    Check(service.Read().Enrollments.Count(e => e.LearnerId == secondUser && e.CourseId == course) == 1, "повторная запись не создаёт дубликат");
    int lesson = service.Read().Lessons.First(l => l.CourseId == course).Id;
    service.CompleteLesson(secondUser, lesson);
    service.CompleteLesson(secondUser, lesson);
    Check(service.Read().Progress(secondUser, course) == 33, "повторное прохождение не увеличивает прогресс");
    service.CompleteLesson(user, service.Read().Lessons.Last(l => l.CourseId == course).Id);
    Check(service.Read().Progress(user, course) == 67 && service.Read().Progress(secondUser, course) == 33, "профили изолированы по прогрессу");
    Reject(() => service.CompleteLesson(99999, lesson), "неизвестный профиль");
    Reject(() => service.CompleteLesson(user, 99999), "неизвестный урок");

    List<Question> questions = service.Read().Questions.FindAll(q => q.CourseId == course);
    Dictionary<int, int> correct = questions.ToDictionary(q => q.Id, q => q.CorrectIndex);
    int attemptsBefore = service.Read().Attempts.Count;
    Reject(() => service.SubmitQuiz(secondUser, course, new Dictionary<int, int>()), "неполный тест");
    Dictionary<int, int> invalid = new Dictionary<int, int>(correct); invalid[questions[0].Id] = 9;
    Reject(() => service.SubmitQuiz(secondUser, course, invalid), "недопустимый вариант");
    Check(service.Read().Attempts.Count == attemptsBefore, "неполные попытки не сохраняются");
    QuizAttempt attempt = service.SubmitQuiz(secondUser, course, correct);
    Check(attempt.Passed && attempt.Percent == 100 && attempt.CorrectCount == 4, "проверка правильных ответов");
    Dictionary<int, int> wrong = questions.ToDictionary(q => q.Id, q => (q.CorrectIndex + 1) % 3);
    QuizAttempt failed = service.SubmitQuiz(secondUser, course, wrong);
    Check(!failed.Passed && failed.Percent == 0, "неуспешная попытка");
    Check(service.Read().Attempts.Count(a => a.LearnerId == secondUser) == 2, "история повторных попыток");
    Check(!service.Read().Attempts.Any(a => a.LearnerId == user), "попытки не смешиваются между профилями");
    Question changed = service.Read().Questions[0]; changed.Text = "Изменённый вопрос"; service.SaveQuestion(changed);
    Reject(() => service.SubmitQuiz(secondUser, course, correct, questions), "изменённый во время прохождения тест");
    Check(service.Read().Attempts.First().Answers[0].Question != "Изменённый вопрос", "история хранит снимок вопроса");

    int draft = service.SaveCourse(new Course { Title = "Черновик", Description = "Описание" });
    Reject(() => service.Enroll(user, draft), "нельзя записаться на черновик");
    Course draftCourse = service.Read().Courses.Find(c => c.Id == draft)!; draftCourse.IsPublished = true; service.SaveCourse(draftCourse);
    Reject(() => service.SubmitQuiz(user, draft, new Dictionary<int, int>()), "тест без вопросов");
    Reject(() => service.SaveCourse(new Course { Title = "", Description = "Описание" }), "валидация курса на сервере");
    Reject(() => service.SaveCourse(new Course { Title = "Тест", Description = "Описание", Level = (CourseLevel)99 }), "неверный уровень");
    int newLesson = service.SaveLesson(new Lesson { CourseId = draft, Title = "Новый урок", Description = "Описание", Content = "Текст" });
    Lesson editLesson = service.Read().Lessons.Find(l => l.Id == newLesson)!; editLesson.Content = "Другой текст"; service.SaveLesson(editLesson);
    Check(service.Read().Lessons.Find(l => l.Id == newLesson)!.Content == "Другой текст", "создание и изменение урока");
    Reject(() => service.SaveLesson(new Lesson { CourseId = draft, Title = "Неверно", Description = "Описание", Content = "Текст", Minutes = 0 }), "длительность урока");
    Reject(() => service.SaveLesson(new Lesson { CourseId = draft, Title = "Неверно", Description = "Описание", Content = "Текст", PracticeQuestion = "Вопрос" }), "парные поля практики");
    Reject(() => service.SaveLesson(new Lesson { CourseId = 99999, Title = "Неверно", Description = "Описание", Content = "Текст" }), "урок без курса");
    service.CompleteLesson(user, newLesson);
    Check(service.Read().Progress(user, draft) == 100, "прохождение курса из одного урока");
    service.DeleteLesson(newLesson);
    Check(service.Read().Progress(user, draft) == 0 && !service.Read().Enrollments.Any(e => e.CompletedLessons.Contains(newLesson)), "удаление урока очищает прогресс");
    Question duplicate = new Question { CourseId = draft, Text = "Вопрос", Option1 = "Да", Option2 = "да", Option3 = "Нет", Explanation = "Пояснение" };
    Reject(() => service.SaveQuestion(duplicate), "повторяющиеся варианты ответа");
    duplicate.Option2 = "Возможно";
    int newQuestion = service.SaveQuestion(duplicate);
    service.DeleteQuestion(newQuestion);
    Check(!service.Read().Questions.Exists(q => q.Id == newQuestion), "создание и удаление вопроса");
    Reject(() => service.DeleteQuestion(newQuestion), "повторное удаление вопроса");
    Check(File.Exists(file + ".bak"), "предыдущая версия данных сохранена");
    ILearningService restored = new JsonLearningService(file);
    Check(restored.Read().Attempts.Count == service.Read().Attempts.Count && restored.Read().Learners.Count == 2, "данные после перезапуска");
    int eventCount = events; service.Changed -= observer; service.AddLearner("Другой профиль");
    Check(events == eventCount, "отписка от события");
    DataChangedHandler badObserver = () => throw new Exception("Проверка изоляции подписчика");
    service.Changed += badObserver;
    service.AddLearner("Ещё один профиль");
    Check(service.Read().Learners.Exists(l => l.Name == "Ещё один профиль"), "ошибка подписчика не отменяет запись");
    service.Changed -= badObserver;
    service.DeleteLearner(secondUser);
    Check(!service.Read().Attempts.Any(a => a.LearnerId == secondUser) && !service.Read().Enrollments.Any(e => e.LearnerId == secondUser), "удаление профиля со связанными данными");
    service.DeleteCourse(course);
    Check(!service.Read().Courses.Exists(c => c.Id == course) && !service.Read().Lessons.Any(l => l.CourseId == course) && !service.Read().Questions.Any(q => q.CourseId == course) && !service.Read().Enrollments.Any(e => e.CourseId == course), "каскадное удаление курса");
    LearningItem polymorphic = service.Read().Lessons[0];
    Check(polymorphic.GetSummary().StartsWith("Урок"), "полиморфный метод урока");
    string broken = Path.Combine(directory, "broken.json"); File.WriteAllText(broken, "not-json");
    Reject(() => new JsonLearningService(broken), "повреждённые данные не сбрасываются");
    Check(File.ReadAllText(broken) == "not-json", "исходный повреждённый файл сохранён");
    Console.WriteLine($"\nУспешно: {passed} проверок.");
}
finally { Directory.Delete(directory, true); }
