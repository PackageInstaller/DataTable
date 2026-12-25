using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompDice : GamePlayerCompDiceBase, IGamePlayerCompDice, IGamePlayerCompDiceBase, IGamePlayerDiceBase, IGamePlayerComp, IGamePlayerDice
{
	public GamePlayerCompDice(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}
}
