using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class MoziRoadScoreSurvivalCount : MoziRoadScoreBase
{
	public override MoziRoadScoreType scoreType => MoziRoadScoreType.SurvivalCount;

	public override int GetScore(ConfigDataMoziBossScore _1, int[] _1)
	{
		if (_1 == null || _1.SurvivalCountScore.Count <= 0)
		{
			return 0;
		}
		int num = _1[0];
		if (num <= 0)
		{
			return 0;
		}
		for (int num2 = _1.SurvivalCountScore.Count - 1; num2 >= 0; num2--)
		{
			if (num >= _1.SurvivalCountScore.get_Item(num2).SurvivalCount)
			{
				return _1.SurvivalCountScore.get_Item(num2).Score;
			}
		}
		return 0;
	}
}
