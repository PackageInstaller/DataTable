using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompEventPipe : GamePlayerCompEventPipeBase
{
	public GamePlayerCompEventPipe(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	protected override GameEventPipe _0024YWd()
	{
		return new GameEventPipeLarge();
	}
}
