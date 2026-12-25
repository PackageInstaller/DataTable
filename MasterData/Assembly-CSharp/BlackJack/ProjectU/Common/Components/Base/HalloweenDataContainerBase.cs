using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HalloweenDataContainerBase : IHalloweenDataContainerBase
{
	protected HalloweenDataSectionBase m_dsBase;

	public void _0024MBE(HalloweenDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public HashSet<int> _0024nBE()
	{
		return m_dsBase.CompletedLevelIds;
	}

	public void _0024NBE(int p1)
	{
		m_dsBase.CompletedLevelIds.Add(p1);
		m_dsBase._0024wHd();
	}

	public HashSet<int> _0024oBE()
	{
		return m_dsBase.RewardReceivedGroupIds;
	}

	public void _0024OBE(int p1)
	{
		m_dsBase.RewardReceivedGroupIds.Add(p1);
		m_dsBase._0024wHd();
	}
}
