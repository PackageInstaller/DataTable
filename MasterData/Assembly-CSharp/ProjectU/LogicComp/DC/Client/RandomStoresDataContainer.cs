using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using ProjectU.LogicComp.DC.Base;

namespace ProjectU.LogicComp.DC.Client;

public class RandomStoresDataContainer : RandomStoresDataContainerBase, IRandomStoresDataContainer, IRandomStoresDataContainerBase
{
	protected RandomStoresDataSection m_randomStoreDS;

	public void Init(RandomStoresDataSection _1)
	{
		Init((RandomStoresDataSectionBase)_1);
		m_randomStoreDS = _1;
	}

	public void OnRandomStoreGet(RandomStore _1)
	{
		m_randomStoreDS._0024Prc(_1.Id);
		m_randomStoreDS._0024Nrc(_1);
	}

	public void OnRandomStoreRefresh(RandomStore _1)
	{
		m_randomStoreDS._0024Prc(_1.Id);
		m_randomStoreDS._0024Nrc(_1);
	}

	public void OnBuyItemFromRandomStore(int _1, int _1)
	{
		RandomStore randomStore = m_randomStoreDS._0024prc(_1);
		if (randomStore != null)
		{
			RandomStoreItem randomStoreItem = randomStore._0024qkb(_1);
			if (randomStoreItem != null)
			{
				m_randomStoreDS._0024qrc(randomStoreItem);
			}
		}
		m_randomStoreDS._0024scd();
	}
}
