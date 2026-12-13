using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufPassiveMoveBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	private readonly List<BattleActorBase> _0024PI = new List<BattleActorBase>();

	protected override void _0024oFC()
	{
		_0024Dq();
	}

	protected override void _0024LFC()
	{
		_0024XP();
		_0024YP();
		_0024zP();
	}

	private void _0024XP()
	{
		if (_0024iHC() != PositveMoveType.PositveMoveType_None)
		{
			if (_0024iHC() == PositveMoveType.PositveMoveType_TeleportToRandomFriendInRange)
			{
				_0024yP(_0024El(), m_owner);
				return;
			}
			ActorSkillBase activeSkill = _0024El()._0024SYC().ActiveSkill;
			_0024cq(_0024El(), _0024iHC(), _0024IHC(), activeSkill._0024RCA(), m_owner, activeSkill);
		}
	}

	private void _0024yP(IBattleActorEnv _1, BattleActorChar _1)
	{
		List<BattleActorChar> _2 = new List<BattleActorChar>();
		BattleActorCollector._0024scb(_1, _1, _0024IHC(), _1: false, ref _2);
		_2.RemoveAll((BattleActorChar battleActorChar2) => !BattleTeamTypeRelationship._0024FyA(_1, battleActorChar2));
		int index = _1._0024NAd(_2.Count);
		BattleActorChar battleActorChar = _2.get_Item(index);
		BattlePassiveMoveHelper._0024zcb(_1, _1, battleActorChar);
	}

	private void _0024YP()
	{
		if (_0024XgC() != PassiveMoveType.PassiveMoveType_None && _0024PI.Count != 0)
		{
			_0024ZP(_0024El(), m_owner, _0024eq(), _0024XgC(), _0024HHC());
		}
	}

	protected override bool _0024MFC()
	{
		if (_0024PI.Count == 1)
		{
			BattleActorBase battleActorBase = _0024PI.get_Item(0);
			if (battleActorBase._0024QbC() && !_0024kHC())
			{
				return false;
			}
			if (!_0024hHC() && battleActorBase == _0024El()._0024HAd())
			{
				return false;
			}
		}
		return _0024PI.Count > 0;
	}

	protected virtual bool _0024hHC()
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
		if (_1._0024QbC() && IsBreakWhenOwnerIsDead)
		{
			return;
		}
		switch (_1)
		{
		case PassiveMoveType.PassiveMoveType_PushByRemainedDistance:
		{
			ActorSkillBase activeSkill = _1._0024SYC().ActiveSkill;
			if (activeSkill != null && activeSkill._0024boC() == _1)
			{
				ConfigDataSkillRangeInfo skillRangeInfoBySkillFormType = SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(activeSkill._0024fEA());
				if (skillRangeInfoBySkillFormType != null && skillRangeInfoBySkillFormType.MaxSelectRange > 0)
				{
					BattlePassiveMoveHelper._0024pCb(_1, _1, _1, _1, skillRangeInfoBySkillFormType.MaxSelectRange, _0024ygC(), null, null, this, _1: true, _0024KHC());
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_Push:
		case PassiveMoveType.PassiveMoveType_Draw:
			BattlePassiveMoveHelper._0024pCb(_1, _1, _1, _1, _1, _0024ygC(), null, null, this, _1: true, _0024KHC());
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
		{
			foreach (BattleActorChar item in _1)
			{
				if (item._0024PeC() && !item._0024QbC())
				{
					Grid2D? grid2D = _0024aq(_1, _1, item, _1, _1, out var _2, out var _3);
					if (grid2D.HasValue)
					{
						_1._0024zZA(item, grid2D.Value, _1: false, 0, 0);
						_1._0024nDC(item);
					}
					if (_0024ygC().HasValue & _2)
					{
						item._0024jcC(_0024ygC().GetValueOrDefault(), 1, -1, BufSrcType.BuffApply, _1, null, null, this);
					}
					if (_0024KHC().HasValue & _3)
					{
						item._0024jcC(_0024KHC().GetValueOrDefault(), 1, -1, BufSrcType.BuffApply, _1, null, null, this);
					}
				}
			}
			break;
		}
		case PassiveMoveType.PassiveMoveType_RepulseDirectionShift:
		case PassiveMoveType.PassiveMoveType_AttractDirectionShift:
		case PassiveMoveType.PassiveMoveType_ReverseDirectionRepulseShift:
			BattlePassiveMoveHelper._0024UCb(_1, _1, _1, _1, _1, null, null, null, this);
			break;
		}
	}

	public Grid2D? _0024aq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, PassiveMoveType _1, int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		Grid2D? grid2D = null;
		if (_1 == _1._0024HAd())
		{
			return null;
		}
		Grid2D grid2D2 = _1._0024pbC();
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
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024afb(grid2D3.GetValueOrDefault(), grid2D4)))
			{
				BattlePassiveMoveHelper._0024dCb(_1, _1, grid2D.Value);
			}
		}
		return grid2D;
	}

	public Grid2D? _0024Aq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return null;
		}
		if (_1._0024pbC().m_x != _1._0024pbC().m_x && _1._0024pbC().m_y != _1._0024pbC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1._0024pbC().m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((_1._0024pbC().m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= _1; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((_1._0024pbC().m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= _1; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(_1._0024pbC().m_x + j, _1._0024pbC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(_1._0024pbC().m_x - j, _1._0024pbC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = _1._0024WbC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = _1._0024rad(item6);
			if (battleGrid == null)
			{
				_1 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if (battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC())
			{
				_1 = true;
				break;
			}
			if (!battleGrid._0024fH(_1))
			{
				_1 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024dH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)_1)._0024tNC()._0024EAd(_1, list2);
			_1._0024ybC();
			_1._0024zbC();
			_1._0024YbC();
		}
		return result;
	}

	public Grid2D? _0024bq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return null;
		}
		if (_1._0024pbC().m_x != _1._0024pbC().m_x && _1._0024pbC().m_y != _1._0024pbC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1._0024pbC().m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((_1._0024pbC().m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir == BattleDir.BattleDir_Up;
			for (int i = 1; i <= _1; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((_1._0024pbC().m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir == BattleDir.BattleDir_Right;
			for (int j = 1; j <= _1; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(_1._0024pbC().m_x + j, _1._0024pbC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(_1._0024pbC().m_x - j, _1._0024pbC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = _1._0024WbC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = _1._0024rad(item6);
			if (battleGrid == null)
			{
				_1 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if (battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC())
			{
				_1 = true;
				break;
			}
			if (!battleGrid._0024fH(_1))
			{
				_1 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024dH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)_1)._0024tNC()._0024EAd(_1, list2);
			_1._0024ybC();
			_1._0024zbC();
			_1._0024YbC();
		}
		return result;
	}

	public Grid2D? _0024Bq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1)
	{
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return null;
		}
		if (!BattleTeamTypeRelationship._0024FyA(_1, _1) && _1._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return null;
		}
		BattleGrid[,] array = _1._0024gYC();
		Grid2D grid2D = _1._0024pbC();
		Grid2D? result = GridUtility._0024ef(array, grid2D, (BattleGrid battleGrid) => _1._0024NI(battleGrid), _1._0024pbC());
		if (result.HasValue)
		{
			ActorSkillBase currentContextSkill = _1._0024SYC().CurrentContextSkill;
			if (currentContextSkill != null)
			{
				_1._0024dZC(_1, result.Value);
				currentContextSkill._0024KeA(_1);
			}
			else
			{
				_1._0024dZC(_1, result.Value, null, _1: true);
			}
		}
		return result;
	}

	protected void _0024cq(IBattleActorEnv _1, PositveMoveType _1, int _1, bool _1, BattleActorChar _1, ActorSkillBase _1)
	{
		if (_1._0024QbC())
		{
			return;
		}
		BattleGrid battleGrid = _1._0024aEA();
		List<BattleGrid> list = _1._0024cEA();
		BattleGrid battleGrid2 = null;
		switch (_1)
		{
		case PositveMoveType.PositveMoveType_TeleportToFar:
			BattlePassiveMoveHelper._0024vCb(_1, _1, _1, _1, false);
			break;
		case PositveMoveType.PositveMoveType_TeleportToFarWithSelect:
			BattlePassiveMoveHelper._0024bdb(_1, _1, _1);
			break;
		case PositveMoveType.PositveMoveType_MoveToFar:
		{
			if (!_1)
			{
				break;
			}
			Grid2D grid2D = Grid2D._0024dfb(battleGrid._0024dH(), m_owner._0024pbC());
			int num = int.MaxValue;
			BattleGrid battleGrid3 = null;
			for (int i = 0; i < list.Count; i++)
			{
				Grid2D grid2D2 = Grid2D._0024dfb(list.get_Item(i)._0024dH(), m_owner._0024pbC());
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
				if (!list.get_Item(i)._0024fH(_1))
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
			Grid2D grid2D3 = Grid2D._0024dfb(battleGrid3._0024dH(), _1._0024pbC());
			if (grid2D.m_x == 0)
			{
				if (grid2D.m_y > 0 && grid2D3.m_y > 1)
				{
					battleGrid2 = _1._0024nUc(_1._0024pbC().m_x, _1._0024pbC().m_y + grid2D3.m_y - 1);
				}
				else if (grid2D.m_y < 0 && grid2D3.m_y < -1)
				{
					battleGrid2 = _1._0024nUc(_1._0024pbC().m_x, _1._0024pbC().m_y + grid2D3.m_y + 1);
				}
			}
			else if (grid2D.m_y == 0)
			{
				if (grid2D.m_x > 0 && grid2D3.m_x > 1)
				{
					battleGrid2 = _1._0024nUc(_1._0024pbC().m_x + grid2D3.m_x - 1, _1._0024pbC().m_y);
				}
				else if (grid2D.m_x < 0 && grid2D3.m_x < -1)
				{
					battleGrid2 = _1._0024nUc(_1._0024pbC().m_x + grid2D3.m_x + 1, _1._0024pbC().m_y);
				}
			}
			if (battleGrid2 != null)
			{
				_1._0024dZC(_1, battleGrid2._0024dH());
				_1._0024wZA(_1, battleGrid2._0024dH(), _1: true, 0, 0);
				_1._0024nDC(_1);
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
		if (_0024hHC() && battleActorChar == _0024El()._0024HAd())
		{
			BattleGrid battleGrid = _1._0024aEA();
			if (battleGrid != null && battleGrid._0024jH() != null)
			{
				battleActorChar = battleGrid._0024jH();
			}
		}
		List<BattleActorChar> list = new List<BattleActorChar> { m_owner };
		BattlePassiveMoveHelper._0024pCb(_0024El(), battleActorChar, list, PassiveMoveType.PassiveMoveType_Push, _1, _0024JHC(), _1, null, this, _1: false, 0);
	}

	public void _0024dq(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1)
	{
		BattleGrid battleGrid = _1._0024WbC();
		BattleGrid battleGrid2 = _1._0024WbC();
		if (!battleGrid._0024FH(_1._0024jI()) || !battleGrid2._0024FH(_1._0024jI()))
		{
			return;
		}
		List<ActorBufTriggerable> list = _1._0024wBC<ActorBufTriggerable>(BufFuncType.BufFuncType_ExchangePosition);
		bool flag = false;
		foreach (ActorBufTriggerable item in list)
		{
			if (item._0024WFC())
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_1._0024dZC(_1, Grid2D.Null);
			_1._0024dZC(_1, Grid2D.Null);
			_1._0024dZC(_1, battleGrid2._0024dH());
			ActorSkillBase currentContextSkill = _1._0024SYC().CurrentContextSkill;
			if (currentContextSkill != null)
			{
				_1._0024dZC(_1, battleGrid._0024dH());
				currentContextSkill._0024KeA(_1);
			}
			else
			{
				_1._0024dZC(_1, battleGrid._0024dH(), null, _1: true);
			}
			_1._0024QZA(_1, battleGrid2._0024dH());
			_1._0024QZA(_1, battleGrid._0024dH());
			_1._0024bab();
		}
	}

	private void _0024Dq()
	{
		_0024PI.Clear();
		ActorSkillBase activeSkill = _0024El()._0024SYC().ActiveSkill;
		if (activeSkill == null || activeSkill._0024boC() != m_owner)
		{
			return;
		}
		foreach (BattleActorBase item in activeSkill._0024ZeA())
		{
			_0024PI.Add(item);
		}
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return _0024PI;
	}

	protected IEnumerable<BattleActorChar> _0024eq()
	{
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorBase item2 in _0024nFC())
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

	protected abstract PassiveMoveType _0024XgC();

	protected abstract int _0024HHC();

	protected abstract int? _0024ygC();

	protected abstract int? _0024KHC();

	protected abstract PositveMoveType _0024iHC();

	protected abstract int _0024IHC();

	protected abstract bool _0024jHC();

	protected virtual int? _0024JHC()
	{
		return null;
	}

	protected virtual bool _0024kHC()
	{
		return false;
	}
}
