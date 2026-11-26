namespace Azur.Gameplay.MusicGame;

public class MusicGameResult
{
	public float Score;

	public float MaxScore;

	public int MaxCombo;

	public int PerfectCount;

	public int GoodCount;

	public int BadCount;

	public int WrongCount;

	public int MissCount;

	public void Set(MusicGameResultParam param)
	{
		Score = param.Score;
		MaxScore = param.MaxScore;
		MaxCombo = param.MaxCombo;
		PerfectCount = param.PerfectCount;
		GoodCount = param.GoodCount;
		BadCount = param.BadCount;
		WrongCount = param.WrongCount;
		MissCount = param.MissCount;
	}

	public void Clear()
	{
		Score = 0f;
		MaxScore = 0f;
		MaxCombo = 0;
		PerfectCount = 0;
		GoodCount = 0;
		BadCount = 0;
		WrongCount = 0;
		MissCount = 0;
	}
}
