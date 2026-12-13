using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompEventPipe : GamePlayerCompEventPipeBase
{
	public GamePlayerCompEventPipe(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	protected override GameEventPipe _0024Srd()
	{
		return new GameEventPipeLarge();
	}
}
