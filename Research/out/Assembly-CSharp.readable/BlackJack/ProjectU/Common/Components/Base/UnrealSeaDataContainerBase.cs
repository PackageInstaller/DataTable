using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class UnrealSeaDataContainerBase : IUnrealSeaDataContainerBase
{
	protected UnrealSeaDataSectionBase m_dsBase;

	public virtual void _0024wLE(UnrealSeaDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public void _0024WLE(int p1)
	{
		if (!m_dsBase.m_completedDialogSectionIds.Contains(p1))
		{
			m_dsBase.m_completedDialogSectionIds.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void _0024XLE(int p1)
	{
		if (!m_dsBase.m_completedTreasureBoxSectionIds.Contains(p1))
		{
			m_dsBase.m_completedTreasureBoxSectionIds.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public HashSet<int> _0024xLE()
	{
		return m_dsBase.m_completedDialogSectionIds;
	}

	public HashSet<int> _0024yLE()
	{
		return m_dsBase.m_completedTreasureBoxSectionIds;
	}

	public void _0024YLE(int p1)
	{
		if (!m_dsBase.m_completedLevelIds.Contains(p1))
		{
			m_dsBase.m_completedLevelIds.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public HashSet<int> _0024zLE()
	{
		return m_dsBase.m_completedLevelIds;
	}

	public void _0024ZLE(int p1)
	{
		if (!m_dsBase.m_receivedRewardIds.Contains(p1))
		{
			m_dsBase.m_receivedRewardIds.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public HashSet<int> _0024amE()
	{
		return m_dsBase.m_receivedRewardIds;
	}

	public Dictionary<int, bool> _0024AmE()
	{
		return m_dsBase.m_completedNewsIds;
	}

	public void _0024bmE(int p1)
	{
		if (!m_dsBase.m_completedNewsIds.ContainsKey(p1))
		{
			m_dsBase.m_completedNewsIds.set_Item(p1, false);
			m_dsBase._0024wHd();
		}
	}

	public void _0024BmE(int p1)
	{
		if (m_dsBase.m_completedNewsIds.ContainsKey(p1))
		{
			m_dsBase.m_completedNewsIds.set_Item(p1, true);
			m_dsBase._0024wHd();
		}
	}

	public IEnumerable<int> _0024cmE()
	{
		return m_dsBase.m_completedActionIds;
	}

	public void _0024CmE(int p1)
	{
		if (!m_dsBase.m_completedActionIds.Contains(p1))
		{
			m_dsBase.m_completedActionIds.Add(p1);
			m_dsBase._0024wHd();
		}
	}
}
