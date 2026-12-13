using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ExchangeStoreDataContainer : ExchangeStoreDataContainerBase, IExchangeStoreDataContainer, IExchangeStoreDataContainerBase
{
	private ExchangeStoreDataSection _0024VFb;

	public override void _0024HED(ExchangeStoreDataSectionBase _1)
	{
		base._0024HED(_1);
		_0024VFb = _1 as ExchangeStoreDataSection;
	}
}
