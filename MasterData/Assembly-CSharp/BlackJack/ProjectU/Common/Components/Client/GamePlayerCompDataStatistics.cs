using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompDataStatistics : GamePlayerCompDataStatisticsBase, IGamePlayerCompDataStatistics, IGamePlayerCompDataStatisticsBase, IGamePlayerComp, IGamePlayerDataStatisticsBase, IGamePlayerDataStatistics
{
	public GamePlayerCompDataStatistics(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}
}
