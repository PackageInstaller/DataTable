using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildBattleDataContainerBase : IGuildBattleDataContainerBase
{
	protected GuildBattleDataSectionBase m_dsBase;

	public virtual void _0024TTe(GuildBattleDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024nTe(GuildBattleAttackBattleInfo _1)
	{
		m_dsBase._0024YQc(_1);
	}

	public GuildBattleAttackBattleInfo _0024NTe()
	{
		return m_dsBase._0024zQc();
	}

	public void _0024oTe()
	{
		m_dsBase._0024ZQc();
	}

	public void _0024OTe(GuildBattlePVEBattleInfo _1)
	{
		m_dsBase._0024arc(_1);
	}

	public GuildBattlePVEBattleInfo _0024pTe()
	{
		return m_dsBase._0024Arc();
	}

	public void _0024PTe()
	{
		m_dsBase._0024brc();
	}

	public void _0024qTe(GuildBattleSetDefFormationInfo _1)
	{
		m_dsBase._0024Brc(_1);
	}

	public GuildBattleSetDefFormationInfo _0024QTe()
	{
		return m_dsBase._0024crc();
	}

	public int _0024rTe()
	{
		return m_dsBase.m_sweepStorageCount;
	}

	public void _0024RTe(int _1)
	{
		m_dsBase.m_sweepStorageCount += _1;
		m_dsBase._0024scd();
	}

	public bool _0024sTe(int _1)
	{
		return m_dsBase.m_finishPveLevelInfos.ContainsKey(_1);
	}

	public IEnumerable<int> _0024STe(int _1)
	{
		if (!m_dsBase.m_finishPveLevelInfos.TryGetValue(_1, out var value) || value == null)
		{
			yield break;
		}
		foreach (int item in value)
		{
			yield return item;
		}
	}

	public void _0024tTe(int _1, List<int> _1)
	{
		bool flag = false;
		if (!m_dsBase.m_finishPveLevelInfos.TryGetValue(_1, out var value))
		{
			value = new HashSet<int>();
			m_dsBase.m_finishPveLevelInfos.Add(_1, value);
			flag = true;
		}
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				if (value.Add(item))
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			m_dsBase._0024scd();
		}
	}
}
