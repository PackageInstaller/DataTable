using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class MoziRoadScoreSkill : MoziRoadScoreBase
{
	public override MoziRoadScoreType scoreType => MoziRoadScoreType.Kill;

	public override int GetScore(ConfigDataMoziBossScore _1, int[] _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		if (_1[0] <= 0)
		{
			return 0;
		}
		return _1.KillScore;
	}
}
