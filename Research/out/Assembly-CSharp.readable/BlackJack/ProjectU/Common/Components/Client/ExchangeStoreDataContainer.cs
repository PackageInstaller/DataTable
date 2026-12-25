using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ExchangeStoreDataContainer : ExchangeStoreDataContainerBase, IExchangeStoreDataContainer, IExchangeStoreDataContainerBase
{
	private ExchangeStoreDataSection _0024tgb;

	public override void _0024JFD(ExchangeStoreDataSectionBase p1)
	{
		base._0024JFD(p1);
		_0024tgb = p1 as ExchangeStoreDataSection;
	}
}
