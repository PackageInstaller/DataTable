using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ExchangeStoreDataContainer : ExchangeStoreDataContainerBase, IExchangeStoreDataContainer, IExchangeStoreDataContainerBase
{
	private ExchangeStoreDataSection _0024XDb;

	public override void _0024kZd(ExchangeStoreDataSectionBase _1)
	{
		base._0024kZd(_1);
		_0024XDb = _1 as ExchangeStoreDataSection;
	}
}
