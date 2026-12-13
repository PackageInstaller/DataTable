using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;

namespace BlackJack.ProjectU.Utility;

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
		return CheckPermission(controllerId);
	}

	public static bool HasControllerPermission(BattleActorInfo _1)
	{
		ControllerId controllerId = _1.ControllerId;
		if (!CheckIsActiveTeam(controllerId))
		{
			return false;
		}
		return CheckPermission(controllerId);
	}

	public static bool HasControllerPermission(BattleTeamBase _1)
	{
		ControllerId controllerId = _1._0024oHA();
		if (!CheckIsActiveTeam(controllerId))
		{
			return false;
		}
		return CheckPermission(controllerId);
	}

	private static bool CheckIsActiveTeam(ControllerId _1)
	{
		if (BattleStaticVar.activeTeam == null)
		{
			return false;
		}
		return BattleStaticVar.activeTeam._0024oHA() == _1;
	}

	private static bool CheckPermission(ControllerId _1)
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_GMTest || BattleStaticVar.IsSouShenPVPTest)
		{
			return true;
		}
		return PlayerContext.GamePlayer._0024LJd(_1);
	}
}
