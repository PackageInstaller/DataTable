using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ExchangeStoreDataSection : ExchangeStoreDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		ExchangeStoreDataSectionNtf exchangeStoreDataSectionNtf = _1 as ExchangeStoreDataSectionNtf;
		_0024jcb((ushort)exchangeStoreDataSectionNtf.Version, (ushort)exchangeStoreDataSectionNtf.Version);
		foreach (ProExchangeStoreInfo exchangeStore2 in exchangeStoreDataSectionNtf.ExchangeStores)
		{
			ExchangeStore exchangeStore = PBTransformer._0024Izb(exchangeStore2);
			_0024fQc(exchangeStore);
		}
	}
}
