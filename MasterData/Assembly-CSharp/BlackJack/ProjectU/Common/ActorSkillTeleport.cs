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

	protected override bool _0024LoC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _0024tpC(m_skillPipeSelectGrid);
		if (!_0024loC(_1, battleActorChar))
		{
			return false;
		}
		BattleGrid battleGrid = _0024koC(m_skillPipeSelectGrid);
		ListUsePool<BattleGrid> listUsePool = _0024JEA(battleGrid, _0024GEA(), null);
		bool flag = listUsePool.Contains(_1);
		listUsePool._0024Hf();
		if (!flag)
		{
			flag = _0024tgA().Contains(_1);
		}
		return flag;
	}

	protected override bool _0024loC(BattleGrid _1, BattleActorBase _1, BattleGrid _1 = null)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == null)
		{
			return false;
		}
		if (!_1._0024fH((BattleActorChar)_1))
		{
			return false;
		}
		foreach (SkillTargetGridSelectCondType item in m_conf.GridSelectCond2)
		{
			if (item != SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpace && item == SkillTargetGridSelectCondType.SkillTargetGridSelectCondType_OpenSpaceNearFriendly && !_0024pEA(_1, _1))
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<BattleGridInfo4Select> _0024RgA(Grid2D _1)
	{
		BattleGrid battleGrid = m_env._0024CPC(_1);
		if (battleGrid == null)
		{
			return null;
		}
		if (!_0024ROC(battleGrid))
		{
			return null;
		}
		BattleActorChar battleActorChar = _0024tpC(battleGrid);
		if (battleActorChar == null)
		{
			return null;
		}
		List<BattleGridInfo4Select> list = new List<BattleGridInfo4Select>();
		BattleGrid battleGrid2 = _0024koC(battleGrid);
		ListUsePool<BattleGrid> listUsePool = _0024JEA(battleGrid2, _0024GEA(), null);
		IBattleCompMap battleCompMap = ((IBattleCompOwner)_0024TdA())._0024OyC();
		foreach (BattleGrid item3 in listUsePool)
		{
			if (!battleCompMap._0024MZc() || m_charOwner._0024xI(item3, battleCompMap))
			{
				BattleGridInfo4Select item = new BattleGridInfo4Select
				{
					m_battleGrid = item3
				};
				if (item3 != battleGrid && _0024loC(item3, battleActorChar))
				{
					item.m_selectable = true;
				}
				list.Add(item);
			}
		}
		listUsePool._0024Hf();
		foreach (BattleGrid grid in _0024tgA())
		{
			if ((!battleCompMap._0024MZc() || m_charOwner._0024xI(grid, battleCompMap)) && list.FindIndex((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_battleGrid == grid) < 0)
			{
				BattleGridInfo4Select item2 = new BattleGridInfo4Select
				{
					m_battleGrid = grid
				};
				if (grid != battleGrid && _0024loC(grid, battleActorChar))
				{
					item2.m_selectable = true;
				}
				list.Add(item2);
			}
		}
		return list;
	}

	protected override bool _0024nOC(BattleGrid _1, BattleActorChar _1)
	{
		if (_1 != null)
		{
			return _1._0024fH(_1);
		}
		return true;
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		BattleActorChar battleActorChar = _0024tpC(_1);
		if (battleActorChar != null)
		{
			return _0024SpC(battleActorChar);
		}
		return false;
	}

	protected virtual bool _0024SpC(BattleActorBase _1)
	{
		if (m_env._0024zpC(_1))
		{
			return !_1._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportPostive);
		}
		if (!_1._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return !_1._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport);
		}
		return false;
	}

	protected override void _0024uoC()
	{
		base._0024uoC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			m_processSkillHead.m_targetActorIdsPositiveMove.Add(skillPipeTarget._0024EbC());
		}
	}

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		bool flag = base._0024MoC(_1, _1, _1);
		if (flag && m_skillPipeSelectGrid2 == null)
		{
			m_skillPipeSelectGrid2 = _1;
			m_actorCharInSelectGrid2 = m_skillPipeSelectGrid2._0024jH();
			DebugUtility._0024Odb("ActorSkillTeleport.CastSkillPipeLineInit set Grid2:{0}", _1);
		}
		return flag;
	}

	protected override void _0024WoC()
	{
		if (m_conf.CastAreaFormType == SkillFormType.SkillFormType_SingleGridOrSelf)
		{
			m_skillPipeTargetList.Add(_0024tpC(m_skillPipeSelectGrid));
		}
		else
		{
			base._0024WoC();
		}
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (m_skillPipeSelectGrid2 != null)
		{
			if (m_skillPipeTargetList.Count == 1)
			{
				_0024sgA();
			}
			else
			{
				_0024SgA();
			}
		}
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_teleportTargets.Clear();
		m_actorId2Grid.Clear();
		m_teleportDestGrids.Clear();
		m_teleportTargetsFinal.Clear();
	}

	protected void _0024sgA()
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		BattleActorBase battleActorBase = m_skillPipeTargetList.get_Item(0);
		actionProcessAttackBase._0024KZA(battleActorBase._0024EbC());
		m_owner._0024zZA(battleActorBase, m_skillPipeSelectGrid2._0024dH(), _1: false, actionProcessAttackBase?.m_id ?? 0, 0);
		m_env._0024JmC()._0024dZC(battleActorBase as BattleActorChar, m_skillPipeSelectGrid2._0024dH());
		_0024KeA(battleActorBase);
		_0024TpC(battleActorBase, m_skillPipeSelectGrid, m_skillPipeSelectGrid2, actionProcessAttackBase.m_id);
		m_charOwner._0024nDC(battleActorBase as BattleActorChar);
		m_charOwner._0024NDC(battleActorBase._0024EbC());
	}

	protected void _0024SgA()
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		foreach (BattleActorBase skillPipeTarget in m_skillPipeTargetList)
		{
			if (skillPipeTarget is BattleActorChar battleActorChar && _0024SpC(battleActorChar))
			{
				m_teleportTargets.Add(battleActorChar);
			}
		}
		BattleGrid[,] array = m_env._0024JmC()._0024gYC();
		foreach (BattleActorChar target in m_teleportTargets)
		{
			GridUtility._0024Df(array, m_skillPipeSelectGrid2._0024dH(), 1, (BattleGrid battleGrid2) =>
			{
				if (battleGrid2 == null)
				{
					return false;
				}
				if (battleGrid2._0024jH() != null && !m_teleportTargets.Contains(_0024tpC(battleGrid2)))
				{
					return false;
				}
				if (m_teleportDestGrids.Contains(battleGrid2))
				{
					return false;
				}
				if (battleGrid2._0024FH(target._0024jI()))
				{
					m_actorId2Grid.Add(target._0024EbC(), battleGrid2);
					m_teleportDestGrids.Add(battleGrid2);
					return true;
				}
				return false;
			});
		}
		foreach (BattleActorChar teleportTarget in m_teleportTargets)
		{
			if (m_actorId2Grid.TryGetValue(teleportTarget._0024EbC(), out var value) && value != teleportTarget._0024WbC())
			{
				m_teleportTargetsFinal.Add(teleportTarget);
			}
		}
		IBattleActorEnv battleActorEnv = _0024TdA();
		foreach (BattleActorChar item in m_teleportTargetsFinal)
		{
			battleActorEnv._0024dZC(item, Grid2D.Null);
		}
		foreach (BattleActorChar item2 in m_teleportTargetsFinal)
		{
			if (!m_actorId2Grid.TryGetValue(item2._0024EbC(), out var value2))
			{
				value2 = item2._0024WbC();
			}
			BattleGrid battleGrid = item2._0024WbC();
			actionProcessAttackBase._0024KZA(item2._0024EbC());
			m_owner._0024zZA(item2, value2._0024dH(), _1: false, actionProcessAttackBase.m_id, 0);
			m_env._0024JmC()._0024dZC(item2, value2._0024dH());
			_0024KeA(item2);
			_0024TpC(item2, battleGrid, value2, actionProcessAttackBase.m_id);
			m_charOwner._0024nDC(item2);
			m_charOwner._0024NDC(item2._0024EbC());
		}
	}

	protected virtual BattleActorChar _0024tpC(BattleGrid _1)
	{
		return _1._0024jH();
	}

	protected virtual void _0024TpC(BattleActorBase _1, BattleGrid _1, BattleGrid _1, int _1)
	{
	}

	protected List<BattleGrid> _0024tgA()
	{
		int num = _0024TgA();
		if (num == 0)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		SkillFormType? skillFormType = _0024UgA();
		if (!skillFormType.HasValue)
		{
			return EnumerableEmptyRefs.EmptyGridLst;
		}
		IBattleActorEnv battleActorEnv = m_env._0024JmC();
		List<BattleActorChar> list = (_0024ugA() ? battleActorEnv._0024oqC() : battleActorEnv._0024NqC());
		List<BattleActorChar> list2 = new List<BattleActorChar>();
		foreach (BattleActorChar item in list)
		{
			if (m_owner._0024cCC(item) && ActorBufTargetFilter._0024VT(m_owner, item, num, null, false))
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
			ListUsePool<BattleGrid> listUsePool = _0024JEA(item2._0024WbC(), skillFormType.Value, null);
			foreach (BattleGrid item3 in listUsePool)
			{
				if (!list3.Contains(item3))
				{
					list3.Add(item3);
				}
			}
			listUsePool._0024Hf();
		}
		return list3;
	}

	protected int _0024TgA()
	{
		if (m_conf.FuncParams.Count > 0)
		{
			return m_conf.FuncParams.get_Item(0);
		}
		return 0;
	}

	protected bool _0024ugA()
	{
		if (m_conf.FuncParams.Count > 1)
		{
			return m_conf.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	protected SkillFormType? _0024UgA()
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
