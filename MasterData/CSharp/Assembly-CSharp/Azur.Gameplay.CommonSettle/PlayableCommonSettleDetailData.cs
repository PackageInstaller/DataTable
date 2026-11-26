namespace Azur.Gameplay.CommonSettle;

public readonly struct PlayableCommonSettleDetailData(int starCount, bool showScore, int curScore, int maxScore)
{
	public readonly int StarCount = starCount;

	public readonly bool ShowScore = showScore;

	public readonly int CurScore = curScore;

	public readonly int MaxScore = maxScore;
}
