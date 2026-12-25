using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;

public class ControllerUtility
{
	public static ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static bool HasControllerPermission(ControllerId p1)
	{
		if (!CheckIsActiveTeam(p1))
		{
			return false;
		}
		return CheckPermission(p1);
	}

	public static bool HasControllerPermission(SceneActorBase p1)
	{
		ControllerId controllerId = p1.BattleActorInfo.ControllerId;
		if (!CheckIsActiveTeam(controllerId))
		{
			return false;
		}
		if (!CheckPermission(controllerId))
		{
			return CheckPlayerCanControlNPCByGM(p1.BattleActorInfo.BattleActor._0024cGC());
		}
		return true;
	}

	public static bool HasControllerPermission(BattleActorInfo p1)
	{
		ControllerId controllerId = p1.ControllerId;
		if (!CheckIsActiveTeam(controllerId))
		{
			return false;
		}
		if (!CheckPermission(controllerId))
		{
			return CheckPlayerCanControlNPCByGM(p1.BattleActor._0024cGC());
		}
		return true;
	}

	public static bool HasControllerPermission(BattleTeamBase p1)
	{
		if (p1 == null)
		{
			return false;
		}
		ControllerId p2 = p1._0024CiA();
		if (!CheckIsActiveTeam(p2))
		{
			return false;
		}
		if (!CheckPermission(p2))
		{
			return CheckPlayerCanControlNPCByGM(p1);
		}
		return true;
	}

	private static bool CheckIsActiveTeam(ControllerId p1)
	{
		return true;
	}

	private static bool CheckPlayerCanControlNPCByGM(BattleTeamBase p1)
	{
		return p1._0024biA();
	}

	private static bool CheckPermission(ControllerId p1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_GMTest || BattleStaticVar.IsSouShenPVPTest)
		{
			return true;
		}
		return PlayerContext.GamePlayer._0024NKd(p1);
	}
}
