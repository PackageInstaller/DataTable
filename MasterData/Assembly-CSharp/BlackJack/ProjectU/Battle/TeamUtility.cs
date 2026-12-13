using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public static class TeamUtility
{
	public static BattleTeamType GetHostTeamType()
	{
		return GetHostTeam()?._0024kHA() ?? BattleTeamType.Invalid;
	}

	public static int GetHostTeamId()
	{
		return GetHostTeam()?._0024JHA() ?? (-1);
	}

	public static BattleTeamBase GetHostTeam()
	{
		return BattleStaticVar.hostTeam;
	}

	public static bool IsHostTeamId(int _1)
	{
		return _1 == GetHostTeamId();
	}

	public static bool IsHostTeamActorId(int _1)
	{
		return IsHostTeamActor(BattleActorInfoManager.Instance.GetActor(_1));
	}

	public static bool IsHostTeamActor(BattleActorInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1.TeamId == GetHostTeamId();
	}

	public static bool IsHostTeam(BattleTeamBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1._0024JHA() == GetHostTeamId();
	}

	public static bool IsHostTeamType(BattleTeamType _1)
	{
		return _1 == GetHostTeamType();
	}

	public static bool IsNpcTeamType(BattleTeamType _1)
	{
		if (_1 != BattleTeamType.TeamANpc && _1 != BattleTeamType.TeamBNpc)
		{
			return _1 == BattleTeamType.TeamCNpc;
		}
		return true;
	}

	public static bool IsFriendTeamType(BattleTeamType _1)
	{
		return IsFriendTeamType(_1, GetHostTeamType());
	}

	public static bool IsFriendTeamPlayerTeamType(BattleTeamType _1)
	{
		if (IsFriendTeamType(_1, GetHostTeamType()))
		{
			return !IsNpcTeamType(_1);
		}
		return false;
	}

	public static bool IsFriendTeamNpcTeamType(BattleTeamType _1)
	{
		if (IsFriendTeamType(_1, GetHostTeamType()))
		{
			return IsNpcTeamType(_1);
		}
		return false;
	}

	public static bool IsEnemyTeamPlayerTeamType(BattleTeamType _1)
	{
		if (!IsFriendTeamType(_1, GetHostTeamType()))
		{
			return !IsNpcTeamType(_1);
		}
		return false;
	}

	public static bool IsEnemyTeamNpcTeamType(BattleTeamType _1)
	{
		if (!IsFriendTeamType(_1, GetHostTeamType()))
		{
			return IsNpcTeamType(_1);
		}
		return false;
	}

	public static bool IsFriendTeamType(BattleTeamType _1, BattleTeamType _1)
	{
		if (AnalizeTeamType(_1, out var _2, out var _) && AnalizeTeamType(_1, out var _4, out var _))
		{
			return _2 == _4;
		}
		return false;
	}

	public static bool IsNpcActorId(int _1)
	{
		return IsNpcTeamType(GetActorTeamType(_1));
	}

	public static bool IsFriendTeamActorId(int _1)
	{
		return IsFriendTeamType(GetActorTeamType(_1), GetHostTeamType());
	}

	public static bool IsFriendTeamPlayerActorId(int _1)
	{
		if (IsFriendTeamType(GetActorTeamType(_1), GetHostTeamType()))
		{
			return !IsNpcActorId(_1);
		}
		return false;
	}

	public static bool IsFriendTeamNpcActorId(int _1)
	{
		if (IsFriendTeamType(GetActorTeamType(_1), GetHostTeamType()))
		{
			return IsNpcActorId(_1);
		}
		return false;
	}

	public static bool IsEnemyTeamPlayerActorId(int _1)
	{
		if (!IsFriendTeamType(GetActorTeamType(_1), GetHostTeamType()))
		{
			return !IsNpcActorId(_1);
		}
		return false;
	}

	public static bool IsEnemyTeamNpcActorId(int _1)
	{
		if (!IsFriendTeamType(GetActorTeamType(_1), GetHostTeamType()))
		{
			return IsNpcActorId(_1);
		}
		return false;
	}

	public static bool IsFriendTeamActorId(int _1, int _1)
	{
		BattleTeamType actorTeamType = GetActorTeamType(_1);
		BattleTeamType actorTeamType2 = GetActorTeamType(_1);
		if (AnalizeTeamType(actorTeamType, out var _2, out var _) && AnalizeTeamType(actorTeamType2, out var _4, out var _))
		{
			return _2 == _4;
		}
		return false;
	}

	public static BattleTeamType GetActorTeamType(int _1)
	{
		return BattleActorInfoManager.Instance.GetActor(_1)?.TeamType ?? BattleTeamType.Invalid;
	}

	private static bool AnalizeTeamType(BattleTeamType _1, out BattleTeamType _1, out bool _1)
	{
		_1 = IsNpcTeamType(_1);
		_1 = _1;
		switch (_1)
		{
		case BattleTeamType.TeamA:
		case BattleTeamType.TeamANpc:
			_1 = BattleTeamType.TeamA;
			return true;
		case BattleTeamType.TeamB:
		case BattleTeamType.TeamBNpc:
			_1 = BattleTeamType.TeamB;
			return true;
		case BattleTeamType.TeamC:
		case BattleTeamType.TeamCNpc:
			_1 = BattleTeamType.TeamC;
			return true;
		default:
			return false;
		}
	}

	public static bool IsSameTeam(int _1, int _1)
	{
		if (AnalizeTeamType(GetActorTeamType(_1), out var _2, out var _3) && AnalizeTeamType(GetActorTeamType(_1), out var _4, out _3))
		{
			return _2 == _4;
		}
		return false;
	}

	public static bool IsTeamCamp(BattleTeamType _1, BattleCamp _1)
	{
		switch (_1)
		{
		case BattleCamp.Attack:
			if (_1 == BattleTeamType.TeamA || _1 == BattleTeamType.TeamANpc)
			{
				return true;
			}
			break;
		case BattleCamp.Defend:
			if (_1 == BattleTeamType.TeamB || _1 == BattleTeamType.TeamBNpc)
			{
				return true;
			}
			break;
		case BattleCamp.Neutral:
			if (_1 == BattleTeamType.TeamC || _1 == BattleTeamType.TeamCNpc)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public static bool IsHostCamp(int _1)
	{
		if (!IsHostTeamActorId(_1))
		{
			return IsFriendTeamActorId(_1);
		}
		return true;
	}

	public static List<int> GetFormulationListOfActorTeam(BattleActorInfo _1)
	{
		if (_1 == null || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return _1.BattleActor._0024Ej();
	}
}
