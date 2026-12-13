using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GuildBattleDataContainerBase : IGuildBattleDataContainerBase
{
	protected GuildBattleDataSectionBase m_dsBase;

	public virtual void _0024NaE(GuildBattleDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public void _0024haE(GuildBattleAttackBattleInfo _1)
	{
		m_dsBase._0024Tvc(_1);
	}

	public GuildBattleAttackBattleInfo _0024HaE()
	{
		return m_dsBase._0024uvc();
	}

	public void _0024iaE()
	{
		m_dsBase._0024Uvc();
	}

	public void _0024IaE(GuildBattlePVEBattleInfo _1)
	{
		m_dsBase._0024vvc(_1);
	}

	public GuildBattlePVEBattleInfo _0024jaE()
	{
		return m_dsBase._0024Vvc();
	}

	public void _0024JaE()
	{
		m_dsBase._0024wvc();
	}

	public void _0024kaE(GuildBattleSetDefFormationInfo _1)
	{
		m_dsBase._0024Wvc(_1);
	}

	public GuildBattleSetDefFormationInfo _0024KaE()
	{
		return m_dsBase._0024xvc();
	}

	public int _0024laE()
	{
		return m_dsBase.m_sweepStorageCount;
	}

	public void _0024LaE(int _1)
	{
		m_dsBase.m_sweepStorageCount += _1;
		m_dsBase._0024uGd();
	}

	public bool _0024maE(int _1)
	{
		return m_dsBase.m_finishPveLevelInfos.ContainsKey(_1);
	}

	public IEnumerable<int> _0024MaE(int _1)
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

	public void _0024naE(int _1, List<int> _1)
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
			m_dsBase._0024uGd();
		}
	}
}
