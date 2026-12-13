using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSummary : GamePlayerCompSummaryBase, IGamePlayerCompSummary, IGamePlayerCompSummaryBase, IGamePlayerComp, IGamePlayerSummaryBase, IGamePlayerSummary
{
	public GamePlayerCompSummary(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}
}
