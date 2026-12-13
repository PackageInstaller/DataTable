using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class MoziRoadScoreSkillCount : MoziRoadScoreBase
{
	public override MoziRoadScoreType scoreType => MoziRoadScoreType.SkillCount;

	public override int GetScore(ConfigDataMoziBossScore _1, int[] _1)
	{
		if (_1 == null || _1.SkillCountScore.Count <= 0)
		{
			return 0;
		}
		int num = _1[0];
		for (int num2 = _1.SkillCountScore.Count - 1; num2 >= 0; num2--)
		{
			if (num >= _1.SkillCountScore.get_Item(num2).SkillCount)
			{
				return _1.SkillCountScore.get_Item(num2).Score;
			}
		}
		return 0;
	}
}
