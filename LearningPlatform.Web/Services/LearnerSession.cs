using LearningPlatform.Core;
namespace LearningPlatform.Web.Services;

public class LearnerSession
{
    private readonly ILearningService service;
    private int learnerId;
    public event Action? Changed;
    public LearnerSession(ILearningService service) { this.service = service; }
    public int LearnerId
    {
        get
        {
            PlatformData data = service.Read();
            if (!data.Learners.Exists(l => l.Id == learnerId)) learnerId = data.Learners.First().Id;
            return learnerId;
        }
    }
    public void Select(int id)
    {
        if (!service.Read().Learners.Exists(l => l.Id == id)) return;
        learnerId = id; Changed?.Invoke();
    }
}
