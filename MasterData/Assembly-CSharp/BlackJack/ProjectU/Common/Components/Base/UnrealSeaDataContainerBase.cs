using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class UnrealSeaDataContainerBase : IUnrealSeaDataContainerBase
{
	protected UnrealSeaDataSectionBase m_dsBase;

	public virtual void _0024odE(UnrealSeaDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024OdE(int _1)
	{
		if (!m_dsBase.m_completedDialogSectionIds.Contains(_1))
		{
			m_dsBase.m_completedDialogSectionIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void _0024PdE(int _1)
	{
		if (!m_dsBase.m_completedTreasureBoxSectionIds.Contains(_1))
		{
			m_dsBase.m_completedTreasureBoxSectionIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public HashSet<int> _0024pdE()
	{
		return m_dsBase.m_completedDialogSectionIds;
	}

	public HashSet<int> _0024qdE()
	{
		return m_dsBase.m_completedTreasureBoxSectionIds;
	}

	public void _0024QdE(int _1)
	{
		if (!m_dsBase.m_completedLevelIds.Contains(_1))
		{
			m_dsBase.m_completedLevelIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public HashSet<int> _0024rdE()
	{
		return m_dsBase.m_completedLevelIds;
	}

	public void _0024RdE(int _1)
	{
		if (!m_dsBase.m_receivedRewardIds.Contains(_1))
		{
			m_dsBase.m_receivedRewardIds.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public HashSet<int> _0024sdE()
	{
		return m_dsBase.m_receivedRewardIds;
	}

	public Dictionary<int, bool> _0024SdE()
	{
		return m_dsBase.m_completedNewsIds;
	}

	public void _0024tdE(int _1)
	{
		if (!m_dsBase.m_completedNewsIds.ContainsKey(_1))
		{
			m_dsBase.m_completedNewsIds.set_Item(_1, false);
			m_dsBase._0024scd();
		}
	}

	public void _0024TdE(int _1)
	{
		if (m_dsBase.m_completedNewsIds.ContainsKey(_1))
		{
			m_dsBase.m_completedNewsIds.set_Item(_1, true);
			m_dsBase._0024scd();
		}
	}

	public IEnumerable<int> _0024udE()
	{
		return m_dsBase.m_completedActionIds;
	}

	public void _0024UdE(int _1)
	{
		if (!m_dsBase.m_completedActionIds.Contains(_1))
		{
			m_dsBase.m_completedActionIds.Add(_1);
			m_dsBase._0024scd();
		}
	}
}
