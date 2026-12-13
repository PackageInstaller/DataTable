using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.PBTransformers;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class RandomStoresDataSection : RandomStoresDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		RandomStoreDataSectionNtf randomStoreDataSectionNtf = _1 as RandomStoreDataSectionNtf;
		_0024Kcb((ushort)randomStoreDataSectionNtf.Version, (ushort)randomStoreDataSectionNtf.Version);
		foreach (ProRandomStore store in randomStoreDataSectionNtf.Stores)
		{
			RandomStore randomStore = PBTransformer._0024udB(store);
			_0024IVc(randomStore);
		}
	}
}
