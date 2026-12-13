using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<BattleActorBase> _0024PI = new List<BattleActorBase>();

	protected override void _0024KkC()
	{
		_0024Dq();
	}

	protected override void _0024ikC()
	{
		_0024XP();
		_0024YP();
		_0024zP();
	}

	private void _0024XP()
	{
		if (_0024EmC() != PositveMoveType.PositveMoveType_None)
		{
			if (_0024EmC() == PositveMoveType.PositveMoveType_TeleportToRandomFriendInRange)
			{
				_0024yP(_0024El(), m_owner);
				return;
			}
			ActorSkillBase activeSkill = _0024El()._0024Udd().ActiveSkill;
			_0024cq(_0024El(), _0024EmC(), _0024fmC(), activeSkill._0024pCA(), m_owner, activeSkill);
		}
	}

	private void _0024yP(IBattleActorEnv _1, BattleActorChar _1)
	{
		List<BattleActorChar> _2 = new List<BattleActorChar>();
		BattleActorCollector._0024Tcb(_1, _1, _0024fmC(), _1: false, ref _2);
		_2.RemoveAll((BattleActorChar battleActorChar2) => !BattleTeamTypeRelationship._0024hyA(_1, battleActorChar2));
		int index = _1._0024Pfd(_2.Count);
		BattleActorChar battleActorChar = _2.get_Item(index);
		BattlePassiveMoveHelper._0024ACb(_1, _1, battleActorChar);
	}

	private void _0024YP()
	{
		if (_0024uKC() != PassiveMoveType.PassiveMoveType_None && _0024PI.Count != 0)
		{
			_0024ZP(_0024El(), m_owner, _0024eq(), _0024uKC(), _0024emC());
		}
	}

	protected override bool _0024jkC()
	{
		if (_0024PI.Count == 1)
		{
			BattleActorBase battleActorBase = _0024PI.get_Item(0);
			if (battleActorBase._0024MFC() && !_0024GmC())
			{
				return false;
			}
			if (!_0024DmC() && battleActorBase == _0024El()._0024Jfd())
			{
				return false;
			}
		}
		return _0024PI.Count > 0;
	}

	protected virtual bool _0024DmC()
	{
		return false;
	}

	private void _0024zP()
	{
		if (_0024PI.Count != 0)
		{
			_0024dq(_0024El(), m_owner, _0024PI.get_Item(0) as BattleActorChar);
		}
	}

	protected void _0024ZP(IBattleActorEnv _1, BattleActorChar _1, IEnumerable<BattleActorChar> _1, PassiveMoveType _1, int _1)
	{
		if (_1._0024MFC() && IsBreakWhenOwnerIsDead)
		{
			return;
		}
		switch (_1)
		{
		case PassiveMoveType.PassiveMoveType_PushByRemainedDistance:
		{
			ActorSkillBase activeSkill = _1._0024Udd().ActiveSkill;
			if (activeSkill != null && activeSkill._0024ysC() == _1)
			{
				ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(activeSkill._0024dEA());
				if (skillRangeInfoBySkillFormType != null && skillRangeInfoBySkillFormType.MaxSelectRange > 0)
				{
					BattlePassiveMoveHelper._0024QCb(_1, _1, _1, _1, skillRangeInfoBySkillFormType.MaxSelectRange, _0024UKC(), null, null, this, _1: true, _0024hmC());
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_Push:
		case PassiveMoveType.PassiveMoveType_Draw:
			BattlePassiveMoveHelper._0024QCb(_1, _1, _1, _1, _1, _0024UKC(), null, null, this, _1: true, _0024hmC());
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
		{
			foreach (BattleActorChar item in _1)
			{
				if (item._0024lIC() && !item._0024MFC())
				{
					Grid2D? grid2D = _0024aq(_1, _1, item, _1, _1, out var _2, out var _3);
					if (grid2D.HasValue)
					{
						_1._0024Aab(item, grid2D.Value, _1: false, 0, 0);
						_1._0024IiC(item);
					}
					if (_0024UKC().HasValue & _2)
					{
						item._0024EGC(_0024UKC().GetValueOrDefault(), 1, -1, BufSrcType.BuffApply, _1, null, null, this);
					}
					if (_0024hmC().HasValue & _3)
					{
						item._0024EGC(_0024hmC().GetValueOrDefault(), 1, -1, BufSrcType.BuffApply, _1, null, null, this);
					}
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_RepulseDirectionShift:
		case PassiveMoveType.PassiveMoveType_AttractDirectionShift:
		case PassiveMoveType.PassiveMoveType_ReverseDirectionRepulseShift:
			BattlePassiveMoveHelper._0024wCb(_1, _1, _1, _1, _1, null, null, null, this);
			break;
		}
	}

	public Grid2D? _0024aq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, PassiveMoveType _1, int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		Grid2D? grid2D = null;
		if (_1 == _1._0024Jfd())
		{
			return null;
		}
		Grid2D grid2D2 = _1._0024lFC();
		switch (_1)
		{
		case PassiveMoveType.PassiveMoveType_Push:
			grid2D = _0024Aq(_1, _1, _1, _1, out _1, out _1);
			break;
		case PassiveMoveType.PassiveMoveType_Draw:
			grid2D = _0024bq(_1, _1, _1, _1, out _1, out _1);
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
			grid2D = _0024Bq(_1, _1, _1);
			break;
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D grid2D4 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024Bfb(grid2D3.GetValueOrDefault(), grid2D4)))
			{
				BattlePassiveMoveHelper._0024ECb(_1, _1, grid2D.Value);
			}
		}
		return grid2D;
	}

	public Grid2D? _0024Aq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		if (_1._0024bGC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return null;
		}
		if (_1._0024lFC().m_x != _1._0024lFC().m_x && _1._0024lFC().m_y != _1._0024lFC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1._0024lFC().m_x == _1._0024lFC().m_x)
		{
			BattleDir battleDir = ((_1._0024lFC().m_y <= _1._0024lFC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= _1; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(_1._0024lFC().m_x, _1._0024lFC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(_1._0024lFC().m_x, _1._0024lFC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((_1._0024lFC().m_x > _1._0024lFC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= _1; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(_1._0024lFC().m_x + j, _1._0024lFC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(_1._0024lFC().m_x - j, _1._0024lFC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = _1._0024SFC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = _1._0024tEd(item6);
			if (battleGrid == null)
			{
				_1 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !battleActorChar._0024MFC() && !battleActorChar._0024ojC())
			{
				_1 = true;
				break;
			}
			if (!battleGrid._0024FH(_1))
			{
				_1 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)_1)._0024qsC()._0024Gfd(_1, list2);
			_1._0024uFC();
			_1._0024vFC();
			_1._0024UFC();
		}
		return result;
	}

	public Grid2D? _0024bq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		if (_1._0024bGC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return null;
		}
		if (_1._0024lFC().m_x != _1._0024lFC().m_x && _1._0024lFC().m_y != _1._0024lFC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1._0024lFC().m_x == _1._0024lFC().m_x)
		{
			BattleDir battleDir = ((_1._0024lFC().m_y <= _1._0024lFC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir == BattleDir.BattleDir_Up;
			for (int i = 1; i <= _1; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(_1._0024lFC().m_x, _1._0024lFC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(_1._0024lFC().m_x, _1._0024lFC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((_1._0024lFC().m_x > _1._0024lFC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir == BattleDir.BattleDir_Right;
			for (int j = 1; j <= _1; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(_1._0024lFC().m_x + j, _1._0024lFC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(_1._0024lFC().m_x - j, _1._0024lFC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = _1._0024SFC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = _1._0024tEd(item6);
			if (battleGrid == null)
			{
				_1 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !battleActorChar._0024MFC() && !battleActorChar._0024ojC())
			{
				_1 = true;
				break;
			}
			if (!battleGrid._0024FH(_1))
			{
				_1 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)_1)._0024qsC()._0024Gfd(_1, list2);
			_1._0024uFC();
			_1._0024vFC();
			_1._0024UFC();
		}
		return result;
	}

	public Grid2D? _0024Bq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1)
	{
		if (_1._0024bGC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return null;
		}
		if (!BattleTeamTypeRelationship._0024hyA(_1, _1) && _1._0024bGC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return null;
		}
		BattleGrid[,] array = _1._0024idd();
		Grid2D grid2D = _1._0024lFC();
		Grid2D? result = GridUtility._0024Ef(array, grid2D, (BattleGrid battleGrid) => _1._0024NI(battleGrid), _1._0024lFC());
		if (result.HasValue)
		{
			ActorSkillBase currentContextSkill = _1._0024Udd().CurrentContextSkill;
			if (currentContextSkill != null)
			{
				_1._0024fed(_1, result.Value);
				currentContextSkill._0024IeA(_1);
			}
			else
			{
				_1._0024fed(_1, result.Value, null, _1: true);
			}
		}
		return result;
	}

	protected void _0024cq(IBattleActorEnv _1, PositveMoveType _1, int _1, bool _1, BattleActorChar _1, ActorSkillBase _1)
	{
		if (_1._0024MFC())
		{
			return;
		}
		BattleGrid battleGrid = _1._0024yeA();
		List<BattleGrid> list = _1._0024aEA();
		BattleGrid battleGrid2 = null;
		switch (_1)
		{
		case PositveMoveType.PositveMoveType_TeleportToFar:
			BattlePassiveMoveHelper._0024WCb(_1, _1, _1, _1, false);
			break;
		case PositveMoveType.PositveMoveType_TeleportToFarWithSelect:
			BattlePassiveMoveHelper._0024Cdb(_1, _1, _1);
			break;
		case PositveMoveType.PositveMoveType_MoveToFar:
		{
			if (!_1)
			{
				break;
			}
			Grid2D grid2D = Grid2D._0024Efb(battleGrid._0024DH(), m_owner._0024lFC());
			int num = int.MaxValue;
			BattleGrid battleGrid3 = null;
			for (int i = 0; i < list.Count; i++)
			{
				Grid2D grid2D2 = Grid2D._0024Efb(list.get_Item(i)._0024DH(), m_owner._0024lFC());
				if (grid2D.m_x == 0)
				{
					if (grid2D2.m_x != 0 || grid2D.m_y * grid2D2.m_y <= 0)
					{
						continue;
					}
				}
				else if (grid2D.m_y == 0 && (grid2D2.m_y != 0 || grid2D.m_x * grid2D2.m_x <= 0))
				{
					continue;
				}
				if (!list.get_Item(i)._0024FH(_1))
				{
					int num2 = Math.Abs(grid2D2.m_y) + Math.Abs(grid2D2.m_x);
					if (num2 < num)
					{
						num = num2;
						battleGrid3 = list.get_Item(i);
					}
				}
			}
			if (battleGrid3 == null || num <= 1)
			{
				break;
			}
			Grid2D grid2D3 = Grid2D._0024Efb(battleGrid3._0024DH(), _1._0024lFC());
			if (grid2D.m_x == 0)
			{
				if (grid2D.m_y > 0 && grid2D3.m_y > 1)
				{
					battleGrid2 = _1._0024jzc(_1._0024lFC().m_x, _1._0024lFC().m_y + grid2D3.m_y - 1);
				}
				else if (grid2D.m_y < 0 && grid2D3.m_y < -1)
				{
					battleGrid2 = _1._0024jzc(_1._0024lFC().m_x, _1._0024lFC().m_y + grid2D3.m_y + 1);
				}
			}
			else if (grid2D.m_y == 0)
			{
				if (grid2D.m_x > 0 && grid2D3.m_x > 1)
				{
					battleGrid2 = _1._0024jzc(_1._0024lFC().m_x + grid2D3.m_x - 1, _1._0024lFC().m_y);
				}
				else if (grid2D.m_x < 0 && grid2D3.m_x < -1)
				{
					battleGrid2 = _1._0024jzc(_1._0024lFC().m_x + grid2D3.m_x + 1, _1._0024lFC().m_y);
				}
			}
			if (battleGrid2 != null)
			{
				_1._0024fed(_1, battleGrid2._0024DH());
				_1._0024XZA(_1, battleGrid2._0024DH(), _1: true, 0, 0);
				_1._0024IiC(_1);
			}
			break;
		}
		case PositveMoveType.PositveMoveType_ReversePush:
			_0024Cq(_1, _1);
			break;
		case PositveMoveType.PositveMoveType_TeleportToRandomFriendInRange:
		case PositveMoveType.PositveMoveType_TeleportToSelectGrid:
			break;
		}
	}

	protected void _0024Cq(int _1, ActorSkillBase _1)
	{
		if (_0024PI.Count == 0)
		{
			return;
		}
		BattleActorChar battleActorChar = _0024PI.get_Item(0) as BattleActorChar;
		if (_0024DmC() && battleActorChar == _0024El()._0024Jfd())
		{
			BattleGrid battleGrid = _1._0024yeA();
			if (battleGrid != null && battleGrid._0024JH() != null)
			{
				battleActorChar = battleGrid._0024JH();
			}
		}
		List<BattleActorChar> list = new List<BattleActorChar> { m_owner };
		BattlePassiveMoveHelper._0024QCb(_0024El(), battleActorChar, list, PassiveMoveType.PassiveMoveType_Push, _1, _0024gmC(), _1, null, this, _1: false, 0);
	}

	public void _0024dq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1)
	{
		BattleGrid battleGrid = _1._0024SFC();
		BattleGrid battleGrid2 = _1._0024SFC();
		if (!battleGrid._0024gH(_1._0024jI()) || !battleGrid2._0024gH(_1._0024jI()))
		{
			return;
		}
		List<ActorBufTriggerable> list = _1._0024RgC<ActorBufTriggerable>(BufFuncType.BufFuncType_ExchangePosition);
		bool flag = false;
		foreach (ActorBufTriggerable item in list)
		{
			if (item._0024tkC())
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_1._0024fed(_1, Grid2D.Null);
			_1._0024fed(_1, Grid2D.Null);
			_1._0024fed(_1, battleGrid2._0024DH());
			ActorSkillBase currentContextSkill = _1._0024Udd().CurrentContextSkill;
			if (currentContextSkill != null)
			{
				_1._0024fed(_1, battleGrid._0024DH());
				currentContextSkill._0024IeA(_1);
			}
			else
			{
				_1._0024fed(_1, battleGrid._0024DH(), null, _1: true);
			}
			_1._0024sZA(_1, battleGrid2._0024DH());
			_1._0024sZA(_1, battleGrid._0024DH());
			_1._0024Cab();
		}
	}

	private void _0024Dq()
	{
		_0024PI.Clear();
		ActorSkillBase activeSkill = _0024El()._0024Udd().ActiveSkill;
		if (activeSkill == null || activeSkill._0024ysC() != m_owner)
		{
			return;
		}
		foreach (BattleActorBase item in activeSkill._0024XeA())
		{
			_0024PI.Add(item);
		}
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return _0024PI;
	}

	protected IEnumerable<BattleActorChar> _0024eq()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorBase item2 in _0024JkC())
		{
			if (item2 is BattleActorChar item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	protected int? _0024Eq(int _1)
	{
		if (m_confInfo.FuncParams.Count <= _1 || m_confInfo.FuncParams.get_Item(_1) == -1 || m_confInfo.FuncParams.get_Item(_1) == 0)
		{
			return null;
		}
		return m_confInfo.FuncParams.get_Item(_1);
	}

	protected abstract PassiveMoveType _0024uKC();

	protected abstract int _0024emC();

	protected abstract int? _0024UKC();

	protected abstract int? _0024hmC();

	protected abstract PositveMoveType _0024EmC();

	protected abstract int _0024fmC();

	protected abstract bool _0024FmC();

	protected virtual int? _0024gmC()
	{
		return null;
	}

	protected virtual bool _0024GmC()
	{
		return false;
	}
}
