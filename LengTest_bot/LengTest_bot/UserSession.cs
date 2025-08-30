using LengTestBotWebApplication.Dtos;
using LengTestBotWebApplication.Enums;

public class UserSession
{
    public Language Language { get; set; } = Language.English;
    public LanguageLevel CurrentLevel { get; set; } = LanguageLevel.A1;
    public List<AnswerOptionDTO> CurrentAnswers { get; set; } 
    public int CurrentQuestionIndex { get; set; }

    public int CorrectAnswers { get; set; }

    public List<int> AskedQuestionIds { get; set; } = new();

    public DateTime StartTime { get; set; } = DateTime.UtcNow;

    public bool IsExpired => DateTime.UtcNow - StartTime > TimeSpan.FromMinutes(30);

    public bool ShouldAdvance => CorrectAnswers >= 5;

    public bool TryAdvanceLevel()
    {
        if (CurrentLevel == LanguageLevel.C2)
            return false;

        CurrentLevel++;
        CorrectAnswers = 0;
        CurrentQuestionIndex = 0;
        AskedQuestionIds.Clear();
        return true;
    }

    public void Reset()
    {
        CurrentLevel = LanguageLevel.A1;
        CorrectAnswers = 0;
        CurrentQuestionIndex = 0;
        AskedQuestionIds.Clear();
        StartTime = DateTime.UtcNow;
    }
    public bool CheckAnswer(string answered)
    {
        if (answered != "A" || answered != "B" || answered != "C" || answered != "D")
        {
            throw new ArgumentException();
        }
        bool resalt = false;
        switch (answered)
        {
            case "A":
                resalt = CurrentAnswers[0].IsCorrect;
                break;
            case "B":
                resalt= CurrentAnswers[1].IsCorrect;
                break;

            case "C":
                resalt = CurrentAnswers[2].IsCorrect;
                break;

            case "D":
                resalt = CurrentAnswers[3].IsCorrect;
                break;
        }
        CurrentAnswers.Clear();
        return resalt;
    }
}