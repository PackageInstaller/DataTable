using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class MoziRoadScoreSkillCount : MoziRoadScoreBase
{
	public override MoziRoadScoreType scoreType => MoziRoadScoreType.SkillCount;

	public override int GetScore(ConfigDataMoziBossScore p1, int[] p2)
	{
		if (p1 == null || p1.SkillCountScore.Count <= 0)
		{
			return 0;
		}
		int num = p2[0];
		for (int num2 = p1.SkillCountScore.Count - 1; num2 >= 0; num2--)
		{
			if (num >= p1.SkillCountScore.get_Item(num2).SkillCount)
			{
				return p1.SkillCountScore.get_Item(num2).Score;
			}
		}
		return 0;
	}
}
