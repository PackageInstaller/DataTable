using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace ProjectU.LogicComp.DC.Base;

public abstract class RandomStoresDataContainerBase : IRandomStoresDataContainerBase
{
	protected RandomStoresDataSectionBase m_dsBase;

	public void Init(RandomStoresDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public RandomStore GetRandomStore(int _1)
	{
		return m_dsBase._0024prc(_1);
	}

	public void ResetManualRefreshCountOfAllRandomStores()
	{
		foreach (RandomStore item in m_dsBase._0024Mrc())
		{
			item.ManualRefreshNums = 0;
		}
		m_dsBase._0024scd();
	}
}
