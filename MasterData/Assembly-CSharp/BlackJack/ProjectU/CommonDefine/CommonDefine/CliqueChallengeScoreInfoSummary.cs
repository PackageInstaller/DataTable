namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeScoreInfoSummary
{
	public int HighestPassLevelId { get; set; }

	public int AccumulateRoundCount { get; set; }

	public int Score(int _1)
	{
		return (_1 << 16) | (65535 - (ushort)AccumulateRoundCount);
	}
}
