using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public static class TeamUtility
{
	public static BattleTeamType GetHostTeamType()
	{
		return GetHostTeam()?._0024VHA() ?? BattleTeamType.Invalid;
	}

	public static int GetHostTeamId()
	{
		return GetHostTeam()?._0024vHA() ?? (-1);
	}

	public static BattleTeamBase GetHostTeam()
	{
		return BattleStaticVar.hostTeam;
	}

	public static bool IsHostTeamId(int p1)
	{
		return p1 == GetHostTeamId();
	}

	public static bool IsHostTeamActorId(int p1)
	{
		return IsHostTeamActor(BattleActorInfoManager.Instance.GetActor(p1));
	}

	public static bool IsHostTeamActor(BattleActorInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1.TeamId == GetHostTeamId();
	}

	public static bool IsHostTeam(BattleTeamBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1._0024vHA() == GetHostTeamId();
	}

	public static bool IsHostTeamType(BattleTeamType p1)
	{
		return p1 == GetHostTeamType();
	}

	public static bool IsNpcTeamType(BattleTeamType p1)
	{
		if (p1 != BattleTeamType.TeamANpc && p1 != BattleTeamType.TeamBNpc)
		{
			return p1 == BattleTeamType.TeamCNpc;
		}
		return true;
	}

	public static bool IsFriendTeamType(BattleTeamType p1)
	{
		return IsFriendTeamType(p1, GetHostTeamType());
	}

	public static bool IsFriendTeamPlayerTeamType(BattleTeamType p1)
	{
		if (IsFriendTeamType(p1, GetHostTeamType()))
		{
			return !IsNpcTeamType(p1);
		}
		return false;
	}

	public static bool IsFriendTeamNpcTeamType(BattleTeamType p1)
	{
		if (IsFriendTeamType(p1, GetHostTeamType()))
		{
			return IsNpcTeamType(p1);
		}
		return false;
	}

	public static bool IsEnemyTeamPlayerTeamType(BattleTeamType p1)
	{
		if (!IsFriendTeamType(p1, GetHostTeamType()))
		{
			return !IsNpcTeamType(p1);
		}
		return false;
	}

	public static bool IsEnemyTeamNpcTeamType(BattleTeamType p1)
	{
		if (!IsFriendTeamType(p1, GetHostTeamType()))
		{
			return IsNpcTeamType(p1);
		}
		return false;
	}

	public static bool IsFriendTeamType(BattleTeamType p1, BattleTeamType p2)
	{
		if (AnalizeTeamType(p1, out var p3, out var _) && AnalizeTeamType(p2, out var p5, out var _))
		{
			return p3 == p5;
		}
		return false;
	}

	public static bool IsNpcActorId(int p1)
	{
		return IsNpcTeamType(GetActorTeamType(p1));
	}

	public static bool IsFriendTeamActorId(int p1)
	{
		return IsFriendTeamType(GetActorTeamType(p1), GetHostTeamType());
	}

	public static bool IsFriendTeamPlayerActorId(int p1)
	{
		if (IsFriendTeamType(GetActorTeamType(p1), GetHostTeamType()))
		{
			return !IsNpcActorId(p1);
		}
		return false;
	}

	public static bool IsFriendTeamNpcActorId(int p1)
	{
		if (IsFriendTeamType(GetActorTeamType(p1), GetHostTeamType()))
		{
			return IsNpcActorId(p1);
		}
		return false;
	}

	public static bool IsEnemyTeamPlayerActorId(int p1)
	{
		if (!IsFriendTeamType(GetActorTeamType(p1), GetHostTeamType()))
		{
			return !IsNpcActorId(p1);
		}
		return false;
	}

	public static bool IsEnemyTeamNpcActorId(int p1)
	{
		if (!IsFriendTeamType(GetActorTeamType(p1), GetHostTeamType()))
		{
			return IsNpcActorId(p1);
		}
		return false;
	}

	public static bool IsFriendTeamActorId(int p1, int p2)
	{
		BattleTeamType actorTeamType = GetActorTeamType(p1);
		BattleTeamType actorTeamType2 = GetActorTeamType(p2);
		if (AnalizeTeamType(actorTeamType, out var p3, out var _) && AnalizeTeamType(actorTeamType2, out var p5, out var _))
		{
			return p3 == p5;
		}
		return false;
	}

	public static BattleTeamType GetActorTeamType(int p1)
	{
		return BattleActorInfoManager.Instance.GetActor(p1)?.TeamType ?? BattleTeamType.Invalid;
	}

	private static bool AnalizeTeamType(BattleTeamType p1, out BattleTeamType p2, out bool p3)
	{
		p3 = IsNpcTeamType(p1);
		p2 = p1;
		switch (p1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamANpc:
			p2 = BattleTeamType.TeamA;
			return true;
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamBNpc:
			p2 = BattleTeamType.TeamB;
			return true;
		case BattleTeamType.TeamC:
		case BattleTeamType.TeamCNpc:
			p2 = BattleTeamType.TeamC;
			return true;
		default:
			return false;
		}
	}

	public static bool IsSameTeam(int p1, int p2)
	{
		if (AnalizeTeamType(GetActorTeamType(p1), out var p3, out var p4) && AnalizeTeamType(GetActorTeamType(p2), out var p5, out p4))
		{
			return p3 == p5;
		}
		return false;
	}

	public static bool IsTeamCamp(BattleTeamType p1, BattleCamp p2)
	{
		switch (p2)
		{
		case BattleCamp.Attack:
			if (p1 == BattleTeamType.TeamA || p1 == BattleTeamType.TeamANpc)
			{
				return true;
			}
			break;
		case BattleCamp.Defend:
			if (p1 == BattleTeamType.TeamB || p1 == BattleTeamType.TeamBNpc)
			{
				return true;
			}
			break;
		case BattleCamp.Neutral:
			if (p1 == BattleTeamType.TeamC || p1 == BattleTeamType.TeamCNpc)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public static bool IsHostCamp(int p1)
	{
		if (!IsHostTeamActorId(p1))
		{
			return IsFriendTeamActorId(p1);
		}
		return true;
	}

	public static List<int> GetFormulationListOfActorTeam(BattleActorInfo p1)
	{
		if (p1 == null || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return p1.BattleActor._0024Ej();
	}
}
