using System;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public class SkillCastPreview : PooledObject
{
	public long m_key;

	public BattleActorChar m_owner;

	public int m_skillId;

	public BattleGrid m_stayGrid;

	public int m_moveCost;

	public BattleGrid m_selectGrid;

	public bool m_isSelectSelfAsTarget;

	public PreviewEffectableInfo m_effectableInfo;

	public BattleGrid m_selectGrid2;

	public void _0024mbA(BattleActorChar _1, BattleGrid _1, int _1, BattleGrid _1, int _1, PreviewEffectableInfo _1, bool _1)
	{
		m_key = _0024nbA(_1, _1, _1);
		m_owner = _1;
		m_skillId = _1;
		m_stayGrid = _1;
		m_moveCost = _1;
		m_selectGrid = _1;
		m_selectGrid2 = null;
		m_isSelectSelfAsTarget = _1;
		m_effectableInfo = _1;
	}

	public void _0024MbA(BattleActorChar _1, BattleGrid _1, int _1, BattleGrid _1, BattleGrid _1, int _1, PreviewEffectableInfo _1, bool _1)
	{
		m_key = _0024NbA(_1, _1, _1, _1);
		m_owner = _1;
		m_skillId = _1;
		m_stayGrid = _1;
		m_moveCost = _1;
		m_selectGrid = _1;
		m_selectGrid2 = _1;
		m_isSelectSelfAsTarget = _1;
		m_effectableInfo = _1;
	}

	public void _0024RMC()
	{
		m_key = 0L;
		m_owner = null;
		m_skillId = 0;
		m_stayGrid = null;
		m_moveCost = 0;
		m_selectGrid = null;
		m_selectGrid2 = null;
		m_isSelectSelfAsTarget = false;
		m_effectableInfo = null;
	}

	public static long _0024nbA(BattleGrid _1, BattleGrid _1, int _1)
	{
		return ((long)_1._0024dH()._0024WEb() << 48) | ((long)_1._0024dH()._0024WEb() << 32) | (uint)_1;
	}

	public static long _0024NbA(BattleGrid _1, BattleGrid _1, BattleGrid _1, int _1)
	{
		return ((long)_1._0024dH()._0024WEb() << 48) | ((long)_1._0024dH()._0024WEb() << 32) | ((long)_1._0024dH()._0024WEb() << 16) | (uint)_1;
	}

	public bool _0024obA()
	{
		foreach (BattleActorChar effectableActor in m_effectableInfo.m_effectableActors)
		{
			if ((from battleGridInfo4Select in effectableActor._0024veC(effectableActor._0024WbC()._0024dH())
				select battleGridInfo4Select.m_battleGrid).Contains(m_stayGrid))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024ObA(Func<BattleActorChar, bool> _1 = null)
	{
		int num = 0;
		if (_1 == null)
		{
			num = m_effectableInfo.m_effectableActors.Count;
		}
		else
		{
			foreach (BattleActorChar effectableActor in m_effectableInfo.m_effectableActors)
			{
				if (effectableActor != null && _1(effectableActor))
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024pbA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return m_effectableInfo.m_effectableActors.Contains(_1);
	}
}
