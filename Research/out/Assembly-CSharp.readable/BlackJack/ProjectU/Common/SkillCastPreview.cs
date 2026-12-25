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

	public void _0024ObA(BattleActorChar p1, BattleGrid p2, int p3, BattleGrid p4, int p5, PreviewEffectableInfo p6, bool p7)
	{
		m_key = _0024PbA(p2, p4, p5);
		m_owner = p1;
		m_skillId = p5;
		m_stayGrid = p2;
		m_moveCost = p3;
		m_selectGrid = p4;
		m_selectGrid2 = null;
		m_isSelectSelfAsTarget = p7;
		m_effectableInfo = p6;
	}

	public void _0024pbA(BattleActorChar p1, BattleGrid p2, int p3, BattleGrid p4, BattleGrid p5, int p6, PreviewEffectableInfo p7, bool p8)
	{
		m_key = _0024qbA(p2, p4, p5, p6);
		m_owner = p1;
		m_skillId = p6;
		m_stayGrid = p2;
		m_moveCost = p3;
		m_selectGrid = p4;
		m_selectGrid2 = p5;
		m_isSelectSelfAsTarget = p8;
		m_effectableInfo = p7;
	}

	public void _0024MsC()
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

	public static long _0024PbA(BattleGrid p1, BattleGrid p2, int p3)
	{
		return ((long)p1._0024DH()._0024eFb() << 48) | ((long)p2._0024DH()._0024eFb() << 32) | (uint)p3;
	}

	public static long _0024qbA(BattleGrid p1, BattleGrid p2, BattleGrid p3, int p4)
	{
		return ((long)p1._0024DH()._0024eFb() << 48) | ((long)p2._0024DH()._0024eFb() << 32) | ((long)p3._0024DH()._0024eFb() << 16) | (uint)p4;
	}

	public bool _0024QbA()
	{
		foreach (BattleActorChar effectableActor in m_effectableInfo.m_effectableActors)
		{
			if (effectableActor != null && (from p1 in effectableActor._0024nJC(effectableActor._0024oGC()._0024DH())
				select p1.m_battleGrid).Contains(m_stayGrid))
			{
				return true;
			}
		}
		return false;
	}

	public int _0024rbA(Func<BattleActorChar, bool> p1 = null)
	{
		int num = 0;
		if (p1 == null)
		{
			num = m_effectableInfo.m_effectableActors.Count;
		}
		else
		{
			foreach (BattleActorChar effectableActor in m_effectableInfo.m_effectableActors)
			{
				if (effectableActor != null && p1(effectableActor))
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024RbA(BattleActorChar p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return m_effectableInfo.m_effectableActors.Contains(p1);
	}
}
