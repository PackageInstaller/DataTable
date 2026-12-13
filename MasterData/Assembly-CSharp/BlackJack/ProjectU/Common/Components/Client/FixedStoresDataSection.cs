using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class FixedStoresDataSection : FixedStoresDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		FixedStoresDataSectionNtf fixedStoresDataSectionNtf = _1 as FixedStoresDataSectionNtf;
		_0024jcb((ushort)fixedStoresDataSectionNtf.Version, (ushort)fixedStoresDataSectionNtf.Version);
		foreach (ProFixedStoreInfo fixedStore2 in fixedStoresDataSectionNtf.FixedStores)
		{
			FixedStore fixedStore = PBTransformer._0024fZb(fixedStore2);
			_0024PQc(fixedStore);
		}
	}
}
