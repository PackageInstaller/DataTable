using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompPrestige : GamePlayerCompPrestigeBase, IGamePlayerCompPrestige, IGamePlayerComp, IGamePlayerPrestige, IGamePlayerPrestigeBase
{
	public GamePlayerCompPrestige(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}
}
