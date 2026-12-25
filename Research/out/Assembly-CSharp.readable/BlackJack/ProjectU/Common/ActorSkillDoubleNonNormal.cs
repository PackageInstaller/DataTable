using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDoubleNonNormal(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalAttackBase(p1, p2)
{
	protected List<BattleGrid> m_skillPipeGridList1 = new List<BattleGrid>();

	protected List<BattleActorBase> m_skillPipeTargetList1 = new List<BattleActorBase>();

	protected List<BattleGrid> m_skillPipeGridList2 = new List<BattleGrid>();

	protected List<BattleActorBase> m_skillPipeTargetList2 = new List<BattleActorBase>();

	protected override BattleGrid _0024FTC(BattleGrid p1)
	{
		return m_owner._0024oGC();
	}

	public override List<BattleGridInfo4Attack> _0024gTC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null, SkillFormType? p5 = null)
	{
		List<BattleGridInfo4Attack> list = base._0024gTC(p1, p2, p3, p4, p5);
		if (p4 != null)
		{
			List<BattleGridInfo4Attack> list2 = base._0024gTC(p4, p2, p3, null, p5);
			if (list2.Count > 0)
			{
				foreach (BattleGridInfo4Attack item in list)
				{
					if (!list2.Contains(item))
					{
						list2.Add(item);
					}
					else
					{
						int index = list2.IndexOf(item);
						BattleGridInfo4Attack value = item;
						value.m_gridInfoType = GridInfoType.DoubleDamage;
						list2.set_Item(index, value);
					}
				}
				return list2;
			}
		}
		return list;
	}

	public override List<BattleGridInfo4Attack> _0024LuC(BattleGrid p1, bool p2 = false, bool p3 = false, BattleGrid p4 = null)
	{
		if (p4 == null)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> list = base._0024gTC(p1, p2, p3, p4);
		if (list.Count == 0)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> list2 = base._0024gTC(p4, p2, p3);
		if (list2.Count == 0)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> list3 = null;
		foreach (BattleGridInfo4Attack item in list)
		{
			if (list2.Contains(item))
			{
				if (list3 == null)
				{
					list3 = new List<BattleGridInfo4Attack>();
				}
				list3.Add(item);
			}
		}
		if (list3 == null)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		return list3;
	}

	protected override bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		BattleActorChar battleActorChar = p1._0024JH();
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar == p2)
		{
			return false;
		}
		return _0024fTC(p1);
	}

	protected override bool _0024hTC(BattleGrid p1)
	{
		return _0024GTC(p1, null);
	}

	protected override void _0024tTC()
	{
		if (m_skillPipeSelectGrid2 == null)
		{
			base._0024tTC();
			return;
		}
		if (m_skillPipeSelectGrid != null)
		{
			m_skillPipeGridList.Clear();
			m_skillPipeExtraLogicGridList.Clear();
			m_skillPipeGridList1.Clear();
			m_skillPipeTargetList1.Clear();
			m_skillPipeGridList2.Clear();
			m_skillPipeTargetList2.Clear();
			foreach (BattleGridInfo4Attack item in base._0024gTC(m_skillPipeSelectGrid, p2: false, p3: false, m_skillPipeSelectGrid2))
			{
				BattleGrid battleGrid = item.m_battleGrid;
				m_skillPipeGridList.Add(battleGrid);
				m_skillPipeGridList1.Add(battleGrid);
				if (item.m_extraLogic)
				{
					m_skillPipeExtraLogicGridList.Add(battleGrid);
				}
			}
			foreach (BattleGridInfo4Attack item2 in base._0024gTC(m_skillPipeSelectGrid2))
			{
				BattleGrid battleGrid2 = item2.m_battleGrid;
				if (!m_skillPipeGridList.Contains(battleGrid2))
				{
					m_skillPipeGridList.Add(battleGrid2);
				}
				m_skillPipeGridList2.Add(battleGrid2);
				if (item2.m_extraLogic && !m_skillPipeExtraLogicGridList.Contains(battleGrid2))
				{
					m_skillPipeExtraLogicGridList.Add(battleGrid2);
				}
			}
			_0024STC(m_skillPipeGridList1, m_skillPipeTargetList1);
			_0024STC(m_skillPipeGridList2, m_skillPipeTargetList2);
			foreach (BattleActorBase item3 in m_skillPipeTargetList1)
			{
				if (!m_skillPipeTargetList.Contains(item3))
				{
					m_skillPipeTargetList.Add(item3);
				}
			}
			foreach (BattleActorBase item4 in m_skillPipeTargetList2)
			{
				if (!m_skillPipeTargetList.Contains(item4))
				{
					m_skillPipeTargetList.Add(item4);
				}
			}
			_0024STC(m_skillPipeExtraLogicGridList, m_skillPipeExtraLogicTargetList);
		}
		else
		{
			m_skillPipeTargetList.RemoveAll((BattleActorBase p1) => !_0024SEA(p1._0024oGC(), m_conf.CastTargetFilterType));
		}
		_0024MDA();
		_0024nDA();
	}

	public override void _0024zuC(AttackInfo p1)
	{
		if (m_skillPipeTargetList2.Count == 0)
		{
			base._0024zuC(p1);
			return;
		}
		_0024rFA(p1, m_skillPipeTargetList1);
		_0024rFA(p1, m_skillPipeTargetList2);
		_0024RFA(p1, m_skillPipeTargetList1);
		_0024RFA(p1, m_skillPipeTargetList2);
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_skillPipeGridList1.Clear();
		m_skillPipeTargetList1.Clear();
		m_skillPipeGridList2.Clear();
		m_skillPipeTargetList2.Clear();
	}
}
