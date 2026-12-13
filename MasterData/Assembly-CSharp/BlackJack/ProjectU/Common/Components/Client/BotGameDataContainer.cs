using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class BotGameDataContainer : BotGameDataContainerBase, IBotGameDataContainer, IBotGameDataContainerBase
{
	private BotGameDataSection _0024sDb;

	public override void _0024BZd(BotGameDataSectionBase _1)
	{
		base._0024BZd(_1);
		_0024sDb = _1 as BotGameDataSection;
	}
}
