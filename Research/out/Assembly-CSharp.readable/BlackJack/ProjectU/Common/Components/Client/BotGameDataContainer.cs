using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BotGameDataContainer : BotGameDataContainerBase, IBotGameDataContainer, IBotGameDataContainerBase
{
	private BotGameDataSection _0024Ngb;

	public override void _0024bFD(BotGameDataSectionBase p1)
	{
		base._0024bFD(p1);
		_0024Ngb = p1 as BotGameDataSection;
	}
}
