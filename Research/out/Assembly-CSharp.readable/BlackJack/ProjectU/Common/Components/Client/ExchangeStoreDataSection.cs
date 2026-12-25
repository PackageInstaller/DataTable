using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class ExchangeStoreDataSection : ExchangeStoreDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		ExchangeStoreDataSectionNtf exchangeStoreDataSectionNtf = p1 as ExchangeStoreDataSectionNtf;
		_0024PCb((ushort)exchangeStoreDataSectionNtf.Version, (ushort)exchangeStoreDataSectionNtf.Version);
		foreach (ProExchangeStoreInfo exchangeStore in exchangeStoreDataSectionNtf.ExchangeStores)
		{
			ExchangeStore p2 = PBTransformer._0024VZb(exchangeStore);
			_0024vVc(p2);
		}
	}
}
