using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class HalloweenDataContainerBase : IHalloweenDataContainerBase
{
	protected HalloweenDataSectionBase m_dsBase;

	public void _0024Due(HalloweenDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public HashSet<int> _0024eue()
	{
		return m_dsBase.CompletedLevelIds;
	}

	public void _0024Eue(int _1)
	{
		m_dsBase.CompletedLevelIds.Add(_1);
		m_dsBase._0024scd();
	}

	public HashSet<int> _0024fue()
	{
		return m_dsBase.RewardReceivedGroupIds;
	}

	public void _0024Fue(int _1)
	{
		m_dsBase.RewardReceivedGroupIds.Add(_1);
		m_dsBase._0024scd();
	}
}
