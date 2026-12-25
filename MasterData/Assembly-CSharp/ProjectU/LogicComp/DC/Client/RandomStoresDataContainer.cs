using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using ProjectU.LogicComp.DC.Base;

namespace ProjectU.LogicComp.DC.Client;

public class RandomStoresDataContainer : RandomStoresDataContainerBase, IRandomStoresDataContainer, IRandomStoresDataContainerBase
{
	protected RandomStoresDataSection m_randomStoreDS;

	public void Init(RandomStoresDataSection p1)
	{
		Init((RandomStoresDataSectionBase)p1);
		m_randomStoreDS = p1;
	}

	public void OnRandomStoreGet(RandomStore p1)
	{
		m_randomStoreDS._0024FWc(p1.Id);
		m_randomStoreDS._0024DWc(p1);
	}

	public void OnRandomStoreRefresh(RandomStore p1)
	{
		m_randomStoreDS._0024FWc(p1.Id);
		m_randomStoreDS._0024DWc(p1);
	}

	public void OnBuyItemFromRandomStore(int p1, int p2)
	{
		RandomStore randomStore = m_randomStoreDS._0024fWc(p1);
		if (randomStore != null)
		{
			RandomStoreItem randomStoreItem = randomStore._0024ZKb(p2);
			if (randomStoreItem != null)
			{
				m_randomStoreDS._0024gWc(randomStoreItem);
			}
		}
		m_randomStoreDS._0024wHd();
	}
}
