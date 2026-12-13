using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleport(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillNonNormalAttackBase(_1, _1)
{
	protected readonly List<BattleActorChar> m_teleportTargets = new List<BattleActorChar>();

	protected readonly Dictionary<int, BattleGrid> m_actorId2Grid = new Dictionary<int, BattleGrid>();

	protected readonly List<BattleGrid> m_teleportDestGrids = new List<BattleGrid>();

	protected readonly List<BattleActorChar> m_teleportTargetsFinal = new List<BattleActorChar>();

	protected override bool _0024ISC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _0024PTC(m_skillPipeSelectGrid);
		if (!_0024iSC(_1, battleActorChar))
		{
			return false;
		}
		BattleGrid battleGrid = _0024hSC(m_skillPipeSelectGrid);
		ListUsePool<BattleGrid> listUsePool = _0024HEA(battleGrid, _0024EEA(), null);
		bool flag = listUsePool.Contains(_1);
		listUsePool._0024if();
		if (!flag)
		{
			flag = _0024qgA().Contains(_1);
		}
		return flag;
	}

	protected override bool _0024iSC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == null)
		{
			return false;
		}
		if (!_1._0024FH((BattleActorChar)_1))
		{
			return false;
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item != SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace && item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly && !_0024nEA(_1, _1))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<BattleGridInfo4Select> _0024OgA(Grid2D _1)
	{
		BattleGrid battleGrid = m_env._0024zTC(_1);
		if (battleGrid == null)
		{
			return null;
		}
		if (!_0024otC(battleGrid))
		{
			return null;
		}
		BattleActorChar battleActorChar = _0024PTC(battleGrid);
		if (battleActorChar == null)
		{
			return null;
		}
		List<BattleGridInfo4Select> list = new List<BattleGridInfo4Select>();
		BattleGrid battleGrid2 = _0024hSC(battleGrid);
		ListUsePool<BattleGrid> listUsePool = _0024HEA(battleGrid2, _0024EEA(), null);
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024rdA())._0024QCd();
		foreach (BattleGrid item3 in listUsePool)
		{
			if (!battleCompMap._0024ieC() || m_charOwner._0024xI(item3, battleCompMap))
			{
				BattleGridInfo4Select item = new BattleGridInfo4Select
				{
					m_battleGrid = item3
				};
				if (item3 != battleGrid && _0024iSC(item3, battleActorChar))
				{
					item.m_selectable = true;
				}
				list.Add(item);
			}
		}
		listUsePool._0024if();
		foreach (BattleGrid grid in _0024qgA())
		{
			if ((!battleCompMap._0024ieC() || m_charOwner._0024xI(grid, battleCompMap)) && list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_battleGrid == grid) < 0)
			{
				BattleGridInfo4Select item2 = new BattleGridInfo4Select
				{
					m_battleGrid = grid
				};
				if (grid != battleGrid && _0024iSC(grid, battleActorChar))
				{
					item2.m_selectable = true;
				}
				list.Add(item2);
			}
		}
		return list;
	}

	protected override bool _0024JtC(BattleGrid _1, BattleActorChar _1)
	{
		if (_1 != null)
		{
			return _1._0024FH(_1);
		}
		return true;
	}

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		BattleActorChar battleActorChar = _0024PTC(_1);
		if (battleActorChar != null)
		{
			return _0024pTC(battleActorChar);
		}
		return false;
	}

	protected virtual bool _0024pTC(BattleActorBase _1)
	{
		if (m_env._0024VTC(_1))
		{
			return !_1._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
		}
		if (!_1._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return !_1._0024bGC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport);
		}
		return false;
	}

	protected override void _0024rSC()
	{
		base._0024rSC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(skillPipeTarget._0024AFC());
		}
	}

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		bool flag = base._0024JSC(_1, _1, _1);
		if (flag && m_skillPipeSelectGrid2 == null)
		{
			m_skillPipeSelectGrid2 = _1;
			m_actorCharInSelectGrid2 = m_skillPipeSelectGrid2._0024JH();
			DebugUtility._0024qdb("ActorSkillTeleport.CastSkillPipeLineInit set Grid2:{0}", _1);
		}
		return flag;
	}

	protected override void _0024tSC()
	{
		if (m_conf.CastAreaFormType == SkillFormType.SkillFormType_SingleGridOrSelf)
		{
			m_skillPipeTargetList.Add(_0024PTC(m_skillPipeSelectGrid));
		}
		else
		{
			base._0024tSC();
		}
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (m_skillPipeSelectGrid2 != null)
		{
			if (m_skillPipeTargetList.Count == 1)
			{
				_0024pgA();
			}
			else
			{
				_0024PgA();
			}
		}
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_teleportTargets.Clear();
		m_actorId2Grid.Clear();
		m_teleportDestGrids.Clear();
		m_teleportTargetsFinal.Clear();
	}

	protected void _0024pgA()
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		BattleActorBase battleActorBase = m_skillPipeTargetList.get_Item(0);
		actionProcessAttackBase._0024mZA(battleActorBase._0024AFC());
		m_owner._0024Aab(battleActorBase, m_skillPipeSelectGrid2._0024DH(), _1: false, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024gQC()._0024fed(battleActorBase as BattleActorChar, m_skillPipeSelectGrid2._0024DH());
		_0024IeA(battleActorBase);
		_0024qTC(battleActorBase, m_skillPipeSelectGrid, m_skillPipeSelectGrid2, actionProcessAttackBase.m_id);
		m_charOwner._0024IiC(battleActorBase as BattleActorChar);
		m_charOwner._0024jiC(battleActorBase._0024AFC());
	}

	protected void _0024PgA()
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget is BattleActorChar battleActorChar && _0024pTC(battleActorChar))
			{
				m_teleportTargets.Add(battleActorChar);
			}
		}
		BattleGrid[,] array = m_env._0024gQC()._0024idd();
		foreach (BattleActorChar target in m_teleportTargets)
		{
			GridUtility._0024ef(array, m_skillPipeSelectGrid2._0024DH(), 1, (BattleGrid battleGrid2) =>
			{
				if (battleGrid2 == null)
				{
					return false;
				}
				if (battleGrid2._0024JH() != null && !m_teleportTargets.Contains(_0024PTC(battleGrid2)))
				{
					return false;
				}
				if (m_teleportDestGrids.Contains(battleGrid2))
				{
					return false;
				}
				if (battleGrid2._0024gH(target._0024jI()))
				{
					m_actorId2Grid.Add(target._0024AFC(), battleGrid2);
					m_teleportDestGrids.Add(battleGrid2);
					return true;
				}
				return false;
			});
		}
		foreach (BattleActorChar teleportTarget in m_teleportTargets)
		{
			if (m_actorId2Grid.TryGetValue(teleportTarget._0024AFC(), out var value) && value != teleportTarget._0024SFC())
			{
				m_teleportTargetsFinal.Add(teleportTarget);
			}
		}
		IBattleActorEnv battleActorEnv = _0024rdA();
		foreach (BattleActorChar item in m_teleportTargetsFinal)
		{
			battleActorEnv._0024fed(item, Grid2D.Null);
		}
		foreach (BattleActorChar item2 in m_teleportTargetsFinal)
		{
			if (!m_actorId2Grid.TryGetValue(item2._0024AFC(), out var value2))
			{
				value2 = item2._0024SFC();
			}
			BattleGrid battleGrid = item2._0024SFC();
			actionProcessAttackBase._0024mZA(item2._0024AFC());
			m_owner._0024Aab(item2, value2._0024DH(), _1: false, actionProcessAttackBase.m_id, 0);
			m_env._0024gQC()._0024fed(item2, value2._0024DH());
			_0024IeA(item2);
			_0024qTC(item2, battleGrid, value2, actionProcessAttackBase.m_id);
			m_charOwner._0024IiC(item2);
			m_charOwner._0024jiC(item2._0024AFC());
		}
	}

	protected virtual BattleActorChar _0024PTC(BattleGrid _1)
	{
		return _1._0024JH();
	}

	protected virtual void _0024qTC(BattleActorBase _1, BattleGrid _1, BattleGrid _1, int _1)
	{
	}

	protected List<BattleGrid> _0024qgA()
	{
		int num = _0024QgA();
		if (num == 0)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		SkillFormType? skillFormType = _0024RgA();
		if (!skillFormType.HasValue)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		IBattleActorEnv battleActorEnv = m_env._0024gQC();
		List<BattleActorChar> list = (_0024rgA() ? battleActorEnv._0024QUC() : battleActorEnv._0024qUC());
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item in list)
		{
			if (m_owner._0024XGC(item) && ActorBufTargetFilter._0024vT(m_owner, item, num, null, false))
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		List<BattleGrid> list3 = new List<BattleGrid>();
		foreach (BattleActorChar item2 in list2)
		{
			ListUsePool<BattleGrid> listUsePool = _0024HEA(item2._0024SFC(), skillFormType.Value, null);
			foreach (BattleGrid item3 in listUsePool)
			{
				if (!list3.Contains(item3))
				{
					list3.Add(item3);
				}
			}
			listUsePool._0024if();
		}
		return list3;
	}

	protected int _0024QgA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected bool _0024rgA()
	{
		if (m_conf.FuncParams.Count > 1)
		{
			return m_conf.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	protected SkillFormType? _0024RgA()
	{
		if (m_conf.FuncParams.Count > 2)
		{
			int num = m_conf.FuncParams.get_Item(2);
			ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(num);
			if (configDataBufRangeToForm != null)
			{
				return configDataBufRangeToForm.FormType;
			}
		}
		return null;
	}
}
