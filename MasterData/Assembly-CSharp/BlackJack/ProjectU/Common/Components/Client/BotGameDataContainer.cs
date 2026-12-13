using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BotGameDataContainer : BotGameDataContainerBase, IBotGameDataContainer, IBotGameDataContainerBase
{
	private BotGameDataSection _0024qFb;

	public override void _0024zeD(BotGameDataSectionBase _1)
	{
		base._0024zeD(_1);
		_0024qFb = _1 as BotGameDataSection;
	}
}
