using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public abstract class MoziRoadScoreBase
{
	public abstract MoziRoadScoreType scoreType { get; }

	public abstract int GetScore(ConfigDataMoziBossScore _1, int[] _1);
}
