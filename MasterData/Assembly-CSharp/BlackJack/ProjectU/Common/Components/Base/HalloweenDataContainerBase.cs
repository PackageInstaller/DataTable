using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HalloweenDataContainerBase : IHalloweenDataContainerBase
{
	protected HalloweenDataSectionBase m_dsBase;

	public void _0024XaE(HalloweenDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public HashSet<int> _0024yaE()
	{
		return m_dsBase.CompletedLevelIds;
	}

	public void _0024YaE(int _1)
	{
		m_dsBase.CompletedLevelIds.Add(_1);
		m_dsBase._0024uGd();
	}

	public HashSet<int> _0024zaE()
	{
		return m_dsBase.RewardReceivedGroupIds;
	}

	public void _0024ZaE(int _1)
	{
		m_dsBase.RewardReceivedGroupIds.Add(_1);
		m_dsBase._0024uGd();
	}
}
