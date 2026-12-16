namespace LearningPlatform.Core;

public delegate void DataChangedHandler();

public interface ILearningService
{
    bool UsesBrowserStorage { get; }
    event DataChangedHandler? Changed;
    PlatformData Read();
    int SaveCourse(Course course);
    void DeleteCourse(int id);
    int SaveLesson(Lesson lesson);
    void DeleteLesson(int id);
    int SaveQuestion(Question question);
    void DeleteQuestion(int id);
    int AddLearner(string name);
    void DeleteLearner(int id);
    void Enroll(int learnerId, int courseId);
    void CompleteLesson(int learnerId, int lessonId);
    QuizAttempt SubmitQuiz(int learnerId, int courseId, Dictionary<int, int> answers, List<Question>? expectedQuestions = null);
}
