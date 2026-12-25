using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class RandomStoresDataSection : RandomStoresDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		RandomStoreDataSectionNtf randomStoreDataSectionNtf = p1 as RandomStoreDataSectionNtf;
		_0024PCb((ushort)randomStoreDataSectionNtf.Version, (ushort)randomStoreDataSectionNtf.Version);
		foreach (ProRandomStore store in randomStoreDataSectionNtf.Stores)
		{
			RandomStore p2 = PBTransformer._0024BeB(store);
			_0024DWc(p2);
		}
	}
}
