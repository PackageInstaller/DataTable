using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillDoubleNonNormal(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected List<BattleGrid> m_skillPipeGridList1 = new List<BattleGrid>();

	protected List<BattleActorBase> m_skillPipeTargetList1 = new List<BattleActorBase>();

	protected List<BattleGrid> m_skillPipeGridList2 = new List<BattleGrid>();

	protected List<BattleActorBase> m_skillPipeTargetList2 = new List<BattleActorBase>();

	protected override BattleGrid _0024hSC(BattleGrid _1)
	{
		return m_owner._0024SFC();
	}

	public override List<BattleGridInfo4Attack> _0024HSC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null, SkillFormType? _1 = null)
	{
		List<BattleGridInfo4Attack> list = base._0024HSC(_1, _1, _1, _1, _1);
		if (_1 != null)
		{
			List<BattleGridInfo4Attack> list2 = base._0024HSC(_1, _1, _1, null, _1);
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

	public override List<BattleGridInfo4Attack> _0024LtC(BattleGrid _1, bool _1 = false, bool _1 = false, BattleGrid _1 = null)
	{
		if (_1 == null)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> list = base._0024HSC(_1, _1, _1, _1);
		if (list.Count == 0)
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> list2 = base._0024HSC(_1, _1, _1);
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

	protected override bool _0024iSC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		BattleActorChar battleActorChar = _1._0024JH();
		if (battleActorChar == null)
		{
			return false;
		}
		if (battleActorChar == _1)
		{
			return false;
		}
		return _0024GSC(_1);
	}

	protected override bool _0024ISC(BattleGrid _1)
	{
		return _0024iSC(_1, null);
	}

	protected override void _0024tSC()
	{
		if (m_skillPipeSelectGrid2 == null)
		{
			base._0024tSC();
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
			foreach (BattleGridInfo4Attack item in base._0024HSC(m_skillPipeSelectGrid, _1: false, _1: false, m_skillPipeSelectGrid2))
			{
				BattleGrid battleGrid = item.m_battleGrid;
				m_skillPipeGridList.Add(battleGrid);
				m_skillPipeGridList1.Add(battleGrid);
				if (item.m_extraLogic)
				{
					m_skillPipeExtraLogicGridList.Add(battleGrid);
				}
			}
			foreach (BattleGridInfo4Attack item2 in base._0024HSC(m_skillPipeSelectGrid2))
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
			_0024GDA(m_skillPipeGridList1, m_skillPipeTargetList1);
			_0024GDA(m_skillPipeGridList2, m_skillPipeTargetList2);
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
			_0024GDA(m_skillPipeExtraLogicGridList, m_skillPipeExtraLogicTargetList);
		}
		else
		{
			m_skillPipeTargetList.RemoveAll((BattleActorBase battleActorBase) => !_0024NEA(battleActorBase._0024SFC(), m_conf.CastTargetFilterType));
		}
		_0024iDA();
		_0024IDA();
	}

	public override void _0024ztC(AttackInfo _1)
	{
		if (m_skillPipeTargetList2.Count == 0)
		{
			base._0024ztC(_1);
			return;
		}
		_0024IFA(_1, m_skillPipeTargetList1);
		_0024IFA(_1, m_skillPipeTargetList2);
		_0024jFA(_1, m_skillPipeTargetList1);
		_0024jFA(_1, m_skillPipeTargetList2);
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_skillPipeGridList1.Clear();
		m_skillPipeTargetList1.Clear();
		m_skillPipeGridList2.Clear();
		m_skillPipeTargetList2.Clear();
	}
}
