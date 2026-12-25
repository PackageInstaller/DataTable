using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.PathFinding;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public sealed class BattlePassiveMoveHelper
{
	public static void _0024fdb(IBattleActorEnv p1, BattleGrid p2, BattleDir? p3, List<BattleActorBase> p4, int p5, int p6 = 0, int p7 = 0, BattleActorBase p8 = null)
	{
		List<BattleActorBase> list = p4.ToList();
		List<BattleGrid> list2 = SkillFormHelper._0024Cy(p1, p2, p3, p5) as List<BattleGrid>;
		if (p6 != 0)
		{
			BattleActorCollector._0024zCb(null, p1, list, p6, p7);
		}
		int num = list.Count;
		if (num > p7 && p7 > 0)
		{
			num = p7;
		}
		for (int i = 0; i < num; i++)
		{
			if (!(list.get_Item(i) is BattleActorChar battleActorChar) || battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) || battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_RandomShiftImmune) || (p8 != null && !BattleTeamTypeRelationship._0024bYA(p8, battleActorChar) && battleActorChar._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)))
			{
				continue;
			}
			int num2 = p1._0024Rgd(list2.Count);
			for (int j = 0; j < list2.Count; j++)
			{
				int num3 = j + num2;
				if (num3 >= list2.Count)
				{
					num3 -= list2.Count;
				}
				BattleGrid battleGrid = list2.get_Item(num3);
				if (battleGrid._0024FH(battleActorChar) && battleGrid._0024JH() == null)
				{
					_0024gdb(p1, battleActorChar, battleGrid, p4: false, p5: false);
					break;
				}
			}
		}
	}

	public static void _0024Fdb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4 = 0, int p5 = 0)
	{
		BattleGrid destGrid = null;
		GridUtility._0024ef(p1._0024ked(), p3._0024GGC(), 1, (BattleGrid battleGrid) =>
		{
			if (p2._0024NI(battleGrid))
			{
				destGrid = battleGrid;
				return true;
			}
			return false;
		});
		_0024gdb(p1, p2, destGrid, p4: true, p5: false, p4, p5);
	}

	public static void _0024gdb(IBattleActorEnv p1, BattleActorChar p2, BattleGrid p3, bool p4, bool p5, int p6 = 0, int p7 = 0)
	{
		if (p3 == null)
		{
			DebugUtility._0024WDb("BattlePassiveMoveHelper::ProcessTeleportToDestGrid fail destGrid is null");
		}
		else if (!p3._0024FH(p2))
		{
			DebugUtility._0024WDb("BattlePassiveMoveHelper::ProcessTeleportToDestGrid fail destGrid actor cant stay");
		}
		else if (p2._0024KI())
		{
			p1._0024fAb(p2, p3._0024DH(), p4, p6, p7);
			if (p5)
			{
				p1._0024hfd(p2, p3._0024DH());
				p1._0024Wed()._0024lYA(p2);
			}
			else
			{
				ActorSkillBase currentContextSkill = p1._0024Wed().CurrentContextSkill;
				ActorBufBase currentContextBuf = p1._0024Wed().CurrentContextBuf;
				if (currentContextSkill != null)
				{
					p1._0024hfd(p2, p3._0024DH());
					currentContextSkill._0024neA(p2);
				}
				else if (currentContextBuf != null && currentContextBuf._0024MLC())
				{
					p1._0024hfd(p2, p3._0024DH());
					p1._0024Wed()._0024lYA(p2);
				}
				else
				{
					p1._0024hfd(p2, p3._0024DH(), null, p4: true);
				}
			}
			p2._0024EjC(p2);
		}
		else
		{
			DebugUtility._0024wDb("ProcessTeleportToDestGrid srcActorChar:{0} IsCanBeTeleport=false", p2._0024wgC());
		}
	}

	public static void _0024Gdb(IBattleActorEnv p1, BattleActorChar p2, IEnumerable<BattleActorChar> p3, int? p4, ActorSkillBase p5, ActorPassiveSkill p6, ActorBufBase p7, int? p8)
	{
		foreach (BattleActorChar item in p3)
		{
			if (item._0024hJC() && !item._0024iGC())
			{
				Grid2D? grid2D = _0024Idb(p1, p2, item, PassiveMoveType.PassiveMoveType_AttractNearby, 0, out var p9, out var p10);
				if (grid2D.HasValue)
				{
					p2._0024fAb(item, grid2D.Value, p4: false, 0, 0);
					p2._0024EjC(item);
				}
				if (p4.HasValue & p9)
				{
					item._0024AHC(p4.Value, 1, -1, BufSrcType.BuffApply, p2, p5, p6, p7);
				}
				if (p8.HasValue & p10)
				{
					item._0024AHC(p8.Value, 1, -1, BufSrcType.BuffApply, p2, p5, p6, p7);
				}
			}
		}
	}

	public static void _0024hdb(IBattleActorEnv p1, BattleActorChar p2, List<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9)
	{
		foreach (BattleActorChar item in p3)
		{
			if (!item._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative) && !item._0024xhC(FightLogicFlag.FightLogicFlag_RepulseAndAttractDirectionShiftImmune) && (BattleTeamTypeRelationship._0024bYA(p2, item) || !item._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport)) && item._0024hJC() && !item._0024iGC())
			{
				Grid2D? p10 = p7?._0024seA();
				Grid2D? grid2D = _0024Idb(p1, p2, item, p4, p5, out var _, out var _, p10);
				if (grid2D.HasValue)
				{
					p2._0024fAb(item, grid2D.Value, p4: false, 0, 0);
					p2._0024EjC(item);
				}
			}
		}
	}

	public static void _0024Hdb(IBattleActorEnv p1, BattleActorChar p2, IEnumerable<BattleActorChar> p3, int? p4, ActorSkillBase p5, ActorPassiveSkill p6, ActorBufBase p7, int p8, int? p9)
	{
		if (p3.Count() == 0)
		{
			return;
		}
		if (p3.Count() == 1)
		{
			BattleActorChar p10 = p3.FirstOrDefault();
			_0024idb(p1, p2, p10, p4, p5, p6, p7, p8, p9);
			return;
		}
		List<BattleActorChar> list = p3.ToList();
		_0024udb(list, p2._0024GGC());
		foreach (BattleActorChar item in list)
		{
			_0024idb(p1, p2, item, p4, p5, p6, p7, p8, p9);
		}
	}

	public static void _0024idb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int? p4, ActorSkillBase p5, ActorPassiveSkill p6, ActorBufBase p7, int p8, int? p9)
	{
		if (p3 != null && p3._0024hJC() && !p3._0024iGC())
		{
			Grid2D? grid2D = _0024Idb(p1, p2, p3, PassiveMoveType.PassiveMoveType_PushByGuardAttack, p8, out var p10, out var p11, p2._0024xi());
			if (grid2D.HasValue)
			{
				p2._0024cAb(p3, grid2D.Value, p4: false, 0, 0);
				p2._0024EjC(p3);
			}
			if (p4.HasValue & p10)
			{
				p3._0024AHC(p4.Value, 1, -1, BufSrcType.BuffApply, p2, p5, p6, p7);
			}
			if (p9.HasValue & p11)
			{
				p3._0024AHC(p9.Value, 1, -1, BufSrcType.BuffApply, p2, p5, p6, p7);
			}
		}
	}

	public static Grid2D? _0024Idb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, PassiveMoveType p4, int p5, out bool p6, out bool p7, Grid2D? p8 = null, bool p9 = true)
	{
		p6 = false;
		p7 = false;
		Grid2D? grid2D = null;
		if (p3 == p1._0024Lgd())
		{
			return null;
		}
		Grid2D grid2D2 = p3._0024GGC();
		switch (p4)
		{
		case PassiveMoveType.PassiveMoveType_PushByRemainedDistance:
		{
			int num = _0024jdb(p2._0024GGC(), grid2D2, p5);
			if (num <= 0)
			{
				return null;
			}
			grid2D = _0024mdb(p1, p2, p3, num, out p6, out p7, p9);
			break;
		}
		case PassiveMoveType.PassiveMoveType_Push:
			grid2D = _0024mdb(p1, p2, p3, p5, out p6, out p7, p9);
			break;
		case PassiveMoveType.PassiveMoveType_Draw:
			grid2D = _0024pdb(p1, p2, p3, p5, out p6, out p7, p9);
			break;
		case PassiveMoveType.PassiveMoveType_AttractNearby:
			grid2D = _0024sdb(p1, p2, p3, p9);
			break;
		case PassiveMoveType.PassiveMoveType_PushByGuardAttack:
		case PassiveMoveType.PassiveMoveType_PushBySkillDirection:
			grid2D = _0024Ndb(p1, p8, p3, p5, out p6, out p7, p9);
			break;
		case PassiveMoveType.PassiveMoveType_DrawBySkillDirection:
			if (p8.HasValue)
			{
				Grid2D value = p8.Value;
				Grid2D value2 = new Grid2D(-value.m_x, -value.m_y);
				grid2D = _0024Ndb(p1, value2, p3, p5, out p6, out p7, p9);
			}
			break;
		case PassiveMoveType.PassiveMoveType_PushBothSidesX:
			grid2D = _0024odb(p1, p2, p3, p5, out p6, out p7, p9);
			break;
		case PassiveMoveType.PassiveMoveType_PushBothSidesY:
			grid2D = _0024Odb(p1, p2, p3, p5, out p6, out p7, p9);
			break;
		case PassiveMoveType.PassiveMoveType_RepulseDirectionShift:
			grid2D = _0024qdb(p1, p2, p3, p5);
			break;
		case PassiveMoveType.PassiveMoveType_AttractDirectionShift:
			grid2D = _0024Qdb(p1, p2, p3, p5);
			break;
		case PassiveMoveType.PassiveMoveType_PushByVerticalDirection:
			grid2D = _0024tdb(p1, p8, p2, p3, p5, out p6, out p7, p9);
			break;
		case PassiveMoveType.PassiveMoveType_DrawByVerticalDirection:
			grid2D = _0024Tdb(p1, p8, p2, p3, p5, out p6, out p7, p9);
			break;
		case PassiveMoveType.PassiveMoveType_ReverseDirectionRepulseShift:
			grid2D = _0024rdb(p1, p2, p3, p5);
			break;
		case PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2:
			grid2D = _0024Rdb(p1, p8, p2, p3, p5, out p6, out p7, p9);
			break;
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D p10 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024HFb(grid2D3.GetValueOrDefault(), p10)))
			{
				_0024Jdb(p1, p3, grid2D.Value, p4: true, p5: true);
			}
		}
		return grid2D;
	}

	public static int _0024jdb(Grid2D p1, Grid2D p2, int p3)
	{
		if (p3 <= 0 || Grid2D._0024hFb(p1, p2) || (p1.m_x != p2.m_x && p1.m_y != p2.m_y))
		{
			return 0;
		}
		return Math.Max(0, p3 - Grid2D._0024gFb(p1, p2));
	}

	public static void _0024Jdb(IBattleActorEnv p1, BattleActorChar p2, Grid2D p3, bool p4 = false, bool p5 = false, List<BattleActorChar> p6 = null)
	{
		FightCtx fightCtx = p1._0024Wed();
		ActorSkillBase currentContextSkill = fightCtx.CurrentContextSkill;
		ActorBufBase currentContextBuf = fightCtx.CurrentContextBuf;
		bool flag = false;
		if (currentContextBuf != null && currentContextBuf is IActorBufDirectPosChangeHandler actorBufDirectPosChangeHandler)
		{
			flag = actorBufDirectPosChangeHandler._0024GnC();
		}
		if (flag)
		{
			p1._0024vFd(p3)._0024IH(p2, p2: false);
			return;
		}
		ActorBufCanGuardAttack actorBufCanGuardAttack = null;
		if (p5 && currentContextBuf != null && currentContextBuf._0024Ul(FightLogicFlag.FightLogicFlag_IsGuardAttack))
		{
			actorBufCanGuardAttack = currentContextBuf._0024Cl() as ActorBufCanGuardAttack;
		}
		if (currentContextSkill != null && currentContextSkill._0024iDA())
		{
			currentContextSkill._0024neA(p2);
		}
		else if (p4 && currentContextBuf != null && currentContextBuf._0024MLC() && fightCtx.CanHandlePosChange)
		{
			fightCtx._0024lYA(p2);
		}
		else if (actorBufCanGuardAttack != null)
		{
			actorBufCanGuardAttack._0024RL(p2);
		}
		else if (p6 != null)
		{
			_0024kdb(p6, p2);
		}
		else
		{
			p1._0024vFd(p3)._0024IH(p2, p2: false);
		}
	}

	private static void _0024kdb(List<BattleActorChar> p1, BattleActorChar p2)
	{
		if (!p1.Contains(p2))
		{
			p1.Add(p2);
		}
	}

	private static void _0024Kdb(IBattleActorEnv p1, List<BattleActorChar> p2)
	{
		for (int i = 0; i < p2.Count; i++)
		{
			BattleActorChar battleActorChar = p2.get_Item(i);
			if (battleActorChar != null)
			{
				p1._0024vFd(battleActorChar._0024GGC())?._0024IH(battleActorChar, p2: false);
			}
		}
		p2.Clear();
	}

	public static Grid2D? _0024ldb(IBattleActorEnv p1, Grid2D p2, BattleActorChar p3, PassiveMoveType p4, int p5, out bool p6, out bool p7)
	{
		p6 = false;
		p7 = false;
		Grid2D? grid2D = null;
		if (p3 == p1._0024Lgd())
		{
			return null;
		}
		Grid2D grid2D2 = p3._0024GGC();
		switch (p4)
		{
		case PassiveMoveType.PassiveMoveType_Push:
			grid2D = _0024ndb(p1, p2, p3, p5, out p6, out p7);
			break;
		case PassiveMoveType.PassiveMoveType_Draw:
			grid2D = _0024Pdb(p1, p2, p3, p5, out p6, out p7);
			break;
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D p8 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024HFb(grid2D3.GetValueOrDefault(), p8)))
			{
				_0024Jdb(p1, p3, grid2D.Value, p4: true);
			}
		}
		return grid2D;
	}

	public static Grid2D? _0024Ldb(IBattleActorEnv p1, BattleDir p2, BattleActorChar p3, PassiveMoveType p4, int p5, out bool p6, out bool p7, List<BattleActorChar> p8 = null)
	{
		p6 = false;
		p7 = false;
		Grid2D? grid2D = null;
		if (p3 == p1._0024Lgd())
		{
			return null;
		}
		Grid2D grid2D2 = p3._0024GGC();
		if ((uint)(p4 - 1) <= 1u || (uint)(p4 - 14) <= 3u || p4 == PassiveMoveType.PassiveMoveType_PushByStoredDir)
		{
			grid2D = _0024Ndb(p1, p2._0024gf(), p3, p5, out p6, out p7);
		}
		if (grid2D.HasValue)
		{
			Grid2D? grid2D3 = grid2D;
			Grid2D p9 = grid2D2;
			if (!grid2D3.HasValue || (grid2D3.HasValue && Grid2D._0024HFb(grid2D3.GetValueOrDefault(), p9)))
			{
				_0024Jdb(p1, p3, grid2D.Value, p4: true, p5: false, p8);
			}
		}
		return grid2D;
	}

	public static Grid2D? _0024mdb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4, out bool p5, out bool p6, bool p7)
	{
		p5 = false;
		p6 = false;
		if (p7 && p3._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			p6 = true;
			return null;
		}
		Grid2D grid2D;
		if (p2._0024LI())
		{
			if (Math.Abs(p2._0024GGC().m_x - p3._0024GGC().m_x) <= 1)
			{
				grid2D = new Grid2D(p3._0024GGC().m_x, p2._0024GGC().m_y);
			}
			else
			{
				if (Math.Abs(p2._0024GGC().m_y - p3._0024GGC().m_y) > 1)
				{
					return null;
				}
				grid2D = new Grid2D(p2._0024GGC().m_x, p3._0024GGC().m_y);
			}
		}
		else
		{
			grid2D = p2._0024GGC();
			if (grid2D.m_x != p3._0024GGC().m_x && grid2D.m_y != p3._0024GGC().m_y)
			{
				return null;
			}
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (grid2D.m_x == p3._0024GGC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= p3._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= p4; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((grid2D.m_x > p3._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= p4; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p3._0024GGC().m_x + j, p3._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p3._0024GGC().m_x - j, p3._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = p3._0024oGC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item6);
			if (battleGrid == null)
			{
				p5 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !_0024Mdb(battleActorChar) && !battleActorChar._0024kkC())
			{
				p5 = true;
				break;
			}
			if (!battleGrid._0024FH(p3))
			{
				p5 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)p3)._0024OtC()._0024Igd(p3, list2);
			p3._0024PGC();
			p3._0024QGC();
			p3._0024qGC();
		}
		return result;
	}

	public static bool _0024Mdb(BattleActorChar p1)
	{
		if (!p1._0024iGC())
		{
			return false;
		}
		if (p1._0024Ki())
		{
			return false;
		}
		if (p1._0024NhC(BufFuncType.BufFuncType_ReplaceOnDeath).Count != 0)
		{
			return false;
		}
		if (p1._0024NhC(BufFuncType.BufFuncType_ReplaceOnDeathWithBuf).Count != 0)
		{
			return false;
		}
		return true;
	}

	public static Grid2D? _0024ndb(IBattleActorEnv p1, Grid2D p2, BattleActorChar p3, int p4, out bool p5, out bool p6)
	{
		p5 = false;
		p6 = false;
		if (p3._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			p6 = true;
			return null;
		}
		if (p2.m_x != p3._0024GGC().m_x && p2.m_y != p3._0024GGC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (p2.m_x == p3._0024GGC().m_x)
		{
			BattleDir battleDir = ((p2.m_y <= p3._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= p4; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((p2.m_x > p3._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= p4; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p3._0024GGC().m_x + j, p3._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p3._0024GGC().m_x - j, p3._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = p3._0024oGC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item6);
			if (battleGrid == null)
			{
				p5 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !_0024Mdb(battleActorChar) && !battleActorChar._0024kkC())
			{
				p5 = true;
				break;
			}
			if (!battleGrid._0024FH(p3))
			{
				p5 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)p3)._0024OtC()._0024Igd(p3, list2);
			p3._0024PGC();
			p3._0024QGC();
			p3._0024qGC();
		}
		return result;
	}

	public static Grid2D? _0024Ndb(IBattleActorEnv p1, Grid2D? p2, BattleActorChar p3, int p4, out bool p5, out bool p6, bool p7 = true)
	{
		p5 = false;
		p6 = false;
		if (!p2.HasValue)
		{
			return null;
		}
		Grid2D value = p2.Value;
		if (value.m_x == 0 && value.m_y == 0)
		{
			return null;
		}
		if (value.m_x > 1 || value.m_y > 1 || value.m_x < -1 || value.m_y < -1)
		{
			return null;
		}
		if (p7 && p3._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			p6 = true;
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		for (int i = 1; i <= p4; i++)
		{
			Grid2D item = new Grid2D(p3._0024GGC().m_x + value.m_x * i, p3._0024GGC().m_y + value.m_y * i);
			list.Add(item);
		}
		BattleGrid item2 = p3._0024oGC();
		list2.Add(item2);
		foreach (Grid2D item3 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item3);
			if (battleGrid == null)
			{
				p5 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !_0024Mdb(battleActorChar) && !battleActorChar._0024kkC())
			{
				p5 = true;
				break;
			}
			if (!battleGrid._0024FH(p3))
			{
				p5 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)p3)._0024OtC()._0024Igd(p3, list2);
			p3._0024PGC();
			p3._0024QGC();
			p3._0024qGC();
		}
		return result;
	}

	public static Grid2D? _0024odb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4, out bool p5, out bool p6, bool p7)
	{
		Grid2D value = default;
		if (p3._0024GGC().m_x - p2._0024GGC().m_x > 0)
		{
			value = new Grid2D(1, 0);
		}
		else if (p3._0024GGC().m_x - p2._0024GGC().m_x < 0)
		{
			value = new Grid2D(-1, 0);
		}
		return _0024Ndb(p1, value, p3, p4, out p5, out p6, p7);
	}

	public static Grid2D? _0024Odb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4, out bool p5, out bool p6, bool p7)
	{
		Grid2D value = default;
		if (p3._0024GGC().m_y - p2._0024GGC().m_y > 0)
		{
			value = new Grid2D(0, 1);
		}
		else if (p3._0024GGC().m_y - p2._0024GGC().m_y < 0)
		{
			value = new Grid2D(0, -1);
		}
		return _0024Ndb(p1, value, p3, p4, out p5, out p6, p7);
	}

	public static Grid2D? _0024pdb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4, out bool p5, out bool p6, bool p7)
	{
		p5 = false;
		p6 = false;
		if (p7 && p3._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			p6 = true;
			return null;
		}
		Grid2D grid2D;
		if (p2._0024LI())
		{
			if (Math.Abs(p2._0024GGC().m_x - p3._0024GGC().m_x) <= 1)
			{
				grid2D = new Grid2D(p3._0024GGC().m_x, p2._0024GGC().m_y);
			}
			else
			{
				if (Math.Abs(p2._0024GGC().m_y - p3._0024GGC().m_y) > 1)
				{
					return null;
				}
				grid2D = new Grid2D(p2._0024GGC().m_x, p3._0024GGC().m_y);
			}
		}
		else
		{
			grid2D = p2._0024GGC();
			if (grid2D.m_x != p3._0024GGC().m_x && grid2D.m_y != p3._0024GGC().m_y)
			{
				return null;
			}
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (grid2D.m_x == p3._0024GGC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= p3._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir == BattleDir.BattleDir_Up;
			for (int i = 1; i <= p4; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((grid2D.m_x > p3._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir == BattleDir.BattleDir_Right;
			for (int j = 1; j <= p4; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p3._0024GGC().m_x + j, p3._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p3._0024GGC().m_x - j, p3._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = p3._0024oGC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item6);
			if (battleGrid == null)
			{
				p5 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !_0024Mdb(battleActorChar) && !battleActorChar._0024kkC())
			{
				p5 = true;
				break;
			}
			if (!battleGrid._0024FH(p3))
			{
				p5 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)p3)._0024OtC()._0024Igd(p3, list2);
			p3._0024PGC();
			p3._0024QGC();
			p3._0024qGC();
		}
		return result;
	}

	public static Grid2D? _0024Pdb(IBattleActorEnv p1, Grid2D p2, BattleActorChar p3, int p4, out bool p5, out bool p6)
	{
		p5 = false;
		p6 = false;
		if (p3._0024xhC(FightLogicFlag.FightLogicFlag_PassiveMoveImmune))
		{
			p6 = true;
			return null;
		}
		if (p2.m_x != p3._0024GGC().m_x && p2.m_y != p3._0024GGC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		if (p2.m_x == p3._0024GGC().m_x)
		{
			BattleDir battleDir = ((p2.m_y <= p3._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir == BattleDir.BattleDir_Up;
			for (int i = 1; i <= p4; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((p2.m_x > p3._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir == BattleDir.BattleDir_Right;
			for (int j = 1; j <= p4; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p3._0024GGC().m_x + j, p3._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p3._0024GGC().m_x - j, p3._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		BattleGrid item5 = p3._0024oGC();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item6);
			if (battleGrid == null)
			{
				p5 = true;
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar != null && !_0024Mdb(battleActorChar) && !battleActorChar._0024kkC())
			{
				p5 = true;
				break;
			}
			if (!battleGrid._0024FH(p3))
			{
				p5 = true;
				break;
			}
			list2.Add(battleGrid);
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			((IBattleActorCompOwner)p3)._0024OtC()._0024Igd(p3, list2);
			p3._0024PGC();
			p3._0024QGC();
			p3._0024qGC();
		}
		return result;
	}

	public static Grid2D? _0024qdb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4)
	{
		Grid2D grid2D = p2._0024GGC();
		if (grid2D.m_x != p3._0024GGC().m_x && grid2D.m_y != p3._0024GGC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		new List<BattleGrid>();
		if (grid2D.m_x == p3._0024GGC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= p3._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= p4; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((grid2D.m_x > p3._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= p4; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p3._0024GGC().m_x + j, p3._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p3._0024GGC().m_x - j, p3._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		foreach (Grid2D item5 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item5);
			if (battleGrid == null)
			{
				break;
			}
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			result = _0024Sdb(p1, p3, result.Value);
		}
		return result;
	}

	public static Grid2D? _0024Qdb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4)
	{
		Grid2D grid2D = p2._0024GGC();
		if (grid2D.m_x != p3._0024GGC().m_x && grid2D.m_y != p3._0024GGC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		new List<BattleGrid>();
		if (grid2D.m_x == p3._0024GGC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= p3._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir == BattleDir.BattleDir_Up;
			for (int i = 1; i <= p4; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y + i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p3._0024GGC().m_x, p3._0024GGC().m_y - i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((grid2D.m_x > p3._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir == BattleDir.BattleDir_Right;
			for (int j = 1; j <= p4; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p3._0024GGC().m_x + j, p3._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p3._0024GGC().m_x - j, p3._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		p3._0024oGC();
		foreach (Grid2D item5 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item5);
			if (battleGrid == null)
			{
				break;
			}
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			result = _0024Sdb(p1, p3, result.Value);
		}
		return result;
	}

	public static Grid2D? _0024rdb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, int p4)
	{
		Grid2D grid2D = p2._0024GGC();
		if (grid2D.m_x != p3._0024GGC().m_x && grid2D.m_y != p3._0024GGC().m_y)
		{
			return null;
		}
		Grid2D? result = null;
		List<Grid2D> list = new List<Grid2D>();
		if (grid2D.m_x == p3._0024GGC().m_x)
		{
			BattleDir battleDir = ((grid2D.m_y <= p3._0024GGC().m_y) ? BattleDir.BattleDir_Down : BattleDir.BattleDir_Up);
			bool flag = battleDir != BattleDir.BattleDir_Up;
			for (int i = 1; i <= p4; i++)
			{
				if (flag)
				{
					Grid2D item = new Grid2D(p2._0024GGC().m_x, p2._0024GGC().m_y - i);
					list.Add(item);
				}
				else
				{
					Grid2D item2 = new Grid2D(p2._0024GGC().m_x, p2._0024GGC().m_y + i);
					list.Add(item2);
				}
			}
		}
		else
		{
			BattleDir battleDir = ((grid2D.m_x > p3._0024GGC().m_x) ? BattleDir.BattleDir_Right : BattleDir.BattleDir_Left);
			bool flag2 = battleDir != BattleDir.BattleDir_Right;
			for (int j = 1; j <= p4; j++)
			{
				if (flag2)
				{
					Grid2D item3 = new Grid2D(p2._0024GGC().m_x - j, p2._0024GGC().m_y);
					list.Add(item3);
				}
				else
				{
					Grid2D item4 = new Grid2D(p2._0024GGC().m_x + j, p2._0024GGC().m_y);
					list.Add(item4);
				}
			}
		}
		foreach (Grid2D item5 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item5);
			if (battleGrid == null)
			{
				break;
			}
			result = battleGrid._0024DH();
		}
		if (result.HasValue)
		{
			result = _0024Sdb(p1, p3, result.Value);
		}
		return result;
	}

	public static Grid2D? _0024Rdb(IBattleActorEnv p1, Grid2D? p2, BattleActorChar p3, BattleActorChar p4, int p5, out bool p6, out bool p7, bool p8)
	{
		p6 = false;
		p7 = false;
		Grid2D grid2D = p3._0024GGC();
		Grid2D grid2D2 = p4._0024GGC();
		if (grid2D.X != grid2D2.X && grid2D.Y != grid2D2.Y)
		{
			return null;
		}
		if (p2.HasValue)
		{
			Grid2D? p9 = null;
			if (p2.Value.Y == 0)
			{
				int num = grid2D2.X - grid2D.X;
				int p10 = ((num <= 0) ? ((num % 2 != 0) ? 1 : (-1)) : ((num % 2 == 0) ? 1 : (-1)));
				p9 = new Grid2D(0, p10);
			}
			else if (p2.Value.X == 0)
			{
				int num2 = grid2D2.Y - grid2D.Y;
				int p11 = ((num2 <= 0) ? ((num2 % 2 == 0) ? 1 : (-1)) : ((num2 % 2 != 0) ? 1 : (-1)));
				p9 = new Grid2D(p11, 0);
			}
			if (!p9.HasValue)
			{
				return null;
			}
			return _0024Ndb(p1, p9, p4, p5, out p6, out p7, p8);
		}
		return null;
	}

	public static Grid2D? _0024sdb(IBattleActorEnv p1, BattleActorChar p2, BattleActorChar p3, bool p4)
	{
		if (p4 && p3._0024xhC(FightLogicFlag.FightLogicFlag_BanTeleportNegative))
		{
			return null;
		}
		if (!BattleTeamTypeRelationship._0024bYA(p2, p3) && p3._0024xhC(FightLogicFlag.FightLogicFlag_BanEnemyTeleport))
		{
			return null;
		}
		return _0024Sdb(p1, p3, p2._0024GGC());
	}

	public static Grid2D? _0024Sdb(IBattleActorEnv p1, BattleActorChar p2, Grid2D p3)
	{
		Grid2D? result = p3;
		if (!p1._0024vFd(p3)._0024FH(p2))
		{
			result = GridUtility._0024Ef(p1._0024ked(), p3, (BattleGrid p4) => p2._0024NI(p4), p3);
		}
		if (result.HasValue)
		{
			p1._0024hfd(p2, result.Value);
		}
		return result;
	}

	public static Grid2D? _0024tdb(IBattleActorEnv p1, Grid2D? p2, BattleActorChar p3, BattleActorChar p4, int p5, out bool p6, out bool p7, bool p8)
	{
		p6 = false;
		p7 = false;
		Grid2D grid2D = p3._0024GGC();
		Grid2D grid2D2 = p4._0024GGC();
		if (grid2D.X == grid2D2.X || grid2D.Y == grid2D2.Y)
		{
			return null;
		}
		if (p2.HasValue)
		{
			Grid2D? p9 = null;
			if (p2.Value.Y == 0)
			{
				int num = grid2D2.Y - grid2D.Y;
				if (num > 0)
				{
					p9 = new Grid2D(0, 1);
				}
				else if (num < 0)
				{
					p9 = new Grid2D(0, -1);
				}
			}
			else if (p2.Value.X == 0)
			{
				int num2 = grid2D2.X - grid2D.X;
				if (num2 > 0)
				{
					p9 = new Grid2D(1, 0);
				}
				else if (num2 < 0)
				{
					p9 = new Grid2D(-1, 0);
				}
			}
			if (!p9.HasValue)
			{
				return null;
			}
			return _0024Ndb(p1, p9, p4, p5, out p6, out p7, p8);
		}
		return null;
	}

	public static Grid2D? _0024Tdb(IBattleActorEnv p1, Grid2D? p2, BattleActorChar p3, BattleActorChar p4, int p5, out bool p6, out bool p7, bool p8 = true)
	{
		p6 = false;
		p7 = false;
		Grid2D grid2D = p3._0024GGC();
		Grid2D grid2D2 = p4._0024GGC();
		if (grid2D.X == grid2D2.X || grid2D.Y == grid2D2.Y)
		{
			return null;
		}
		if (!p2.HasValue)
		{
			return null;
		}
		Grid2D? p9 = null;
		if (p2.Value.Y == 0)
		{
			int num = grid2D2.Y - grid2D.Y;
			if (num > 0)
			{
				p9 = new Grid2D(0, -1);
			}
			else if (num < 0)
			{
				p9 = new Grid2D(0, 1);
			}
		}
		else if (p2.Value.X == 0)
		{
			int num2 = grid2D2.X - grid2D.X;
			if (num2 > 0)
			{
				p9 = new Grid2D(-1, 0);
			}
			else if (num2 < 0)
			{
				p9 = new Grid2D(1, 0);
			}
		}
		if (!p9.HasValue)
		{
			return null;
		}
		return _0024Ndb(p1, p9, p4, p5, out p6, out p7, p8);
	}

	public static void _0024udb(List<BattleActorChar> p1, Grid2D p2)
	{
		p1.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			int num = Grid2D._0024gFb(battleActorChar._0024GGC(), p2);
			int num2 = Grid2D._0024gFb(battleActorChar2._0024GGC(), p2);
			if (num > num2)
			{
				return -1;
			}
			if (num < num2)
			{
				return 1;
			}
			return (battleActorChar._0024wgC() <= battleActorChar2._0024wgC()) ? 1 : (-1);
		});
	}

	public static void _0024Udb(List<BattleActorChar> p1, Grid2D p2)
	{
		p1.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			if (p2.X == 0)
			{
				if (p2.Y > 0)
				{
					if (battleActorChar._0024GGC().Y > battleActorChar2._0024GGC().Y)
					{
						return -1;
					}
					if (battleActorChar._0024GGC().Y < battleActorChar2._0024GGC().Y)
					{
						return 1;
					}
				}
				else
				{
					if (battleActorChar._0024GGC().Y < battleActorChar2._0024GGC().Y)
					{
						return -1;
					}
					if (battleActorChar._0024GGC().Y > battleActorChar2._0024GGC().Y)
					{
						return 1;
					}
				}
			}
			else if (p2.X > 0)
			{
				if (battleActorChar._0024GGC().X > battleActorChar2._0024GGC().X)
				{
					return -1;
				}
				if (battleActorChar._0024GGC().X < battleActorChar2._0024GGC().X)
				{
					return 1;
				}
			}
			else if (p2.X < 0)
			{
				if (battleActorChar._0024GGC().X < battleActorChar2._0024GGC().X)
				{
					return -1;
				}
				if (battleActorChar._0024GGC().X > battleActorChar2._0024GGC().X)
				{
					return 1;
				}
			}
			return (battleActorChar._0024wgC() <= battleActorChar2._0024wgC()) ? 1 : (-1);
		});
	}

	public static void _0024vdb(List<BattleActorChar> p1, Grid2D p2)
	{
		p1.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			int num = Grid2D._0024gFb(battleActorChar._0024GGC(), p2);
			int num2 = Grid2D._0024gFb(battleActorChar2._0024GGC(), p2);
			if (num > num2)
			{
				return 1;
			}
			if (num < num2)
			{
				return -1;
			}
			return (battleActorChar._0024wgC() <= battleActorChar2._0024wgC()) ? 1 : (-1);
		});
	}

	public static void _0024Vdb(IBattleActorEnv p1, BattleActorChar p2, IEnumerable<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9, bool p10 = true, int? p11 = 0, bool p12 = false)
	{
		if (p3.Count() == 0 || (p7 == null && p9 != null && p3.Count() == 1 && p3.First()._0024iGC()))
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>(p3.Count());
		list.AddRange(p3);
		if (p4 == PassiveMoveType.PassiveMoveType_Draw)
		{
			_0024vdb(list, p2._0024GGC());
		}
		else
		{
			_0024udb(list, p2._0024GGC());
		}
		if (!p2._0024LI())
		{
			_0024zdb(p1, p2, list, p4, p5, p6, p7, p8, p9, p10, p11, p12);
			return;
		}
		Grid2D grid2D = p2._0024GGC();
		if (p4 == PassiveMoveType.PassiveMoveType_Push || p4 == PassiveMoveType.PassiveMoveType_Draw)
		{
			List<BattleActorChar>[] array = new List<BattleActorChar>[3];
			for (int i = 0; i < 3; i++)
			{
				array[i] = new List<BattleActorChar>();
			}
			foreach (BattleActorChar item in list)
			{
				int x = item._0024GGC().m_x;
				int y = item._0024GGC().m_y;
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
					_0024zdb(p1, p2, list2, p4, p5, p6, p7, p8, p9, p10, p11, p12);
				}
			}
		}
		else
		{
			_0024zdb(p1, p2, list, p4, p5, p6, p7, p8, p9, p10, p11, p12);
		}
	}

	public static void _0024wdb(IBattleActorEnv p1, BattleActorChar p2, IEnumerable<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9, int? p10 = 0)
	{
		if (p3.Count() == 0 || p7 == null || (p9 != null && p3.Count() == 1 && p3.First()._0024iGC()))
		{
			return;
		}
		Grid2D? grid2D = p7._0024seA();
		Grid2D p11 = ((!grid2D.HasValue) ? p2._0024GGC() : p7._0024CEA()._0024DH());
		List<BattleActorChar> list = new List<BattleActorChar>(p3.Count());
		list.AddRange(p3);
		switch (p4)
		{
		case PassiveMoveType.PassiveMoveType_PushBySkillDirection:
			if (grid2D.HasValue)
			{
				_0024Udb(list, grid2D.Value);
			}
			else
			{
				_0024udb(list, p11);
			}
			break;
		case PassiveMoveType.PassiveMoveType_DrawBySkillDirection:
			_0024vdb(list, p11);
			break;
		}
		_0024zdb(p1, p2, list, p4, p5, p6, p7, p8, p9, p10: true, p10);
	}

	public static void _0024Wdb(IBattleActorEnv p1, BattleActorChar p2, IEnumerable<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9, Grid2D p10, int? p11)
	{
		if (p3.Count() != 0 && (p7 != null || p9 == null || p3.Count() != 1 || !p3.First()._0024iGC()))
		{
			List<BattleActorChar> list = new List<BattleActorChar>(p3.Count());
			list.AddRange(p3);
			_0024udb(list, p10);
			_0024Zdb(p1, p2, list, p4, p5, p6, p7, p8, p9, p10, p11);
		}
	}

	public static void _0024xdb(IBattleActorEnv p1, BattleDir p2, IEnumerable<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9, int? p10 = 0, bool p11 = false)
	{
		if (p3.Count() == 0 || (p7 == null && p9 != null && p3.Count() == 1 && p3.First()._0024iGC()))
		{
			return;
		}
		Grid2D? grid2D = p2._0024gf();
		if (!grid2D.HasValue)
		{
			return;
		}
		Grid2D dir = grid2D.Value;
		List<BattleActorChar> list = new List<BattleActorChar>(p3.Count());
		list.AddRange(p3);
		list.Sort((BattleActorChar battleActorChar, BattleActorChar battleActorChar2) =>
		{
			Grid2D grid2D2 = battleActorChar._0024GGC();
			Grid2D grid2D3 = battleActorChar2._0024GGC();
			int num = grid2D2.m_x * dir.m_x + grid2D2.m_y * dir.m_y;
			int num2 = grid2D3.m_x * dir.m_x + grid2D3.m_y * dir.m_y;
			if (num > num2)
			{
				return -1;
			}
			return (num < num2) ? 1 : (grid2D2._0024eFb() - grid2D3._0024eFb());
		});
		_0024aDb(p1, p2, list, p4, p5, p6, p7, p8, p9, p10, p11);
	}

	public static void _0024Xdb(List<BattleActorChar> p1, Grid2D p2, Grid2D? p3)
	{
		if (!p3.HasValue)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		if (p3.Value.X > 0)
		{
			foreach (BattleActorChar item in p1)
			{
				Grid2D grid2D = Grid2D._0024KFb(item._0024GGC(), p2);
				if ((grid2D.X % 2 != 0 && grid2D.Y > 0) || (grid2D.X % 2 == 0 && grid2D.Y < 0))
				{
					list.Add(item);
				}
			}
		}
		else if (p3.Value.X < 0)
		{
			foreach (BattleActorChar item2 in p1)
			{
				Grid2D grid2D2 = Grid2D._0024KFb(item2._0024GGC(), p2);
				if ((grid2D2.X % 2 != 0 && grid2D2.Y < 0) || (grid2D2.X % 2 == 0 && grid2D2.Y > 0))
				{
					list.Add(item2);
				}
			}
		}
		else if (p3.Value.Y > 0)
		{
			foreach (BattleActorChar item3 in p1)
			{
				Grid2D grid2D3 = Grid2D._0024KFb(item3._0024GGC(), p2);
				if ((grid2D3.Y % 2 != 0 && grid2D3.X < 0) || (grid2D3.Y % 2 == 0 && grid2D3.X > 0))
				{
					list.Add(item3);
				}
			}
		}
		else if (p3.Value.Y < 0)
		{
			foreach (BattleActorChar item4 in p1)
			{
				Grid2D grid2D4 = Grid2D._0024KFb(item4._0024GGC(), p2);
				if ((grid2D4.Y % 2 != 0 && grid2D4.X > 0) || (grid2D4.Y % 2 == 0 && grid2D4.X < 0))
				{
					list.Add(item4);
				}
			}
		}
		p1.Clear();
		p1.AddRange(list);
	}

	private static void _0024ydb(List<BattleActorChar> p1, Grid2D p2, Grid2D? p3)
	{
		if (!p3.HasValue)
		{
			return;
		}
		List<BattleActorChar> list = new List<BattleActorChar>();
		foreach (BattleActorChar item in p1)
		{
			if (Grid2D._0024JFb(p2, item._0024GGC(), p3.Value))
			{
				list.Add(item);
			}
		}
		p1.Clear();
		p1.AddRange(list);
	}

	public static void _0024Ydb(IBattleActorEnv p1, BattleActorChar p2, IEnumerable<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9, int? p10 = 0)
	{
		if (p3.Count() != 0 && p7 != null && (p9 == null || p3.Count() != 1 || !p3.First()._0024iGC()))
		{
			List<BattleActorChar> list = new List<BattleActorChar>(p3.Count());
			list.AddRange(p3);
			Grid2D p11 = p2._0024GGC();
			switch (p4)
			{
			case PassiveMoveType.PassiveMoveType_PushByVerticalDirection:
				_0024udb(list, p11);
				break;
			case PassiveMoveType.PassiveMoveType_DrawByVerticalDirection:
			{
				_0024vdb(list, p11);
				Grid2D? p13 = p7._0024seA();
				_0024Xdb(list, p11, p13);
				break;
			}
			case PassiveMoveType.PassiveMoveType_PushByVerticalDirectionVersion2:
			{
				Grid2D? p12 = p7._0024seA();
				_0024ydb(list, p11, p12);
				break;
			}
			}
			_0024zdb(p1, p2, list, p4, p5, p6, p7, p8, p9, p10: true, p10);
		}
	}

	private static void _0024zdb(IBattleActorEnv p1, BattleActorChar p2, List<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9, bool p10 = true, int? p11 = 0, bool p12 = false)
	{
		foreach (BattleActorChar item in p3)
		{
			BattleActorChar battleActorChar = item;
			if (battleActorChar == null)
			{
				continue;
			}
			Grid2D? p13 = p7?._0024seA();
			int p14 = p5;
			if (p12)
			{
				int num = Grid2D._0024gFb(p2._0024GGC(), item._0024GGC());
				p14 = p5 - num;
			}
			Grid2D? grid2D = _0024Idb(p1, p2, battleActorChar, p4, p14, out var p15, out var p16, p13, p10);
			if (grid2D.HasValue)
			{
				int p17 = 0;
				if (p9 != null && p9 is IActorBufPassiveMoveActionProcess actorBufPassiveMoveActionProcess)
				{
					p17 = actorBufPassiveMoveActionProcess._0024AnC();
				}
				p2._0024cAb(battleActorChar, grid2D.Value, p4 == PassiveMoveType.PassiveMoveType_Draw, p17, 0);
				p2._0024EjC(battleActorChar);
			}
			if ((p6.HasValue && p6 != 0 && p6 != -1) & p15)
			{
				battleActorChar._0024AHC(p6.Value, 1, -1, BufSrcType.BuffApply, p2, p7, p8, p9);
			}
			if ((p11.HasValue && p11 != 0 && p11 != -1) & p16)
			{
				battleActorChar._0024AHC(p11.Value, 1, -1, BufSrcType.BuffApply, p2, p7, p8, p9);
			}
		}
	}

	private static void _0024Zdb(IBattleActorEnv p1, BattleActorChar p2, List<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9, Grid2D p10, int? p11)
	{
		foreach (BattleActorChar item in p3)
		{
			if (item == null)
			{
				continue;
			}
			Grid2D? grid2D = _0024ldb(p1, p10, item, p4, p5, out var p12, out var p13);
			if (grid2D.HasValue)
			{
				int p14 = 0;
				if (p9 != null && p9 is IActorBufPassiveMoveActionProcess actorBufPassiveMoveActionProcess)
				{
					p14 = actorBufPassiveMoveActionProcess._0024AnC();
				}
				p2._0024cAb(item, grid2D.Value, p4 == PassiveMoveType.PassiveMoveType_Draw, p14, 0);
				p2._0024EjC(item);
			}
			if ((p6.HasValue && p6 != 0 && p6 != -1) & p12)
			{
				item._0024AHC(p6.Value, 1, -1, BufSrcType.BuffApply, p2, p7, p8, p9);
			}
			if ((p11.HasValue && p11 != 0 && p11 != -1) & p13)
			{
				item._0024AHC(p11.Value, 1, -1, BufSrcType.BuffApply, p2, p7, p8, p9);
			}
		}
	}

	private static void _0024aDb(IBattleActorEnv p1, BattleDir p2, List<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9, int? p10, bool p11)
	{
		List<BattleActorChar> list = (p11 ? new List<BattleActorChar>() : null);
		foreach (BattleActorChar item in p3)
		{
			if (item == null)
			{
				continue;
			}
			Grid2D? grid2D = _0024Ldb(p1, p2, item, p4, p5, out var p12, out var p13, list);
			if (grid2D.HasValue)
			{
				bool p14 = p4 == PassiveMoveType.PassiveMoveType_Draw;
				int num = 0;
				if (p9 != null && p9 is IActorBufPassiveMoveActionProcess actorBufPassiveMoveActionProcess)
				{
					num = actorBufPassiveMoveActionProcess._0024AnC();
				}
				if (num == 0 && p7 != null)
				{
					BattleActorBase battleActorBase = p7._0024WtC();
					if (battleActorBase != null && battleActorBase._0024gFC())
					{
						num = p7._0024PTC();
					}
				}
				item._0024cAb(item, grid2D.Value, p14, num, 0);
				item._0024EjC(item);
			}
			if ((p6.HasValue && p6 != 0 && p6 != -1) & p12)
			{
				item._0024AHC(p6.Value, 1, -1, BufSrcType.BuffApply, null, p7, p8, p9);
			}
			if ((p10.HasValue && p10 != 0 && p10 != -1) & p13)
			{
				item._0024AHC(p10.Value, 1, -1, BufSrcType.BuffApply, null, p7, p8, p9);
			}
		}
		if (list != null)
		{
			_0024Kdb(p1, list);
		}
	}

	public static void _0024ADb(Grid2D p1, List<BattleActorChar> p2, out List<BattleActorChar> p3, out List<BattleActorChar> p4, out List<BattleActorChar> p5, out List<BattleActorChar> p6)
	{
		if (p2 == null || p2.Count == 0)
		{
			p3 = new List<BattleActorChar>();
			p4 = new List<BattleActorChar>();
			p5 = new List<BattleActorChar>();
			p6 = new List<BattleActorChar>();
			return;
		}
		p3 = p2.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024GGC().m_y > p1.m_y && battleActorChar._0024GGC().m_x == p1.m_x);
		p4 = p2.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024GGC().m_y < p1.m_y && battleActorChar._0024GGC().m_x == p1.m_x);
		p5 = p2.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024GGC().m_x < p1.m_x && battleActorChar._0024GGC().m_y == p1.m_y);
		p6 = p2.FindAll((BattleActorChar battleActorChar) => battleActorChar._0024GGC().m_x > p1.m_x && battleActorChar._0024GGC().m_y == p1.m_y);
	}

	public static void _0024bDb(IBattleActorEnv p1, BattleActorChar p2, IEnumerable<BattleActorChar> p3, PassiveMoveType p4, int p5, int? p6, ActorSkillBase p7, ActorPassiveSkill p8, ActorBufBase p9)
	{
		if (p3.Count() != 0 && (p7 != null || p9 == null || p3.Count() != 1 || !p3.First()._0024iGC()))
		{
			List<BattleActorChar> list = new List<BattleActorChar>(p3.Count());
			list.AddRange(p3);
			_0024udb(list, p2._0024GGC());
			_0024hdb(p1, p2, list, p4, p5, p6, p7, p8, p9);
		}
	}

	public static void _0024BDb(IBattleActorEnv p1, BattleActorChar p2, ActorSkillBase p3, bool p4, bool p5, int p6 = -1)
	{
		if (p4)
		{
			BattleGrid p7 = p3._0024CEA();
			List<BattleGrid> p8 = p3._0024EEA();
			BattleGrid p9 = _0024cDb(p1, p2, p3, p7, p8, p5, p6);
			_0024dDb(p1, p2, p3, p9);
		}
	}

	public static BattleGrid _0024cDb(IBattleActorEnv p1, BattleActorChar p2, ActorSkillBase p3, BattleGrid p4, IEnumerable<BattleGrid> p5, bool p6, int p7 = -1, ICollection<BattleGrid> p8 = null)
	{
		if (p4 == null)
		{
			return null;
		}
		Grid2D grid2D = p2._0024GGC();
		Grid2D grid2D2 = p4._0024DH();
		Grid2D p9 = Grid2D._0024KFb(grid2D2, grid2D);
		BattleGrid battleGrid = _0024DDb(p5, p2, p3, grid2D, grid2D2, p9, p6, p7, p8);
		if (battleGrid == null)
		{
			battleGrid = _0024eDb(p1, p2, p3, grid2D, grid2D2, p9, p6, p7, p4, p8);
		}
		return battleGrid;
	}

	public static BattleGrid _0024CDb(IBattleActorEnv p1, BattleActorChar p2, ActorSkillBase p3, Grid2D p4, Grid2D p5)
	{
		if (Grid2D._0024hFb(p4, p5) || !Grid2D._0024iFb(p4, p5))
		{
			return null;
		}
		return _0024DDb(_0024fDb(p1, p4, p5), p2, p3, p4, p5, Grid2D._0024KFb(p5, p4), p7: false, Grid2D._0024gFb(p4, p5));
	}

	public static void _0024dDb(IBattleActorEnv p1, BattleActorChar p2, ActorSkillBase p3, BattleGrid p4, bool p5 = true)
	{
		if (p4 == null)
		{
			return;
		}
		List<BattleGrid> list = ((IBattleActorCompOwner)p2)._0024rtC()._0024fqC(p2._0024oGC(), p4, (DJNode dJNode, DJLink dJLink) => 1, out var _);
		TeleportToFarPassThroughInfo teleportToFarPassThrough = p1._0024Wed().TeleportToFarPassThrough;
		foreach (BattleGrid item in list)
		{
			teleportToFarPassThrough._0024hYA(p2, item);
		}
		p2._0024jjC(p2);
		p3._0024ieA(Grid2D._0024gFb(p2._0024GGC(), p4._0024DH()));
		p1._0024hfd(p2, p4._0024DH());
		if (p5)
		{
			p2._0024cAb(p2, p4._0024DH(), p4: true, 0, 0);
		}
		p2._0024EjC(p2);
	}

	private static BattleGrid _0024DDb(IEnumerable<BattleGrid> p1, BattleActorChar p2, ActorSkillBase p3, Grid2D p4, Grid2D p5, Grid2D p6, bool p7, int p8, ICollection<BattleGrid> p9 = null)
	{
		int num = 0;
		BattleGrid result = null;
		foreach (BattleGrid item in p1)
		{
			if (item == null)
			{
				break;
			}
			Grid2D grid2D = item._0024DH();
			if (Grid2D._0024jFb(p4, p5, p4, grid2D) && !item._0024WH(p2))
			{
				break;
			}
			Grid2D grid2D2 = Grid2D._0024KFb(grid2D, p4);
			if (p6.m_x == 0)
			{
				if (grid2D2.m_x != 0 || p6.m_y * grid2D2.m_y <= 0)
				{
					continue;
				}
			}
			else if (p6.m_y == 0 && (grid2D2.m_y != 0 || p6.m_x * grid2D2.m_x <= 0))
			{
				continue;
			}
			if ((!p7 || !(p9?.Contains(item) ?? p3._0024NDA(item))) && p2._0024NI(item))
			{
				int num2 = Math.Abs(grid2D2.m_y) + Math.Abs(grid2D2.m_x);
				if ((p8 <= 0 || num2 <= p8) && num2 > num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private static BattleGrid _0024eDb(IBattleActorEnv p1, BattleActorChar p2, ActorSkillBase p3, Grid2D p4, Grid2D p5, Grid2D p6, bool p7, int p8, BattleGrid p9, ICollection<BattleGrid> p10)
	{
		int num = p3._0024mCA();
		if (num <= 0)
		{
			return null;
		}
		int num2 = _0024EDb(p3._0024hEA());
		if (num2 > 0)
		{
			int num3 = _0024EDb(p3._0024kEA(p9));
			if (num3 > 0)
			{
				num += num3 - num2;
				if (num <= 0)
				{
					return null;
				}
			}
		}
		int num4 = Math.Sign(p6.m_x);
		int num5 = Math.Sign(p6.m_y);
		if (num4 != 0 && num5 != 0)
		{
			return null;
		}
		int num6 = num;
		if (p8 > 0 && num6 > p8)
		{
			num6 = p8;
		}
		return _0024DDb(_0024fDb(p3: new Grid2D(p4.X + num4 * num6, p4.Y + num5 * num6), p1: p1, p2: p4), p2, p3, p4, p5, p6, p7, p8, p10);
	}

	private static int _0024EDb(SkillFormType p1)
	{
		return p1 switch
		{
			SkillFormType.SkillFormType_Line4by3NoLine4by1 => 4, 
			SkillFormType.SkillFormType_Line5by3NoLine5by1 => 5, 
			SkillFormType.SkillFormType_Line6by3NoLine6by1 => 6, 
			SkillFormType.SkillFormType_Line7by3NoLine7by1 => 7, 
			_ => 0, 
		};
	}

	private static IEnumerable<BattleGrid> _0024fDb(IBattleActorEnv p1, Grid2D p2, Grid2D p3)
	{
		Grid2D grid2D = Grid2D._0024KFb(p3, p2);
		int num = Math.Sign(grid2D.m_x);
		int num2 = Math.Sign(grid2D.m_y);
		int num3 = Math.Abs(grid2D.m_x) + Math.Abs(grid2D.m_y);
		if (num == 0 || num2 == 0)
		{
			int num4 = 1;
			while (num4 <= num3)
			{
				Grid2D p4 = new Grid2D(p2.X + num * num4, p2.Y + num2 * num4);
				yield return p1._0024vFd(p4);
				int num5 = num4 + 1;
				num4 = num5;
			}
		}
	}

	private static BattleGrid _0024FDb(List<BattleGrid> p1, Grid2D p2, Grid2D p3)
	{
		BattleGrid battleGrid = null;
		int num = int.MinValue;
		int num2 = int.MinValue;
		int num3 = int.MaxValue;
		foreach (BattleGrid item in p1)
		{
			if (item != null)
			{
				Grid2D p4 = item._0024DH();
				int num4 = Grid2D._0024gFb(p2, p4);
				int num5 = _0024gDb(p2, p4, p3);
				int num6 = p4._0024eFb();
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

	private static int _0024gDb(Grid2D p1, Grid2D p2, Grid2D p3)
	{
		Grid2D grid2D = Grid2D._0024KFb(p2, p1);
		if (p3.m_x == 0)
		{
			return Math.Sign(p3.m_y) * grid2D.m_y;
		}
		if (p3.m_y == 0)
		{
			return Math.Sign(p3.m_x) * grid2D.m_x;
		}
		return 0;
	}

	private static bool _0024GDb(Grid2D p1, Grid2D p2, out Grid2D p3)
	{
		p3 = Grid2D.Null;
		if (p1.X == p2.X)
		{
			int num = p1.Y + p2.Y;
			if (num % 2 != 0)
			{
				return false;
			}
			p3 = new Grid2D(p1.X, num / 2);
			return true;
		}
		if (p1.Y == p2.Y)
		{
			int num2 = p1.X + p2.X;
			if (num2 % 2 != 0)
			{
				return false;
			}
			p3 = new Grid2D(num2 / 2, p1.Y);
			return true;
		}
		return false;
	}

	private static bool _0024hDb(Grid2D p1, Grid2D p2)
	{
		if (p1.m_x == 0)
		{
			if (p2.m_x == 0)
			{
				return p1.m_y * p2.m_y > 0;
			}
			return false;
		}
		if (p1.m_y == 0)
		{
			if (p2.m_y == 0)
			{
				return p1.m_x * p2.m_x > 0;
			}
			return false;
		}
		return false;
	}

	private static bool _0024HDb(IBattleActorEnv p1, BattleActorChar p2, Grid2D p3, Grid2D p4)
	{
		Grid2D grid2D = Grid2D._0024KFb(p4, p3);
		int num = Math.Sign(grid2D.m_x);
		int num2 = Math.Sign(grid2D.m_y);
		int num3 = Math.Abs(grid2D.m_x) + Math.Abs(grid2D.m_y);
		if (num != 0 && num2 != 0)
		{
			return false;
		}
		for (int i = 1; i <= num3; i++)
		{
			Grid2D p5 = new Grid2D(p3.X + num * i, p3.Y + num2 * i);
			BattleGrid battleGrid = p1._0024vFd(p5);
			if (battleGrid == null || !battleGrid._0024WH(p2))
			{
				return false;
			}
		}
		return true;
	}

	public static void _0024iDb(IBattleActorEnv p1, BattleActorChar p2, ActorSkillBase p3)
	{
		Grid2D p4 = p2._0024GGC();
		Grid2D p5 = p3._0024CEA()._0024DH();
		int p6 = Grid2D._0024gFb(p4, p5);
		_0024BDb(p1, p2, p3, p4: true, p5: false, p6);
	}

	public static void _0024IDb(IBattleActorEnv p1, BattleActorChar p2, int p3, ActorSkillBase p4)
	{
		Grid2D? grid2D = p4._0024seA();
		if (!grid2D.HasValue)
		{
			return;
		}
		List<Grid2D> list = new List<Grid2D>();
		Grid2D grid2D2 = p2._0024GGC();
		if (grid2D.Value.X == 0)
		{
			for (int i = 1; i <= p3; i++)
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
			for (int j = 1; j <= p3; j++)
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
		BattleGrid item5 = p2._0024oGC();
		List<BattleGrid> list2 = new List<BattleGrid>();
		list2.Add(item5);
		foreach (Grid2D item6 in list)
		{
			BattleGrid battleGrid = p1._0024vFd(item6);
			if (battleGrid == null)
			{
				break;
			}
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if ((battleActorChar != null && !_0024Mdb(battleActorChar) && !battleActorChar._0024kkC()) || !battleGrid._0024FH(p2))
			{
				break;
			}
			list2.Add(battleGrid);
			grid2D3 = battleGrid._0024DH();
		}
		if (grid2D3.HasValue)
		{
			Grid2D? grid2D4 = grid2D3;
			Grid2D p5 = grid2D2;
			if (!grid2D4.HasValue || (grid2D4.HasValue && Grid2D._0024HFb(grid2D4.GetValueOrDefault(), p5)))
			{
				p1._0024Igd(p2, list2);
				p2._0024PGC();
				p2._0024QGC();
				p2._0024qGC();
				_0024Jdb(p1, p2, grid2D3.Value, p4: true, p5: true);
				p2._0024cAb(p2, grid2D3.Value, p4: false, 0, 0);
				p2._0024EjC(p2);
			}
		}
	}
}
