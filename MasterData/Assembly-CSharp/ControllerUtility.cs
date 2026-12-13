using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;

public class ControllerUtility
{
	public static ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static bool HasControllerPermission(ControllerId _1)
	{
		if (!CheckIsActiveTeam(_1))
		{
			return false;
		}
		return CheckPermission(_1);
	}

	public static bool HasControllerPermission(SceneActorBase _1)
	{
		ControllerId controllerId = _1.BattleActorInfo.ControllerId;
		if (!CheckIsActiveTeam(controllerId))
		{
			return false;
		}
		if (!CheckPermission(controllerId))
		{
			return CheckPlayerCanControlNPCByGM(_1.BattleActorInfo.BattleActor._0024KbC());
		}
		return true;
	}

	public static bool HasControllerPermission(BattleActorInfo _1)
	{
		ControllerId controllerId = _1.ControllerId;
		if (!CheckIsActiveTeam(controllerId))
		{
			return false;
		}
		if (!CheckPermission(controllerId))
		{
			return CheckPlayerCanControlNPCByGM(_1.BattleActor._0024KbC());
		}
		return true;
	}

	public static bool HasControllerPermission(BattleTeamBase _1)
	{
		if (_1 == null)
		{
			return false;
		}
		ControllerId controllerId = _1._0024rHA();
		if (!CheckIsActiveTeam(controllerId))
		{
			return false;
		}
		if (!CheckPermission(controllerId))
		{
			return CheckPlayerCanControlNPCByGM(_1);
		}
		return true;
	}

	private static bool CheckIsActiveTeam(ControllerId _1)
	{
		return true;
	}

	private static bool CheckPlayerCanControlNPCByGM(BattleTeamBase _1)
	{
		return _1._0024PHA();
	}

	private static bool CheckPermission(ControllerId _1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_GMTest || BattleStaticVar.IsSouShenPVPTest)
		{
			return true;
		}
		return PlayerContext.GamePlayer._0024Jfd(_1);
	}
}
