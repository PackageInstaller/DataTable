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

	public void _0024KbA(BattleActorChar _1, BattleGrid _1, int _1, BattleGrid _1, int _1, PreviewEffectableInfo _1, bool _1)
	{
		m_key = _0024LbA(_1, _1, _1);
		m_owner = _1;
		m_skillId = _1;
		m_stayGrid = _1;
		m_moveCost = _1;
		m_selectGrid = _1;
		m_selectGrid2 = null;
		m_isSelectSelfAsTarget = _1;
		m_effectableInfo = _1;
	}

	public void _0024lbA(BattleActorChar _1, BattleGrid _1, int _1, BattleGrid _1, BattleGrid _1, int _1, PreviewEffectableInfo _1, bool _1)
	{
		m_key = _0024mbA(_1, _1, _1, _1);
		m_owner = _1;
		m_skillId = _1;
		m_stayGrid = _1;
		m_moveCost = _1;
		m_selectGrid = _1;
		m_selectGrid2 = _1;
		m_isSelectSelfAsTarget = _1;
		m_effectableInfo = _1;
	}

	public void _0024orC()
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

	public static long _0024LbA(BattleGrid _1, BattleGrid _1, int _1)
	{
		return ((long)_1._0024DH()._0024yEb() << 48) | ((long)_1._0024DH()._0024yEb() << 32) | (uint)_1;
	}

	public static long _0024mbA(BattleGrid _1, BattleGrid _1, BattleGrid _1, int _1)
	{
		return ((long)_1._0024DH()._0024yEb() << 48) | ((long)_1._0024DH()._0024yEb() << 32) | ((long)_1._0024DH()._0024yEb() << 16) | (uint)_1;
	}

	public bool _0024MbA()
	{
		foreach (BattleActorChar effectableActor in m_effectableInfo.m_effectableActors)
		{
			if ((from battleGridInfo4Select in effectableActor._0024rIC(effectableActor._0024SFC()._0024DH())
				select battleGridInfo4Select.m_battleGrid).Contains(m_stayGrid))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024nbA(Func<BattleActorChar, bool> _1 = null)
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

	public bool _0024NbA(BattleActorChar _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return m_effectableInfo.m_effectableActors.Contains(_1);
	}
}
