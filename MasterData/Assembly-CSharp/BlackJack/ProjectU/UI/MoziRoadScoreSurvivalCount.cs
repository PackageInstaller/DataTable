using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class MoziRoadScoreSurvivalCount : MoziRoadScoreBase
{
	public override MoziRoadScoreType scoreType => MoziRoadScoreType.SurvivalCount;

	public override int GetScore(ConfigDataMoziBossScore p1, int[] p2)
	{
		if (p1 == null || p1.SurvivalCountScore.Count <= 0)
		{
			return 0;
		}
		int num = p2[0];
		if (num <= 0)
		{
			return 0;
		}
		for (int num2 = p1.SurvivalCountScore.Count - 1; num2 >= 0; num2--)
		{
			if (num >= p1.SurvivalCountScore.get_Item(num2).SurvivalCount)
			{
				return p1.SurvivalCountScore.get_Item(num2).Score;
			}
		}
		return 0;
	}
}
