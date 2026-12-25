using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace ProjectU.LogicComp.DC.Base;

public abstract class RandomStoresDataContainerBase : IRandomStoresDataContainerBase
{
	protected RandomStoresDataSectionBase m_dsBase;

	public void Init(RandomStoresDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public RandomStore GetRandomStore(int p1)
	{
		return m_dsBase._0024fWc(p1);
	}

	public void ResetManualRefreshCountOfAllRandomStores()
	{
		foreach (RandomStore item in m_dsBase._0024CWc())
		{
			item.ManualRefreshNums = 0;
		}
		m_dsBase._0024wHd();
	}
}
