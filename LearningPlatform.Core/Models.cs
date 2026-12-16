using System.ComponentModel.DataAnnotations;

namespace LearningPlatform.Core;

public enum CourseLevel { Beginner, Intermediate, Advanced }

public abstract class LearningItem
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите название."), StringLength(100)]
    public string Title { get; set; } = "";
    [Required(ErrorMessage = "Добавьте описание."), StringLength(1000)]
    public string Description { get; set; } = "";
    public abstract string GetSummary();
}

public class Course : LearningItem
{
    public CourseLevel Level { get; set; }
    public string Color { get; set; } = "blue";
    public bool IsPublished { get; set; }
    public override string GetSummary() { return $"Курс · {Labels.Level(Level)}"; }
}

public class Lesson : LearningItem
{
    public int CourseId { get; set; }
    [Required(ErrorMessage = "Добавьте текст урока."), StringLength(20000)]
    public string Content { get; set; } = "";
    [Range(1, 180, ErrorMessage = "Длительность: от 1 до 180 минут.")]
    public int Minutes { get; set; } = 10;
    public int Position { get; set; }
    public string PracticeQuestion { get; set; } = "";
    public string PracticeAnswer { get; set; } = "";
    public override string GetSummary() { return $"Урок {Position} · {Minutes} мин"; }
}

public class Learner
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Укажите имя."), StringLength(80)]
    public string Name { get; set; } = "";
}

public class Question
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    [Required(ErrorMessage = "Напишите вопрос."), StringLength(500)]
    public string Text { get; set; } = "";
    [Required(ErrorMessage = "Заполните вариант 1."), StringLength(200)]
    public string Option1 { get; set; } = "";
    [Required(ErrorMessage = "Заполните вариант 2."), StringLength(200)]
    public string Option2 { get; set; } = "";
    [Required(ErrorMessage = "Заполните вариант 3."), StringLength(200)]
    public string Option3 { get; set; } = "";
    [Range(0, 2)] public int CorrectIndex { get; set; }
    [Required(ErrorMessage = "Добавьте объяснение ответа."), StringLength(1000)]
    public string Explanation { get; set; } = "";
    public string[] GetOptions() { return new[] { Option1, Option2, Option3 }; }
}

public class Enrollment
{
    public int LearnerId { get; set; }
    public int CourseId { get; set; }
    public DateTime StartedAt { get; set; } = DateTime.Now;
    public HashSet<int> CompletedLessons { get; set; } = new HashSet<int>();
}

public class AnswerResult
{
    public string Question { get; set; } = "";
    public string Selected { get; set; } = "";
    public string Correct { get; set; } = "";
    public string Explanation { get; set; } = "";
    public bool IsCorrect { get; set; }
}

public class QuizAttempt
{
    public int Id { get; set; }
    public int LearnerId { get; set; }
    public int CourseId { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
    public List<AnswerResult> Answers { get; set; } = new List<AnswerResult>();
    public int CorrectCount { get { return Answers.Count(a => a.IsCorrect); } }
    public int Percent { get { return Answers.Count == 0 ? 0 : (int)Math.Round(100.0 * CorrectCount / Answers.Count); } }
    public bool Passed { get { return Answers.Count > 0 && CorrectCount * 100 >= Answers.Count * 70; } }
}

public class PlatformData
{
    public int SchemaVersion { get; set; } = 1;
    public int NextId { get; set; } = 1;
    public List<Course> Courses { get; set; } = new List<Course>();
    public List<Lesson> Lessons { get; set; } = new List<Lesson>();
    public List<Learner> Learners { get; set; } = new List<Learner>();
    public List<Question> Questions { get; set; } = new List<Question>();
    public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    public List<QuizAttempt> Attempts { get; set; } = new List<QuizAttempt>();

    public int Progress(int learnerId, int courseId)
    {
        List<Lesson> lessons = Lessons.FindAll(l => l.CourseId == courseId);
        Enrollment? enrollment = Enrollments.Find(e => e.LearnerId == learnerId && e.CourseId == courseId);
        if (lessons.Count == 0 || enrollment == null) return 0;
        return (int)Math.Round(100.0 * lessons.Count(l => enrollment.CompletedLessons.Contains(l.Id)) / lessons.Count);
    }
}

public static class Labels
{
    public static string Level(CourseLevel level)
    {
        if (level == CourseLevel.Beginner) return "Начальный";
        if (level == CourseLevel.Intermediate) return "Средний";
        return "Продвинутый";
    }
}
