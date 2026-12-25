using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildBattleDataContainerBase : IGuildBattleDataContainerBase
{
	protected GuildBattleDataSectionBase m_dsBase;

	public virtual void _0024CBE(GuildBattleDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public void _0024wbE(GuildBattleAttackBattleInfo p1)
	{
		m_dsBase._0024Owc(p1);
	}

	public GuildBattleAttackBattleInfo _0024WbE()
	{
		return m_dsBase._0024pwc();
	}

	public void _0024xbE()
	{
		m_dsBase._0024Pwc();
	}

	public void _0024XbE(GuildBattlePVEBattleInfo p1)
	{
		m_dsBase._0024qwc(p1);
	}

	public GuildBattlePVEBattleInfo _0024ybE()
	{
		return m_dsBase._0024Qwc();
	}

	public void _0024YbE()
	{
		m_dsBase._0024rwc();
	}

	public void _0024zbE(GuildBattleSetDefFormationInfo p1)
	{
		m_dsBase._0024Rwc(p1);
	}

	public GuildBattleSetDefFormationInfo _0024ZbE()
	{
		return m_dsBase._0024swc();
	}

	public int _0024aBE()
	{
		return m_dsBase.m_sweepStorageCount;
	}

	public void _0024ABE(int p1)
	{
		m_dsBase.m_sweepStorageCount += p1;
		m_dsBase._0024wHd();
	}

	public bool _0024bBE(int p1)
	{
		return m_dsBase.m_finishPveLevelInfos.ContainsKey(p1);
	}

	public IEnumerable<int> _0024BBE(int p1)
	{
		if (!m_dsBase.m_finishPveLevelInfos.TryGetValue(p1, out var value) || value == null)
		{
			yield break;
		}
		foreach (int item in value)
		{
			yield return item;
		}
	}

	public void _0024cBE(int p1, List<int> p2)
	{
		bool flag = false;
		if (!m_dsBase.m_finishPveLevelInfos.TryGetValue(p1, out var value))
		{
			value = new HashSet<int>();
			m_dsBase.m_finishPveLevelInfos.Add(p1, value);
			flag = true;
		}
		if (p2 != null)
		{
			foreach (int item in p2)
			{
				if (value.Add(item))
				{
					flag = true;
				}
			}
		}
		if (flag)
		{
			m_dsBase._0024wHd();
		}
	}
}
