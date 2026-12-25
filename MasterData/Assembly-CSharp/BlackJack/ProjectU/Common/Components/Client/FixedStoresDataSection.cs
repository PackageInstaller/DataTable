using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class FixedStoresDataSection : FixedStoresDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		FixedStoresDataSectionNtf fixedStoresDataSectionNtf = p1 as FixedStoresDataSectionNtf;
		_0024PCb((ushort)fixedStoresDataSectionNtf.Version, (ushort)fixedStoresDataSectionNtf.Version);
		foreach (ProFixedStoreInfo fixedStore in fixedStoresDataSectionNtf.FixedStores)
		{
			FixedStore p2 = PBTransformer._0024saB(fixedStore);
			_0024Fwc(p2);
		}
	}
}
