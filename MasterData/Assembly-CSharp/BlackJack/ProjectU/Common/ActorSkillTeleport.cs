using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillTeleport(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillNonNormalAttackBase(p1, p2)
{
	protected readonly List<BattleActorChar> m_teleportTargets = new List<BattleActorChar>();

	protected readonly Dictionary<int, BattleGrid> m_actorId2Grid = new Dictionary<int, BattleGrid>();

	protected readonly List<BattleGrid> m_teleportDestGrids = new List<BattleGrid>();

	protected readonly List<BattleActorChar> m_teleportTargetsFinal = new List<BattleActorChar>();

	protected override bool _0024hTC(BattleGrid p1)
	{
		BattleActorChar p2 = _0024qUC(m_skillPipeSelectGrid);
		if (!_0024GTC(p1, p2))
		{
			return false;
		}
		BattleGrid p3 = _0024FTC(m_skillPipeSelectGrid);
		ListUsePool<BattleGrid> listUsePool = _0024mEA(p3, _0024jEA(), null);
		bool flag = listUsePool.Contains(p1);
		listUsePool._0024if();
		if (!flag)
		{
			flag = _0024EGA().Contains(p1);
		}
		return flag;
	}

	protected override bool _0024GTC(BattleGrid p1, BattleActorBase p2, BattleGrid p3 = null)
	{
		if (p2 == null)
		{
			return false;
		}
		if (p1 == null)
		{
			return false;
		}
		if (!p1._0024FH((BattleActorChar)p2))
		{
			return false;
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item != SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace && item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly && !_0024sEA(p1, p2))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<BattleGridInfo4Select> _0024dGA(Grid2D p1)
	{
		BattleGrid battleGrid = m_env._0024ZUC(p1);
		if (battleGrid == null)
		{
			return null;
		}
		if (!_0024ouC(battleGrid))
		{
			return null;
		}
		BattleActorChar battleActorChar = _0024qUC(battleGrid);
		if (battleActorChar == null)
		{
			return null;
		}
		List<BattleGridInfo4Select> list = new List<BattleGridInfo4Select>();
		BattleGrid p2 = _0024FTC(battleGrid);
		ListUsePool<BattleGrid> listUsePool = _0024mEA(p2, _0024jEA(), null);
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024wdA())._0024SDd();
		foreach (BattleGrid item3 in listUsePool)
		{
			if (!battleCompMap._0024DfC() || m_charOwner._0024xI(item3, battleCompMap))
			{
				BattleGridInfo4Select item = new BattleGridInfo4Select
				{
					m_battleGrid = item3
				};
				if (item3 != battleGrid && _0024GTC(item3, battleActorChar))
				{
					item.m_selectable = true;
				}
				list.Add(item);
			}
		}
		listUsePool._0024if();
		foreach (BattleGrid grid in _0024EGA())
		{
			if ((!battleCompMap._0024DfC() || m_charOwner._0024xI(grid, battleCompMap)) && list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_battleGrid == grid) < 0)
			{
				BattleGridInfo4Select item2 = new BattleGridInfo4Select
				{
					m_battleGrid = grid
				};
				if (grid != battleGrid && _0024GTC(grid, battleActorChar))
				{
					item2.m_selectable = true;
				}
				list.Add(item2);
			}
		}
		return list;
	}

	protected override bool _0024JuC(BattleGrid p1, BattleActorChar p2)
	{
		if (p2 != null)
		{
			return p1._0024FH(p2);
		}
		return true;
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		BattleActorChar battleActorChar = _0024qUC(p1);
		if (battleActorChar != null)
		{
			return _0024PUC(battleActorChar);
		}
		return false;
	}

	protected virtual bool _0024PUC(BattleActorBase p1)
	{
		if (m_env._0024wUC(p1))
		{
			return !p1._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
		}
		if (!p1._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return !p1._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport);
		}
		return false;
	}

	protected override void _0024QTC()
	{
		base._0024QTC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(skillPipeTarget._0024wgC());
		}
	}

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		bool flag = base._0024iTC(p1, p2, p3);
		if (flag && m_skillPipeSelectGrid2 == null)
		{
			m_skillPipeSelectGrid2 = p1;
			m_actorCharInSelectGrid2 = m_skillPipeSelectGrid2._0024JH();
			DebugUtility._0024VDb("ActorSkillTeleport.CastSkillPipeLineInit set Grid2:{0}", p1);
		}
		return flag;
	}

	protected override void _0024tTC()
	{
		if (m_conf.CastAreaFormType == SkillFormType.SkillFormType_SingleGridOrSelf)
		{
			m_skillPipeTargetList.Add(_0024qUC(m_skillPipeSelectGrid));
		}
		else
		{
			base._0024tTC();
		}
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		if (m_skillPipeSelectGrid2 != null)
		{
			if (m_skillPipeTargetList.Count == 1)
			{
				_0024DGA();
			}
			else
			{
				_0024eGA();
			}
		}
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_teleportTargets.Clear();
		m_actorId2Grid.Clear();
		m_teleportDestGrids.Clear();
		m_teleportTargetsFinal.Clear();
	}

	protected void _0024DGA()
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		BattleActorBase battleActorBase = m_skillPipeTargetList.get_Item(0);
		actionProcessAttackBase._0024Qab(battleActorBase._0024wgC());
		m_owner._0024fAb(battleActorBase, m_skillPipeSelectGrid2._0024DH(), p4: false, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024ERC()._0024hfd(battleActorBase as BattleActorChar, m_skillPipeSelectGrid2._0024DH());
		_0024neA(battleActorBase);
		_0024QUC(battleActorBase, m_skillPipeSelectGrid, m_skillPipeSelectGrid2, actionProcessAttackBase.m_id);
		m_charOwner._0024EjC(battleActorBase as BattleActorChar);
		m_charOwner._0024fjC(battleActorBase._0024wgC());
	}

	protected void _0024eGA()
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget is BattleActorChar battleActorChar && _0024PUC(battleActorChar))
			{
				m_teleportTargets.Add(battleActorChar);
			}
		}
		BattleGrid[,] p = m_env._0024ERC()._0024ked();
		foreach (BattleActorChar target in m_teleportTargets)
		{
			GridUtility._0024ef(p, m_skillPipeSelectGrid2._0024DH(), 1, (BattleGrid battleGrid) =>
			{
				if (battleGrid == null)
				{
					return false;
				}
				if (battleGrid._0024JH() != null && !m_teleportTargets.Contains(_0024qUC(battleGrid)))
				{
					return false;
				}
				if (m_teleportDestGrids.Contains(battleGrid))
				{
					return false;
				}
				if (battleGrid._0024gH(target._0024jI()))
				{
					m_actorId2Grid.Add(target._0024wgC(), battleGrid);
					m_teleportDestGrids.Add(battleGrid);
					return true;
				}
				return false;
			});
		}
		foreach (BattleActorChar teleportTarget in m_teleportTargets)
		{
			if (m_actorId2Grid.TryGetValue(teleportTarget._0024wgC(), out var value) && value != teleportTarget._0024oGC())
			{
				m_teleportTargetsFinal.Add(teleportTarget);
			}
		}
		IBattleActorEnv battleActorEnv = _0024wdA();
		foreach (BattleActorChar item in m_teleportTargetsFinal)
		{
			battleActorEnv._0024hfd(item, Grid2D.Null);
		}
		foreach (BattleActorChar item2 in m_teleportTargetsFinal)
		{
			if (!m_actorId2Grid.TryGetValue(item2._0024wgC(), out var value2))
			{
				value2 = item2._0024oGC();
			}
			BattleGrid p2 = item2._0024oGC();
			actionProcessAttackBase._0024Qab(item2._0024wgC());
			m_owner._0024fAb(item2, value2._0024DH(), p4: false, actionProcessAttackBase.m_id, 0);
			m_env._0024ERC()._0024hfd(item2, value2._0024DH());
			_0024neA(item2);
			_0024QUC(item2, p2, value2, actionProcessAttackBase.m_id);
			m_charOwner._0024EjC(item2);
			m_charOwner._0024fjC(item2._0024wgC());
		}
	}

	protected virtual BattleActorChar _0024qUC(BattleGrid p1)
	{
		return p1._0024JH();
	}

	protected virtual void _0024QUC(BattleActorBase p1, BattleGrid p2, BattleGrid p3, int p4)
	{
	}

	protected List<BattleGrid> _0024EGA()
	{
		int num = _0024fGA();
		if (num == 0)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		SkillFormType? skillFormType = _0024gGA();
		if (!skillFormType.HasValue)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		IBattleActorEnv battleActorEnv = m_env._0024ERC();
		List<BattleActorChar> list = (_0024FGA() ? battleActorEnv._0024rVC() : battleActorEnv._0024QVC());
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item in list)
		{
			if (m_owner._0024THC(item) && ActorBufTargetFilter._0024vx(m_owner, item, num, null, p5: false))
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
			ListUsePool<BattleGrid> listUsePool = _0024mEA(item2._0024oGC(), skillFormType.Value, null);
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

	protected int _0024fGA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected bool _0024FGA()
	{
		if (m_conf.FuncParams.Count > 1)
		{
			return m_conf.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	protected SkillFormType? _0024gGA()
	{
		if (m_conf.FuncParams.Count > 2)
		{
			int p = m_conf.FuncParams.get_Item(2);
			ConfigDataBufRangeToForm configDataBufRangeToForm = ConfigDataLoader.Instance.GetConfigDataBufRangeToForm(p);
			if (configDataBufRangeToForm != null)
			{
				return configDataBufRangeToForm.FormType;
			}
		}
		return null;
	}
}
