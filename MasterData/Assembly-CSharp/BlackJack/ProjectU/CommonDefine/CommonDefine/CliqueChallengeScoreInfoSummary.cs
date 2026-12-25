namespace BlackJack.ProjectU.CommonDefine.CommonDefine;

public class CliqueChallengeScoreInfoSummary
{
	public int HighestPassLevelId { get; set; }

	public int AccumulateRoundCount { get; set; }

	public int Score(int p1)
	{
		return (p1 << 16) | (65535 - (ushort)AccumulateRoundCount);
	}
}
