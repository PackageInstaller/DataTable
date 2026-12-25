using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class XuanYuanSwordMainUtil
{
	private static ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public static bool RefreshRedPoint()
	{
		if (!IsXuanYuanSwordOpen())
		{
			return false;
		}
		bool flag = false;
		int dayOfYear = PlayerContext.GetCurrServerTime().DayOfYear;
		int p = 0;
		PlayerContext.GamePlayer._0024BAD(GameFunctionType.GameFunctionType_ClimbTower, 0, out p);
		if (p != dayOfYear)
		{
			flag = true;
		}
		bool flag2 = StrangeMazeUtil.HasExchangeNewGood(GetActivityId());
		Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_ClimbTowerMain_Store), flag2 ? 1 : 0);
		bool flag3 = CommonActivityAchievementUITask.HasReadPoint(MissionType.MissionType_ClimbTower);
		Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_ClimbTowerMain_Achievement), flag3 ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_ClimbTowerMain), (flag | flag2 | flag3) ? 1 : 0);
		return flag | flag2 | flag3;
	}

	public static bool IsXuanYuanSwordOpen()
	{
		bool result = true;
		if (!PlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_ClimbTower, out var _))
		{
			result = false;
		}
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null || !activityInfo._0024kke(PlayerContext.GetCurrServerTime()))
		{
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_XuanYuanSwordTalentTree, p2: false))
		{
			result = false;
		}
		return result;
	}

	public static bool IsClimbingTower(int p1)
	{
		return PlayerContext.GamePlayer._0024GpD(p1) != null;
	}

	public static ConfigDataClimbTowerGameInfo GetCurClimbTowerGameInfo()
	{
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (activityInfo == null)
		{
			return null;
		}
		ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(activityInfo._0024Fke().OperationalActivityParms.get_Item(0).P1);
		if (configDataClimbTowerActivityInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(configDataClimbTowerActivityInfo.TowerID.get_Item(0));
	}

	public static int GetActivityId()
	{
		return GetActivityInfo()?._0024eke() ?? 0;
	}

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		return PlayerContext.GamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_ClimbTower, (ILBOperationalActivityBase p1) => p1._0024kke(PlayerContext.GetCurrServerTime()));
	}

	public static List<int> GetEndingIdList(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1).UnlockInterfaceEventIds;
	}
}
