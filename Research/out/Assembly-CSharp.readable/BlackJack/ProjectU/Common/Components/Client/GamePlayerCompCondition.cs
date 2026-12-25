using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCondition : GamePlayerCompConditionBase, IGamePlayerCompCondition, IGamePlayerCompConditionBase, IGamePlayerComp, IGamePlayerConditionBase, IGamePlayerCondtion
{
	public GamePlayerCompCondition(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}
}
