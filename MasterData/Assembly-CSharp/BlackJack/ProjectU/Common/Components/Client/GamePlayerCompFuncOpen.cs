using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompFuncOpen : GamePlayerCompFuncOpenBase, IGamePlayerCompFuncOpen, IGamePlayerCompFuncOpenBase, IGamePlayerComp, IGamePlayerFuncOpenBase, IGamePlayerFuncOpen
{
	public GamePlayerCompFuncOpen(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}
}
