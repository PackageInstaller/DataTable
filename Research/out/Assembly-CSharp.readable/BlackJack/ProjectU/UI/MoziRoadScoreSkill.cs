using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class MoziRoadScoreSkill : MoziRoadScoreBase
{
	public override MoziRoadScoreType scoreType => MoziRoadScoreType.Kill;

	public override int GetScore(ConfigDataMoziBossScore p1, int[] p2)
	{
		if (p1 == null)
		{
			return 0;
		}
		if (p2[0] <= 0)
		{
			return 0;
		}
		return p1.KillScore;
	}
}
