using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public abstract class MoziRoadScoreBase
{
	public abstract MoziRoadScoreType scoreType { get; }

	public abstract int GetScore(ConfigDataMoziBossScore p1, int[] p2);
}
