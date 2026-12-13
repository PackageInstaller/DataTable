using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class UnrealSeaDataContainerBase : IUnrealSeaDataContainerBase
{
	protected UnrealSeaDataSectionBase m_dsBase;

	public virtual void _0024EKE(UnrealSeaDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024fKE(int _1)
	{
		if (!m_dsBase.m_completedDialogSectionIds.Contains(_1))
		{
			m_dsBase.m_completedDialogSectionIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public void _0024gKE(int _1)
	{
		if (!m_dsBase.m_completedTreasureBoxSectionIds.Contains(_1))
		{
			m_dsBase.m_completedTreasureBoxSectionIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public HashSet<int> _0024FKE()
	{
		return m_dsBase.m_completedDialogSectionIds;
	}

	public HashSet<int> _0024GKE()
	{
		return m_dsBase.m_completedTreasureBoxSectionIds;
	}

	public void _0024hKE(int _1)
	{
		if (!m_dsBase.m_completedLevelIds.Contains(_1))
		{
			m_dsBase.m_completedLevelIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public HashSet<int> _0024HKE()
	{
		return m_dsBase.m_completedLevelIds;
	}

	public void _0024iKE(int _1)
	{
		if (!m_dsBase.m_receivedRewardIds.Contains(_1))
		{
			m_dsBase.m_receivedRewardIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}

	public HashSet<int> _0024IKE()
	{
		return m_dsBase.m_receivedRewardIds;
	}

	public Dictionary<int, bool> _0024jKE()
	{
		return m_dsBase.m_completedNewsIds;
	}

	public void _0024JKE(int _1)
	{
		if (!m_dsBase.m_completedNewsIds.ContainsKey(_1))
		{
			m_dsBase.m_completedNewsIds.set_Item(_1, false);
			m_dsBase._0024uGd();
		}
	}

	public void _0024kKE(int _1)
	{
		if (m_dsBase.m_completedNewsIds.ContainsKey(_1))
		{
			m_dsBase.m_completedNewsIds.set_Item(_1, true);
			m_dsBase._0024uGd();
		}
	}

	public IEnumerable<int> _0024KKE()
	{
		return m_dsBase.m_completedActionIds;
	}

	public void _0024lKE(int _1)
	{
		if (!m_dsBase.m_completedActionIds.Contains(_1))
		{
			m_dsBase.m_completedActionIds.Add(_1);
			m_dsBase._0024uGd();
		}
	}
}
