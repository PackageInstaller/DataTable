using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public sealed class BattlePassiveMoveHelper
{
	public static void _0024Ycb(IBattleActorEnv _1, BattleGrid _1, BattleDir? _1, List<BattleActorBase> _1, int _1, int _1 = 0, int _1 = 0, BattleActorBase _1 = null)
	{
		List<BattleActorBase> list = _1.ToList();
		List<BattleGrid> list2 = SkillFormHelper._0024Ay(_1, _1, _1, _1) as List<BattleGrid>;
		if (_1 != 0)
		{
			BattleActorCollector._0024Scb(null, _1, list, _1, _1);
		}
		int num = list.Count;
		if (num > _1 && _1 > 0)
		{
			num = _1;
		}
		for (int i = 0; i < num; i++)
		{
			if (!(list.get_Item(i) is BattleActorChar battleActorChar) || battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) || battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_RandomShiftImmune) || (_1 != null && !BattleTeamTypeRelationship._0024FyA(_1, battleActorChar) && battleActorChar._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)))
			{
				continue;
			}
			int num2 = _1._0024NAd(list2.Count);
			for (int j = 0; j < list2.Count; j++)
			{
				int num3 = j + num2;
				if (num3 >= list2.Count)
				{
					num3 -= list2.Count;
				}
				BattleGrid battleGrid = list2.get_Item(num3);
				if (battleGrid._0024fH(battleActorChar) && battleGrid._0024jH() == null)
				{
					_0024Zcb(_1, battleActorChar, battleGrid, false, false);
					break;
				}
			}
		}
	}

	public static void _0024zcb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1 = 0, int _1 = 0)
	{
		BattleGrid destGrid = null;
		GridUtility._0024Df(_1._0024gYC(), _1._0024pbC(), 1, (BattleGrid battleGrid) =>
		{
			if (_1._0024NI(battleGrid))
			{
				destGrid = battleGrid;
				return true;
			}
			return false;
		});
		_0024Zcb(_1, _1, destGrid, _1: true, _1: false, _1, _1);
	}

	public static void _0024Zcb(IBattleActorEnv _1, BattleActorChar _1, BattleGrid _1, bool _1, bool _1, int _1 = 0, int _1 = 0)
	{
		if (_1 == null)
		{
			DebugUtility._0024Pdb("BattlePassiveMoveHelper::ProcessTeleportToDestGrid fail destGrid is null");
		}
		else if (!_1._0024fH(_1))
		{
			DebugUtility._0024Pdb("BattlePassiveMoveHelper::ProcessTeleportToDestGrid fail destGrid actor cant stay");
		}
		else if (_1._0024KI())
		{
			_1._0024zZA(_1, _1._0024dH(), _1, _1, _1);
			if (_1)
			{
				_1._0024dZC(_1, _1._0024dH());
				_1._0024SYC()._0024PyA(_1);
			}
			else
			{
				ActorSkillBase currentContextSkill = _1._0024SYC().CurrentContextSkill;
				ActorBufBase currentContextBuf = _1._0024SYC().CurrentContextBuf;
				if (currentContextSkill != null)
				{
					_1._0024dZC(_1, _1._0024dH());
					currentContextSkill._0024KeA(_1);
				}
				else if (currentContextBuf != null && currentContextBuf._0024SgC())
				{
					_1._0024dZC(_1, _1._0024dH());
					_1._0024SYC()._0024PyA(_1);
				}
				else
				{
					_1._0024dZC(_1, _1._0024dH(), null, _1: true);
				}
			}
			_1._0024nDC(_1);
		}
		else
		{
			DebugUtility._0024pdb("ProcessTeleportToDestGrid srcActorChar:{0} IsCanBeTeleport=false", _1._0024EbC());
		}
	}

	public static void _0024aCb(IBattleActorEnv _1, BattleActorChar _1, IEnumerable<BattleActorChar> _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, int? _1)
	{
		foreach (BattleActorChar item in _1)
		{
			if (item._0024PeC() && !item._0024QbC())
			{
				Grid2D? grid2D = _0024cCb(_1, _1, item, PassiveMoveType.PassiveMoveType_AttractNearby, 0, out var _2, out var _3);
				if (grid2D.HasValue)
				{
					_1._0024zZA(item, grid2D.Value, _1: false, 0, 0);
					_1._0024nDC(item);
				}
				if (_1.HasValue & _2)
				{
					item._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, _1, _1, _1, _1);
				}
				if (_1.HasValue & _3)
				{
					item._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, _1, _1, _1, _1);
				}
			}
		}
	}

	public static void _0024ACb(IBattleActorEnv _1, BattleActorChar _1, List<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1)
	{
		foreach (BattleActorChar item in _1)
		{
			if (!item._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && !item._0024FcC(FightLogicFlag.FightLogicFlag_RepulseAndAttractDirectionShiftImmune) && (BattleTeamTypeRelationship._0024FyA(_1, item) || !item._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)) && item._0024PeC() && !item._0024QbC())
			{
				Grid2D? grid2D = _1?._0024PeA();
				Grid2D? grid2D2 = _0024cCb(_1, _1, item, _1, _1, out var _, out var _, grid2D);
				if (grid2D2.HasValue)
				{
					_1._0024zZA(item, grid2D2.Value, _1: false, 0, 0);
					_1._0024nDC(item);
				}
			}
		}
	}

	public static void _0024bCb(IBattleActorEnv _1, BattleActorChar _1, IEnumerable<BattleActorChar> _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, int _1, int? _1)
	{
		if (_1.Count() == 0)
		{
			return;
		}
		if (_1.Count() == 1)
		{
			BattleActorChar battleActorChar = _1.FirstOrDefault();
			_0024BCb(_1, _1, battleActorChar, _1, _1, _1, _1, _1, _1);
			return;
		}
		List<BattleActorChar> list = _1.ToList();
		_0024NCb(list, _1._0024pbC());
		foreach (BattleActorChar item in list)
		{
			_0024BCb(_1, _1, item, _1, _1, _1, _1, _1, _1);
		}
	}

	public static void _0024BCb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, int _1, int? _1)
	{
		if (_1 != null && _1._0024PeC() && !_1._0024QbC())
		{
			Grid2D? grid2D = _0024cCb(_1, _1, _1, PassiveMoveType.PassiveMoveType_PushByGuardAttack, _1, out var _2, out var _3, _1._0024xi());
			if (grid2D.HasValue)
			{
				_1._0024wZA(_1, grid2D.Value, _1: false, 0, 0);
				_1._0024nDC(_1);
			}
			if (_1.HasValue & _2)
			{
				_1._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, _1, _1, _1, _1);
			}
			if (_1.HasValue & _3)
			{
				_1._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, _1, _1, _1, _1);
			}
		}
	}

	public static Grid2D? _0024cCb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, PassiveMoveType _1, int _1, out bool _1, out bool _1, Grid2D? _1 = null, bool _1 = true)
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
		case PassiveMoveType.PassiveMoveType_PushByRemainedDistance:
		{
			int num = _0024CCb(_1._0024pbC(), grid2D2, _1);
			if (num <= 0)
			{
				return null;
			}
			grid2D = _0024FCb(_1, _1, _1, num, out _1, out _1, _1);
			break;
		}
		case PassiveMoveType.PassiveMoveType_Push:
			grid2D = _0024FCb(_1, _1, _1, _1, out _1, out _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_Draw:
			grid2D = _0024ICb(_1, _1, _1, _1, out _1, out _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
			grid2D = _0024LCb(_1, _1, _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_PushByGuardAttack:
		case PassiveMoveType.PassiveMoveType_PushBySkillDirection:
			grid2D = _0024hCb(_1, _1, _1, _1, out _1, out _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_DrawBySkillDirection:
			if (_1.HasValue)
			{
				Grid2D value = _1.Value;
				Grid2D value2 = new Grid2D(-value.m_x, -value.m_y);
				grid2D = _0024hCb(_1, value2, _1, _1, out _1, out _1, _1);
			}
			break;
		case PassiveMoveType.PassiveMoveType_PushBothSidesX:
			grid2D = _0024HCb(_1, _1, _1, _1, out _1, out _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_PushBothSidesY:
			grid2D = _0024iCb(_1, _1, _1, _1, out _1, out _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_RepulseDirectionShift:
			grid2D = _0024JCb(_1, _1, _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_AttractDirectionShift:
			grid2D = _0024kCb(_1, _1, _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_PushByVerticalDirection:
			grid2D = _0024MCb(_1, _1, _1, _1, _1, out _1, out _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_DrawByVerticalDirection:
			grid2D = _0024nCb(_1, _1, _1, _1, _1, out _1, out _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_ReverseDirectionRepulseShift:
			grid2D = _0024KCb(_1, _1, _1, _1);
			break;
		case PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2:
			grid2D = _0024lCb(_1, _1, _1, _1, _1, out _1, out _1, _1);
			break;
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D grid2D4 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024afb(grid2D3.GetValueOrDefault(), grid2D4)))
			{
				_0024dCb(_1, _1, grid2D.Value, true, true);
			}
		}
		return grid2D;
	}

	public static int _0024CCb(Grid2D _1, Grid2D _1, int _1)
	{
		if (_1 <= 0 || Grid2D._0024ZEb(_1, _1) || (_1.m_x != _1.m_x && _1.m_y != _1.m_y))
		{
			return 0;
		}
		return Math.Max(0, _1 - Grid2D._0024YEb(_1, _1));
	}

	public static void _0024dCb(IBattleActorEnv _1, BattleActorChar _1, Grid2D _1, bool _1 = false, bool _1 = false, List<BattleActorChar> _1 = null)
	{
		FightCtx fightCtx = _1._0024SYC();
		ActorSkillBase currentContextSkill = fightCtx.CurrentContextSkill;
		ActorBufBase currentContextBuf = fightCtx.CurrentContextBuf;
		bool flag = false;
		if (currentContextBuf != null && currentContextBuf is IActorBufDirectPosChangeHandler actorBufDirectPosChangeHandler)
		{
			flag = actorBufDirectPosChangeHandler._0024MHC();
		}
		if (flag)
		{
			_1._0024rad(_1)._0024iH(_1, _1: false);
			return;
		}
		ActorBufCanGuardAttack actorBufCanGuardAttack = null;
		if (_1 && currentContextBuf != null && currentContextBuf._0024Ul(FightLogicFlag.FightLogicFlag_IsGuardAttack))
		{
			actorBufCanGuardAttack = currentContextBuf._0024Cl() as ActorBufCanGuardAttack;
		}
		if (currentContextSkill != null && currentContextSkill._0024FDA())
		{
			currentContextSkill._0024KeA(_1);
		}
		else if (_1 && currentContextBuf != null && currentContextBuf._0024SgC() && fightCtx.CanHandlePosChange)
		{
			fightCtx._0024PyA(_1);
		}
		else if (actorBufCanGuardAttack != null)
		{
			actorBufCanGuardAttack._0024RL(_1);
		}
		else if (_1 != null)
		{
			_0024DCb(_1, _1);
		}
		else
		{
			_1._0024rad(_1)._0024iH(_1, _1: false);
		}
	}

	private static void _0024DCb(List<BattleActorChar> _1, BattleActorChar _1)
	{
		if (!_1.Contains(_1))
		{
			_1.Add(_1);
		}
	}

	private static void _0024eCb(IBattleActorEnv _1, List<BattleActorChar> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			BattleActorChar battleActorChar = _1.get_Item(i);
			if (battleActorChar != null)
			{
				_1._0024rad(battleActorChar._0024pbC())?._0024iH(battleActorChar, _1: false);
			}
		}
		_1.Clear();
	}

	public static Grid2D? _0024ECb(IBattleActorEnv _1, Grid2D _1, BattleActorChar _1, PassiveMoveType _1, int _1, out bool _1, out bool _1)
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
			grid2D = _0024GCb(_1, _1, _1, _1, out _1, out _1);
			break;
		case PassiveMoveType.PassiveMoveType_Draw:
			grid2D = _0024jCb(_1, _1, _1, _1, out _1, out _1);
			break;
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D grid2D4 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024afb(grid2D3.GetValueOrDefault(), grid2D4)))
			{
				_0024dCb(_1, _1, grid2D.Value, true);
			}
		}
		return grid2D;
	}

	public static Grid2D? _0024fCb(IBattleActorEnv _1, BattleDir _1, BattleActorChar _1, PassiveMoveType _1, int _1, out bool _1, out bool _1, List<BattleActorChar> _1 = null)
	{
		_1 = false;
		_1 = false;
		Grid2D? grid2D = null;
		if (_1 == _1._0024HAd())
		{
			return null;
		}
		Grid2D grid2D2 = _1._0024pbC();
		if ((uint)(_1 - 1) <= 1u || (uint)(_1 - 14) <= 3u || _1 == PassiveMoveType.PassiveMoveType_PushByStoredDir)
		{
			grid2D = _0024hCb(_1, _1._0024Ff(), _1, _1, out _1, out _1);
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D grid2D4 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024afb(grid2D3.GetValueOrDefault(), grid2D4)))
			{
				_0024dCb(_1, _1, grid2D.Value, _1: true, _1: false, _1);
			}
		}
		return grid2D;
	}

	public static Grid2D? _0024FCb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1, bool _1)
	{
		_1 = false;
		_1 = false;
		if (_1 && _1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return null;
		}
		Grid2D grid2D;
		if (_1._0024LI())
		{
			if (Math.Abs(_1._0024pbC().m_x - _1._0024pbC().m_x) <= 1)
			{
				grid2D = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y);
			}
			else
			{
				if (Math.Abs(_1._0024pbC().m_y - _1._0024pbC().m_y) > 1)
				{
					return null;
				}
				grid2D = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y);
			}
		}
		else
		{
			grid2D = _1._0024pbC();
			if (grid2D.m_x != _1._0024pbC().m_x && grid2D.m_y != _1._0024pbC().m_y)
			{
				return null;
			}
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (grid2D.m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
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
			BattleDir battleDir = ((grid2D.m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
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
			if (battleActorChar != null && !_0024gCb(battleActorChar) && !battleActorChar._0024sEC())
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

	public static bool _0024gCb(BattleActorChar _1)
	{
		if (!_1._0024QbC())
		{
			return false;
		}
		if (_1._0024Ki())
		{
			return false;
		}
		if (_1._0024wBC(BufFuncType.BufFuncType_ReplaceOnDeath).Count != 0)
		{
			return false;
		}
		if (_1._0024wBC(BufFuncType.BufFuncType_ReplaceOnDeathWithBuf).Count != 0)
		{
			return false;
		}
		return true;
	}

	public static Grid2D? _0024GCb(IBattleActorEnv _1, Grid2D _1, BattleActorChar _1, int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return null;
		}
		if (_1.m_x != _1._0024pbC().m_x && _1.m_y != _1._0024pbC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1.m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((_1.m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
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
			BattleDir battleDir = ((_1.m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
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
			if (battleActorChar != null && !_0024gCb(battleActorChar) && !battleActorChar._0024sEC())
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

	public static Grid2D? _0024hCb(IBattleActorEnv _1, Grid2D? _1, BattleActorChar _1, int _1, out bool _1, out bool _1, bool _1 = true)
	{
		_1 = false;
		_1 = false;
		if (!_1.HasValue)
		{
			return null;
		}
		Grid2D value = _1.Value;
		if (value.m_x == 0 && value.m_y == 0)
		{
			return null;
		}
		if (value.m_x > 1 || value.m_y > 1 || value.m_x < -1 || value.m_y < -1)
		{
			return null;
		}
		if (_1 && _1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		for (int i = 1; i <= _1; i++)
		{
			Grid2D item = new Grid2D(_1._0024pbC().m_x + value.m_x * i, _1._0024pbC().m_y + value.m_y * i);
			list.Add(item);
		}
		BattleGrid item2 = _1._0024WbC();
		list2.Add(item2);
		foreach (Grid2D item3 in list)
		{
			BattleGrid battleGrid = _1._0024rad(item3);
			if (battleGrid == null)
			{
				_1 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if (battleActorChar != null && !_0024gCb(battleActorChar) && !battleActorChar._0024sEC())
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

	public static Grid2D? _0024HCb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1, bool _1)
	{
		Grid2D value = default;
		if (_1._0024pbC().m_x - _1._0024pbC().m_x > 0)
		{
			value = new Grid2D(1, 0);
		}
		else if (_1._0024pbC().m_x - _1._0024pbC().m_x < 0)
		{
			value = new Grid2D(-1, 0);
		}
		return _0024hCb(_1, value, _1, _1, out _1, out _1, _1);
	}

	public static Grid2D? _0024iCb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1, bool _1)
	{
		Grid2D value = default;
		if (_1._0024pbC().m_y - _1._0024pbC().m_y > 0)
		{
			value = new Grid2D(0, 1);
		}
		else if (_1._0024pbC().m_y - _1._0024pbC().m_y < 0)
		{
			value = new Grid2D(0, -1);
		}
		return _0024hCb(_1, value, _1, _1, out _1, out _1, _1);
	}

	public static Grid2D? _0024ICb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1, bool _1)
	{
		_1 = false;
		_1 = false;
		if (_1 && _1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return null;
		}
		Grid2D grid2D;
		if (_1._0024LI())
		{
			if (Math.Abs(_1._0024pbC().m_x - _1._0024pbC().m_x) <= 1)
			{
				grid2D = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y);
			}
			else
			{
				if (Math.Abs(_1._0024pbC().m_y - _1._0024pbC().m_y) > 1)
				{
					return null;
				}
				grid2D = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y);
			}
		}
		else
		{
			grid2D = _1._0024pbC();
			if (grid2D.m_x != _1._0024pbC().m_x && grid2D.m_y != _1._0024pbC().m_y)
			{
				return null;
			}
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (grid2D.m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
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
			BattleDir battleDir = ((grid2D.m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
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
			if (battleActorChar != null && !_0024gCb(battleActorChar) && !battleActorChar._0024sEC())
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

	public static Grid2D? _0024jCb(IBattleActorEnv _1, Grid2D _1, BattleActorChar _1, int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		if (_1._0024FcC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			_1 = true;
			return null;
		}
		if (_1.m_x != _1._0024pbC().m_x && _1.m_y != _1._0024pbC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (_1.m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((_1.m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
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
			BattleDir battleDir = ((_1.m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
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
			if (battleActorChar != null && !_0024gCb(battleActorChar) && !battleActorChar._0024sEC())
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

	public static Grid2D? _0024JCb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1)
	{
		Grid2D grid2D = _1._0024pbC();
		if (grid2D.m_x != _1._0024pbC().m_x && grid2D.m_y != _1._0024pbC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		new List<BattleGrid>();
		if (grid2D.m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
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
			BattleDir battleDir = ((grid2D.m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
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
		foreach (Grid2D item5 in list)
		{
			BattleGrid battleGrid = _1._0024rad(item5);
			if (battleGrid == null)
			{
				break;
			}
			result = battleGrid._0024dH();
		}
		if (result.HasValue)
		{
			result = _0024mCb(_1, _1, result.Value);
		}
		return result;
	}

	public static Grid2D? _0024kCb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1)
	{
		Grid2D grid2D = _1._0024pbC();
		if (grid2D.m_x != _1._0024pbC().m_x && grid2D.m_y != _1._0024pbC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		new List<BattleGrid>();
		if (grid2D.m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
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
			BattleDir battleDir = ((grid2D.m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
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
		_1._0024WbC();
		foreach (Grid2D item5 in list)
		{
			BattleGrid battleGrid = _1._0024rad(item5);
			if (battleGrid == null)
			{
				break;
			}
			result = battleGrid._0024dH();
		}
		if (result.HasValue)
		{
			result = _0024mCb(_1, _1, result.Value);
		}
		return result;
	}

	public static Grid2D? _0024KCb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, int _1)
	{
		Grid2D grid2D = _1._0024pbC();
		if (grid2D.m_x != _1._0024pbC().m_x && grid2D.m_y != _1._0024pbC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		if (grid2D.m_x == _1._0024pbC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= _1._0024pbC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= _1; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y - i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(_1._0024pbC().m_x, _1._0024pbC().m_y + i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((grid2D.m_x > _1._0024pbC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= _1; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(_1._0024pbC().m_x - j, _1._0024pbC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(_1._0024pbC().m_x + j, _1._0024pbC().m_y);
					list.Add(item4);
				}
			}
		}
		foreach (Grid2D item5 in list)
		{
			BattleGrid battleGrid = _1._0024rad(item5);
			if (battleGrid == null)
			{
				break;
			}
			result = battleGrid._0024dH();
		}
		if (result.HasValue)
		{
			result = _0024mCb(_1, _1, result.Value);
		}
		return result;
	}

	public static Grid2D? _0024lCb(IBattleActorEnv _1, Grid2D? _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1, bool _1)
	{
		_1 = false;
		_1 = false;
		Grid2D grid2D = _1._0024pbC();
		Grid2D grid2D2 = _1._0024pbC();
		if (grid2D.X != grid2D2.X && grid2D.Y != grid2D2.Y)
		{
			return null;
		}
		if (_1.HasValue)
		{
			Grid2D? grid2D3 = null;
			if (_1.Value.Y == 0)
			{
				int num = grid2D2.X - grid2D.X;
				int num2 = ((num <= 0) ? ((num % 2 != 0) ? 1 : (-1)) : ((num % 2 == 0) ? 1 : (-1)));
				grid2D3 = new Grid2D(0, num2);
			}
			else if (_1.Value.X == 0)
			{
				int num3 = grid2D2.Y - grid2D.Y;
				int num4 = ((num3 <= 0) ? ((num3 % 2 == 0) ? 1 : (-1)) : ((num3 % 2 != 0) ? 1 : (-1)));
				grid2D3 = new Grid2D(num4, 0);
			}
			if (!grid2D3.HasValue)
			{
				return null;
			}
			return _0024hCb(_1, grid2D3, _1, _1, out _1, out _1, _1);
		}
		return null;
	}

	public static Grid2D? _0024LCb(IBattleActorEnv _1, BattleActorChar _1, BattleActorChar _1, bool _1)
	{
		if (_1 && _1._0024FcC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return null;
		}
		if (!BattleTeamTypeRelationship._0024FyA(_1, _1) && _1._0024FcC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return null;
		}
		return _0024mCb(_1, _1, _1._0024pbC());
	}

	public static Grid2D? _0024mCb(IBattleActorEnv _1, BattleActorChar _1, Grid2D _1)
	{
		Grid2D? result = _1;
		if (!_1._0024rad(_1)._0024fH(_1))
		{
			result = GridUtility._0024ef(_1._0024gYC(), _1, (BattleGrid battleGrid) => _1._0024NI(battleGrid), _1);
		}
		if (result.HasValue)
		{
			_1._0024dZC(_1, result.Value);
		}
		return result;
	}

	public static Grid2D? _0024MCb(IBattleActorEnv _1, Grid2D? _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1, bool _1)
	{
		_1 = false;
		_1 = false;
		Grid2D grid2D = _1._0024pbC();
		Grid2D grid2D2 = _1._0024pbC();
		if (grid2D.X == grid2D2.X || grid2D.Y == grid2D2.Y)
		{
			return null;
		}
		if (_1.HasValue)
		{
			Grid2D? grid2D3 = null;
			if (_1.Value.Y == 0)
			{
				int num = grid2D2.Y - grid2D.Y;
				if (num > 0)
				{
					grid2D3 = new Grid2D(0, 1);
				}
				else if (num < 0)
				{
					grid2D3 = new Grid2D(0, -1);
				}
			}
			else if (_1.Value.X == 0)
			{
				int num2 = grid2D2.X - grid2D.X;
				if (num2 > 0)
				{
					grid2D3 = new Grid2D(1, 0);
				}
				else if (num2 < 0)
				{
					grid2D3 = new Grid2D(-1, 0);
				}
			}
			if (!grid2D3.HasValue)
			{
				return null;
			}
			return _0024hCb(_1, grid2D3, _1, _1, out _1, out _1, _1);
		}
		return null;
	}

	public static Grid2D? _0024nCb(IBattleActorEnv _1, Grid2D? _1, BattleActorChar _1, BattleActorChar _1, int _1, out bool _1, out bool _1, bool _1 = true)
	{
		_1 = false;
		_1 = false;
		Grid2D grid2D = _1._0024pbC();
		Grid2D grid2D2 = _1._0024pbC();
		if (grid2D.X == grid2D2.X || grid2D.Y == grid2D2.Y)
		{
			return null;
		}
		if (!_1.HasValue)
		{
			return null;
		}
		Grid2D? grid2D3 = null;
		if (_1.Value.Y == 0)
		{
			int num = grid2D2.Y - grid2D.Y;
			if (num > 0)
			{
				grid2D3 = new Grid2D(0, -1);
			}
			else if (num < 0)
			{
				grid2D3 = new Grid2D(0, 1);
			}
		}
		else if (_1.Value.X == 0)
		{
			int num2 = grid2D2.X - grid2D.X;
			if (num2 > 0)
			{
				grid2D3 = new Grid2D(-1, 0);
			}
			else if (num2 < 0)
			{
				grid2D3 = new Grid2D(1, 0);
			}
		}
		if (!grid2D3.HasValue)
		{
			return null;
		}
		return _0024hCb(_1, grid2D3, _1, _1, out _1, out _1, _1);
	}

	public static void _0024NCb(List<BattleActorChar> _1, Grid2D _1)
	{
		_1.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			int num = Grid2D._0024YEb(battleActorChar._0024pbC(), _1);
			int num2 = Grid2D._0024YEb(battleActorChar2._0024pbC(), _1);
			if (num > num2)
			{
				return -1;
			}
			if (num < num2)
			{
				return 1;
			}
			return (battleActorChar._0024EbC() <= battleActorChar2._0024EbC()) ? 1 : (-1);
		});
	}

	public static void _0024oCb(List<BattleActorChar> _1, Grid2D _1)
	{
		_1.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			if (_1.X == 0)
			{
				if (_1.Y > 0)
				{
					if (battleActorChar._0024pbC().Y > battleActorChar2._0024pbC().Y)
					{
						return -1;
					}
					if (battleActorChar._0024pbC().Y < battleActorChar2._0024pbC().Y)
					{
						return 1;
					}
				}
				else
				{
					if (battleActorChar._0024pbC().Y < battleActorChar2._0024pbC().Y)
					{
						return -1;
					}
					if (battleActorChar._0024pbC().Y > battleActorChar2._0024pbC().Y)
					{
						return 1;
					}
				}
			}
			else if (_1.X > 0)
			{
				if (battleActorChar._0024pbC().X > battleActorChar2._0024pbC().X)
				{
					return -1;
				}
				if (battleActorChar._0024pbC().X < battleActorChar2._0024pbC().X)
				{
					return 1;
				}
			}
			else if (_1.X < 0)
			{
				if (battleActorChar._0024pbC().X < battleActorChar2._0024pbC().X)
				{
					return -1;
				}
				if (battleActorChar._0024pbC().X > battleActorChar2._0024pbC().X)
				{
					return 1;
				}
			}
			return (battleActorChar._0024EbC() <= battleActorChar2._0024EbC()) ? 1 : (-1);
		});
	}

	public static void _0024OCb(List<BattleActorChar> _1, Grid2D _1)
	{
		_1.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			int num = Grid2D._0024YEb(battleActorChar._0024pbC(), _1);
			int num2 = Grid2D._0024YEb(battleActorChar2._0024pbC(), _1);
			if (num > num2)
			{
				return 1;
			}
			if (num < num2)
			{
				return -1;
			}
			return (battleActorChar._0024EbC() <= battleActorChar2._0024EbC()) ? 1 : (-1);
		});
	}

	public static void _0024pCb(IBattleActorEnv _1, BattleActorChar _1, IEnumerable<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = true, int? _1 = 0, bool _1 = false)
	{
		if (_1.Count() == 0 || (_1 == null && _1 != null && _1.Count() == 1 && _1.First()._0024QbC()))
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>(_1.Count());
		list.AddRange(_1);
		if (_1 == PassiveMoveType.PassiveMoveType_Draw)
		{
			_0024OCb(list, _1._0024pbC());
		}
		else
		{
			_0024NCb(list, _1._0024pbC());
		}
		if (!_1._0024LI())
		{
			_0024SCb(_1, _1, list, _1, _1, _1, _1, _1, _1, _1, _1, _1);
			return;
		}
		Grid2D grid2D = _1._0024pbC();
		if (_1 == PassiveMoveType.PassiveMoveType_Push || _1 == PassiveMoveType.PassiveMoveType_Draw)
		{
			List<BattleActorChar>[] array = new List<BattleActorChar>[3];
			for (int i = 0; i < 3; i++)
			{
				array[i] = new List<BattleActorChar>();
			}
			foreach (BattleActorChar item in list)
			{
				int x = item._0024pbC().m_x;
				int y = item._0024pbC().m_y;
				if (x >= grid2D.m_x - 1 && x <= grid2D.m_x + 1)
				{
					array[x - grid2D.m_x + 1].Add(item);
				}
				else if (y >= grid2D.m_y - 1 && y <= grid2D.m_y + 1)
				{
					array[y - grid2D.m_y + 1].Add(item);
				}
			}
			for (int j = 0; j < 3; j++)
			{
				List<BattleActorChar> list2 = array[j];
				if (list2.Count != 0)
				{
					_0024SCb(_1, _1, list2, _1, _1, _1, _1, _1, _1, _1, _1, _1);
				}
			}
		}
		else
		{
			_0024SCb(_1, _1, list, _1, _1, _1, _1, _1, _1, _1, _1, _1);
		}
	}

	public static void _0024PCb(IBattleActorEnv _1, BattleActorChar _1, IEnumerable<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, int? _1 = 0)
	{
		if (_1.Count() == 0 || _1 == null || (_1 != null && _1.Count() == 1 && _1.First()._0024QbC()))
		{
			return;
		}
		Grid2D? grid2D = _1._0024PeA();
		Grid2D grid2D2 = ((!grid2D.HasValue) ? _1._0024pbC() : _1._0024aEA()._0024dH());
		List<BattleActorChar> list = new List<BattleActorChar>(_1.Count());
		list.AddRange(_1);
		switch (_1)
		{
		case PassiveMoveType.PassiveMoveType_PushBySkillDirection:
			if (grid2D.HasValue)
			{
				_0024oCb(list, grid2D.Value);
			}
			else
			{
				_0024NCb(list, grid2D2);
			}
			break;
		case PassiveMoveType.PassiveMoveType_DrawBySkillDirection:
			_0024OCb(list, grid2D2);
			break;
		}
		_0024SCb(_1, _1, list, _1, _1, _1, _1, _1, _1, _1: true, _1);
	}

	public static void _0024qCb(IBattleActorEnv _1, BattleActorChar _1, IEnumerable<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, Grid2D _1, int? _1)
	{
		if (_1.Count() != 0 && (_1 != null || _1 == null || _1.Count() != 1 || !_1.First()._0024QbC()))
		{
			List<BattleActorChar> list = new List<BattleActorChar>(_1.Count());
			list.AddRange(_1);
			_0024NCb(list, _1);
			_0024tCb(_1, _1, list, _1, _1, _1, _1, _1, _1, _1, _1);
		}
	}

	public static void _0024QCb(IBattleActorEnv _1, BattleDir _1, IEnumerable<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, int? _1 = 0, bool _1 = false)
	{
		if (_1.Count() == 0 || (_1 == null && _1 != null && _1.Count() == 1 && _1.First()._0024QbC()))
		{
			return;
		}
		Grid2D? grid2D = _1._0024Ff();
		if (!grid2D.HasValue)
		{
			return;
		}
		Grid2D dir = grid2D.Value;
		List<BattleActorChar> list = new List<BattleActorChar>(_1.Count());
		list.AddRange(_1);
		list.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			Grid2D grid2D2 = battleActorChar._0024pbC();
			Grid2D grid2D3 = battleActorChar2._0024pbC();
			int num = grid2D2.m_x * dir.m_x + grid2D2.m_y * dir.m_y;
			int num2 = grid2D3.m_x * dir.m_x + grid2D3.m_y * dir.m_y;
			if (num > num2)
			{
				return -1;
			}
			return (num < num2) ? 1 : (grid2D2._0024WEb() - grid2D3._0024WEb());
		});
		_0024TCb(_1, _1, list, _1, _1, _1, _1, _1, _1, _1, _1);
	}

	public static void _0024rCb(List<BattleActorChar> _1, Grid2D _1, Grid2D? _1)
	{
		if (!_1.HasValue)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		if (_1.Value.X > 0)
		{
			foreach (BattleActorChar item in _1)
			{
				Grid2D grid2D = Grid2D._0024dfb(item._0024pbC(), _1);
				if ((grid2D.X % 2 != 0 && grid2D.Y > 0) || (grid2D.X % 2 == 0 && grid2D.Y < 0))
				{
					list.Add(item);
				}
			}
		}
		else if (_1.Value.X < 0)
		{
			foreach (BattleActorChar item2 in _1)
			{
				Grid2D grid2D2 = Grid2D._0024dfb(item2._0024pbC(), _1);
				if ((grid2D2.X % 2 != 0 && grid2D2.Y < 0) || (grid2D2.X % 2 == 0 && grid2D2.Y > 0))
				{
					list.Add(item2);
				}
			}
		}
		else if (_1.Value.Y > 0)
		{
			foreach (BattleActorChar item3 in _1)
			{
				Grid2D grid2D3 = Grid2D._0024dfb(item3._0024pbC(), _1);
				if ((grid2D3.Y % 2 != 0 && grid2D3.X < 0) || (grid2D3.Y % 2 == 0 && grid2D3.X > 0))
				{
					list.Add(item3);
				}
			}
		}
		else if (_1.Value.Y < 0)
		{
			foreach (BattleActorChar item4 in _1)
			{
				Grid2D grid2D4 = Grid2D._0024dfb(item4._0024pbC(), _1);
				if ((grid2D4.Y % 2 != 0 && grid2D4.X > 0) || (grid2D4.Y % 2 == 0 && grid2D4.X < 0))
				{
					list.Add(item4);
				}
			}
		}
		_1.Clear();
		_1.AddRange(list);
	}

	private static void _0024RCb(List<BattleActorChar> _1, Grid2D _1, Grid2D? _1)
	{
		if (!_1.HasValue)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in _1)
		{
			if (Grid2D._0024cfb(_1, item._0024pbC(), _1.Value))
			{
				list.Add(item);
			}
		}
		_1.Clear();
		_1.AddRange(list);
	}

	public static void _0024sCb(IBattleActorEnv _1, BattleActorChar _1, IEnumerable<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, int? _1 = 0)
	{
		if (_1.Count() != 0 && _1 != null && (_1 == null || _1.Count() != 1 || !_1.First()._0024QbC()))
		{
			List<BattleActorChar> list = new List<BattleActorChar>(_1.Count());
			list.AddRange(_1);
			Grid2D grid2D = _1._0024pbC();
			switch (_1)
			{
			case PassiveMoveType.PassiveMoveType_PushByVerticalDirection:
				_0024NCb(list, grid2D);
				break;
			case PassiveMoveType.PassiveMoveType_DrawByVerticalDirection:
			{
				_0024OCb(list, grid2D);
				Grid2D? grid2D3 = _1._0024PeA();
				_0024rCb(list, grid2D, grid2D3);
				break;
			}
			case PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2:
			{
				Grid2D? grid2D2 = _1._0024PeA();
				_0024RCb(list, grid2D, grid2D2);
				break;
			}
			}
			_0024SCb(_1, _1, list, _1, _1, _1, _1, _1, _1, _1: true, _1);
		}
	}

	private static void _0024SCb(IBattleActorEnv _1, BattleActorChar _1, List<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, bool _1 = true, int? _1 = 0, bool _1 = false)
	{
		foreach (BattleActorChar item in _1)
		{
			BattleActorChar battleActorChar = item;
			if (battleActorChar == null)
			{
				continue;
			}
			Grid2D? grid2D = _1?._0024PeA();
			int num = _1;
			if (_1)
			{
				int num2 = Grid2D._0024YEb(_1._0024pbC(), item._0024pbC());
				num = _1 - num2;
			}
			Grid2D? grid2D2 = _0024cCb(_1, _1, battleActorChar, _1, num, out var _2, out var _3, grid2D, _1);
			if (grid2D2.HasValue)
			{
				int num3 = 0;
				if (_1 != null && _1 is IActorBufPassiveMoveActionProcess actorBufPassiveMoveActionProcess)
				{
					num3 = actorBufPassiveMoveActionProcess._0024GHC();
				}
				_1._0024wZA(battleActorChar, grid2D2.Value, _1 == PassiveMoveType.PassiveMoveType_Draw, num3, 0);
				_1._0024nDC(battleActorChar);
			}
			if ((_1.HasValue && _1 != 0 && _1 != -1) & _2)
			{
				battleActorChar._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, _1, _1, _1, _1);
			}
			if ((_1.HasValue && _1 != 0 && _1 != -1) & _3)
			{
				battleActorChar._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, _1, _1, _1, _1);
			}
		}
	}

	private static void _0024tCb(IBattleActorEnv _1, BattleActorChar _1, List<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, Grid2D _1, int? _1)
	{
		foreach (BattleActorChar item in _1)
		{
			if (item == null)
			{
				continue;
			}
			Grid2D? grid2D = _0024ECb(_1, _1, item, _1, _1, out var _2, out var _3);
			if (grid2D.HasValue)
			{
				int num = 0;
				if (_1 != null && _1 is IActorBufPassiveMoveActionProcess actorBufPassiveMoveActionProcess)
				{
					num = actorBufPassiveMoveActionProcess._0024GHC();
				}
				_1._0024wZA(item, grid2D.Value, _1 == PassiveMoveType.PassiveMoveType_Draw, num, 0);
				_1._0024nDC(item);
			}
			if ((_1.HasValue && _1 != 0 && _1 != -1) & _2)
			{
				item._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, _1, _1, _1, _1);
			}
			if ((_1.HasValue && _1 != 0 && _1 != -1) & _3)
			{
				item._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, _1, _1, _1, _1);
			}
		}
	}

	private static void _0024TCb(IBattleActorEnv _1, BattleDir _1, List<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1, int? _1, bool _1)
	{
		List<BattleActorChar> list = (_1 ? new List<BattleActorChar>() : null);
		foreach (BattleActorChar item in _1)
		{
			if (item == null)
			{
				continue;
			}
			Grid2D? grid2D = _0024fCb(_1, _1, item, _1, _1, out var _2, out var _3, list);
			if (grid2D.HasValue)
			{
				bool flag = _1 == PassiveMoveType.PassiveMoveType_Draw;
				int num = 0;
				if (_1 != null && _1 is IActorBufPassiveMoveActionProcess actorBufPassiveMoveActionProcess)
				{
					num = actorBufPassiveMoveActionProcess._0024GHC();
				}
				if (num == 0 && _1 != null)
				{
					BattleActorBase battleActorBase = _1._0024boC();
					if (battleActorBase != null && battleActorBase._0024paC())
					{
						num = _1._0024toC();
					}
				}
				item._0024wZA(item, grid2D.Value, flag, num, 0);
				item._0024nDC(item);
			}
			if ((_1.HasValue && _1 != 0 && _1 != -1) & _2)
			{
				item._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, null, _1, _1, _1);
			}
			if ((_1.HasValue && _1 != 0 && _1 != -1) & _3)
			{
				item._0024jcC(_1.Value, 1, -1, BufSrcType.BuffApply, null, _1, _1, _1);
			}
		}
		if (list != null)
		{
			_0024eCb(_1, list);
		}
	}

	public static void _0024uCb(Grid2D _1, List<BattleActorChar> _1, out List<BattleActorChar> _1, out List<BattleActorChar> _1, out List<BattleActorChar> _1, out List<BattleActorChar> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			_1 = new List<BattleActorChar>();
			_1 = new List<BattleActorChar>();
			_1 = new List<BattleActorChar>();
			_1 = new List<BattleActorChar>();
			return;
		}
		_1 = _1.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024pbC().m_y > _1.m_y && battleActorChar._0024pbC().m_x == _1.m_x);
		_1 = _1.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024pbC().m_y < _1.m_y && battleActorChar._0024pbC().m_x == _1.m_x);
		_1 = _1.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024pbC().m_x < _1.m_x && battleActorChar._0024pbC().m_y == _1.m_y);
		_1 = _1.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024pbC().m_x > _1.m_x && battleActorChar._0024pbC().m_y == _1.m_y);
	}

	public static void _0024UCb(IBattleActorEnv _1, BattleActorChar _1, IEnumerable<BattleActorChar> _1, PassiveMoveType _1, int _1, int? _1, ActorSkillBase _1, ActorPassiveSkill _1, ActorBufBase _1)
	{
		if (_1.Count() != 0 && (_1 != null || _1 == null || _1.Count() != 1 || !_1.First()._0024QbC()))
		{
			List<BattleActorChar> list = new List<BattleActorChar>(_1.Count());
			list.AddRange(_1);
			_0024NCb(list, _1._0024pbC());
			_0024ACb(_1, _1, list, _1, _1, _1, _1, _1, _1);
		}
	}

	public static void _0024vCb(IBattleActorEnv _1, BattleActorChar _1, ActorSkillBase _1, bool _1, bool _1, int _1 = -1)
	{
		if (_1)
		{
			BattleGrid battleGrid = _1._0024aEA();
			List<BattleGrid> list = _1._0024cEA();
			Grid2D grid2D = _1._0024pbC();
			Grid2D grid2D2 = battleGrid._0024dH();
			Grid2D grid2D3 = Grid2D._0024dfb(grid2D2, grid2D);
			BattleGrid battleGrid2 = _0024WCb(list, _1, _1, grid2D, grid2D2, grid2D3, _1, _1);
			if (battleGrid2 == null)
			{
				battleGrid2 = _0024xCb(_1, _1, _1, grid2D, grid2D2, grid2D3, _1, _1);
			}
			_0024wCb(_1, _1, _1, battleGrid2);
		}
	}

	public static BattleGrid _0024VCb(IBattleActorEnv _1, BattleActorChar _1, ActorSkillBase _1, Grid2D _1, Grid2D _1)
	{
		if (Grid2D._0024ZEb(_1, _1) || !Grid2D._0024Afb(_1, _1))
		{
			return null;
		}
		return _0024WCb(_0024yCb(_1, _1, _1), _1, _1, _1, _1, Grid2D._0024dfb(_1, _1), _1: false, Grid2D._0024YEb(_1, _1));
	}

	public static void _0024wCb(IBattleActorEnv _1, BattleActorChar _1, ActorSkillBase _1, BattleGrid _1)
	{
		if (_1 == null)
		{
			return;
		}
		List<BattleGrid> list = ((IBattleActorCompOwner)_1)._0024VNC()._0024kKC(_1._0024WbC(), _1, delegate
		{
			return 1;
		}, out var _);
		TeleportToFarPassThroughInfo teleportToFarPassThrough = _1._0024SYC().TeleportToFarPassThrough;
		foreach (BattleGrid item in list)
		{
			teleportToFarPassThrough._0024LyA(_1, item);
		}
		_1._0024RDC(_1);
		_1._0024FeA(Grid2D._0024YEb(_1._0024pbC(), _1._0024dH()));
		_1._0024dZC(_1, _1._0024dH());
		_1._0024wZA(_1, _1._0024dH(), _1: true, 0, 0);
		_1._0024nDC(_1);
	}

	private static BattleGrid _0024WCb(IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, Grid2D _1, Grid2D _1, Grid2D _1, bool _1, int _1)
	{
		int num = 0;
		BattleGrid result = null;
		foreach (BattleGrid item in _1)
		{
			if (item == null)
			{
				break;
			}
			Grid2D grid2D = item._0024dH();
			if (Grid2D._0024Bfb(_1, _1, _1, grid2D) && !item._0024wH(_1))
			{
				break;
			}
			Grid2D grid2D2 = Grid2D._0024dfb(grid2D, _1);
			if (_1.m_x == 0)
			{
				if (grid2D2.m_x != 0 || _1.m_y * grid2D2.m_y <= 0)
				{
					continue;
				}
			}
			else if (_1.m_y == 0 && (grid2D2.m_y != 0 || _1.m_x * grid2D2.m_x <= 0))
			{
				continue;
			}
			if ((!_1 || !_1._0024lDA(item)) && _1._0024NI(item))
			{
				int num2 = Math.Abs(grid2D2.m_y) + Math.Abs(grid2D2.m_x);
				if ((_1 <= 0 || num2 <= _1) && num2 > num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private static BattleGrid _0024xCb(IBattleActorEnv _1, BattleActorChar _1, ActorSkillBase _1, Grid2D _1, Grid2D _1, Grid2D _1, bool _1, int _1)
	{
		int num = _1._0024JCA();
		if (num <= 0)
		{
			return null;
		}
		int num2 = _0024XCb(_1._0024EEA());
		if (num2 > 0)
		{
			int num3 = _0024XCb(_1._0024HEA(_1._0024aEA()));
			if (num3 > 0)
			{
				num += num3 - num2;
				if (num <= 0)
				{
					return null;
				}
			}
		}
		int num4 = Math.Sign(_1.m_x);
		int num5 = Math.Sign(_1.m_y);
		if (num4 != 0 && num5 != 0)
		{
			return null;
		}
		int num6 = num;
		if (_1 > 0 && num6 > _1)
		{
			num6 = _1;
		}
		Grid2D grid2D = new Grid2D(_1.X + num4 * num6, _1.Y + num5 * num6);
		return _0024WCb(_0024yCb(_1, _1, grid2D), _1, _1, _1, _1, _1, _1, _1);
	}

	private static int _0024XCb(SkillFormType _1)
	{
		return _1 switch
		{
			SkillFormType.SkillFormType_Line4by3NoLine4by1 => 4, 
			SkillFormType.SkillFormType_Line5by3NoLine5by1 => 5, 
			SkillFormType.SkillFormType_Line6by3NoLine6by1 => 6, 
			SkillFormType.SkillFormType_Line7by3NoLine7by1 => 7, 
			_ => 0, 
		};
	}

	private static IEnumerable<BattleGrid> _0024yCb(IBattleActorEnv _1, Grid2D _1, Grid2D _1)
	{
		Grid2D grid2D = Grid2D._0024dfb(_1, _1);
		int num = Math.Sign(grid2D.m_x);
		int num2 = Math.Sign(grid2D.m_y);
		int num3 = Math.Abs(grid2D.m_x) + Math.Abs(grid2D.m_y);
		if (num == 0 || num2 == 0)
		{
			int num4 = 1;
			while (num4 <= num3)
			{
				Grid2D grid2D2 = new Grid2D(_1.X + num * num4, _1.Y + num2 * num4);
				yield return _1._0024rad(grid2D2);
				int num5 = num4 + 1;
				num4 = num5;
			}
		}
	}

	private static BattleGrid _0024YCb(List<BattleGrid> _1, Grid2D _1, Grid2D _1)
	{
		BattleGrid battleGrid = null;
		int num = int.MinValue;
		int num2 = int.MinValue;
		int num3 = int.MaxValue;
		foreach (BattleGrid item in _1)
		{
			if (item != null)
			{
				Grid2D grid2D = item._0024dH();
				int num4 = Grid2D._0024YEb(_1, grid2D);
				int num5 = _0024zCb(_1, grid2D, _1);
				int num6 = grid2D._0024WEb();
				if (battleGrid == null || num4 > num || (num4 == num && num5 > num2) || (num4 == num && num5 == num2 && num6 < num3))
				{
					battleGrid = item;
					num = num4;
					num2 = num5;
					num3 = num6;
				}
			}
		}
		return battleGrid;
	}

	private static int _0024zCb(Grid2D _1, Grid2D _1, Grid2D _1)
	{
		Grid2D grid2D = Grid2D._0024dfb(_1, _1);
		if (_1.m_x == 0)
		{
			return Math.Sign(_1.m_y) * grid2D.m_y;
		}
		if (_1.m_y == 0)
		{
			return Math.Sign(_1.m_x) * grid2D.m_x;
		}
		return 0;
	}

	private static bool _0024ZCb(Grid2D _1, Grid2D _1, out Grid2D _1)
	{
		_1 = Grid2D.Null;
		if (_1.X == _1.X)
		{
			int num = _1.Y + _1.Y;
			if (num % 2 != 0)
			{
				return false;
			}
			_1 = new Grid2D(_1.X, num / 2);
			return true;
		}
		if (_1.Y == _1.Y)
		{
			int num2 = _1.X + _1.X;
			if (num2 % 2 != 0)
			{
				return false;
			}
			_1 = new Grid2D(num2 / 2, _1.Y);
			return true;
		}
		return false;
	}

	private static bool _0024adb(Grid2D _1, Grid2D _1)
	{
		if (_1.m_x == 0)
		{
			if (_1.m_x == 0)
			{
				return _1.m_y * _1.m_y > 0;
			}
			return false;
		}
		if (_1.m_y == 0)
		{
			if (_1.m_y == 0)
			{
				return _1.m_x * _1.m_x > 0;
			}
			return false;
		}
		return false;
	}

	private static bool _0024Adb(IBattleActorEnv _1, BattleActorChar _1, Grid2D _1, Grid2D _1)
	{
		Grid2D grid2D = Grid2D._0024dfb(_1, _1);
		int num = Math.Sign(grid2D.m_x);
		int num2 = Math.Sign(grid2D.m_y);
		int num3 = Math.Abs(grid2D.m_x) + Math.Abs(grid2D.m_y);
		if (num != 0 && num2 != 0)
		{
			return false;
		}
		for (int i = 1; i <= num3; i++)
		{
			Grid2D grid2D2 = new Grid2D(_1.X + num * i, _1.Y + num2 * i);
			BattleGrid battleGrid = _1._0024rad(grid2D2);
			if (battleGrid == null || !battleGrid._0024wH(_1))
			{
				return false;
			}
		}
		return true;
	}

	public static void _0024bdb(IBattleActorEnv _1, BattleActorChar _1, ActorSkillBase _1)
	{
		Grid2D grid2D = _1._0024pbC();
		Grid2D grid2D2 = _1._0024aEA()._0024dH();
		int num = Grid2D._0024YEb(grid2D, grid2D2);
		_0024vCb(_1, _1, _1, _1: true, _1: false, num);
	}

	public static void _0024Bdb(IBattleActorEnv _1, BattleActorChar _1, int _1, ActorSkillBase _1)
	{
		Grid2D? grid2D = _1._0024PeA();
		if (!grid2D.HasValue)
		{
			return;
		}
		List<Grid2D> list = new List<Grid2D>();
		Grid2D grid2D2 = _1._0024pbC();
		if (grid2D.Value.X == 0)
		{
			for (int i = 1; i <= _1; i++)
			{
				if (grid2D.Value.Y > 0)
				{
					Grid2D item = new Grid2D(grid2D2.X, grid2D2.Y - i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(grid2D2.X, grid2D2.Y + i);
					list.Add(item2);
				}
			}
		}
		else if (grid2D.Value.Y == 0)
		{
			for (int j = 1; j <= _1; j++)
			{
				if (grid2D.Value.X > 0)
				{
					Grid2D item3 = new Grid2D(grid2D2.X - j, grid2D2.Y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(grid2D2.X + j, grid2D2.Y);
					list.Add(item4);
				}
			}
		}
		Grid2D? grid2D3 = null;
		BattleGrid item5 = _1._0024WbC();
		List<BattleGrid> list2 = new List<BattleGrid>();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = _1._0024rad(item6);
			if (battleGrid == null)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if ((battleActorChar != null && !_0024gCb(battleActorChar) && !battleActorChar._0024sEC()) || !battleGrid._0024fH(_1))
			{
				break;
			}
			list2.Add(battleGrid);
			grid2D3 = battleGrid._0024dH();
		}
		if (grid2D3.HasValue)
		{
			Grid2D? grid2D4 = grid2D3;
			Grid2D grid2D5 = grid2D2;
			if (!grid2D4.HasValue || (grid2D4.HasValue && Grid2D._0024afb(grid2D4.GetValueOrDefault(), grid2D5)))
			{
				_1._0024EAd(_1, list2);
				_1._0024ybC();
				_1._0024zbC();
				_1._0024YbC();
				_0024dCb(_1, _1, grid2D3.Value, true, true);
				_1._0024wZA(_1, grid2D3.Value, _1: false, 0, 0);
				_1._0024nDC(_1);
			}
		}
	}
}
