using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameUtil
{
	public static void UpdateRedPoint(bool p1 = false)
	{
		if (GameStaticVar.gamePlayer._0024vde() == null)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame, 0);
			return;
		}
		UpdateFeelingRewardRedMark();
		UpdateAchievementRedMark();
		int num = 0;
		ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
		if (festivalInfo != null)
		{
			foreach (KeyValuePair<int, ConfigDataHotSpringLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHotSpringLevelInfo())
			{
				int key = item.Key;
				if (GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_HotSpring, key, out var p2))
				{
					if (p1 && p2 > 0)
					{
						GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_HotSpring, key);
						GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_HotSpring, key, 0);
					}
				}
				else if (festivalInfo._0024hKe() >= item.Value.SpringFestivalLevel)
				{
					GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_HotSpring, key, 1);
				}
				GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_HotSpring, key, out p2);
				num += p2;
			}
		}
		num += Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame_FeelingReward);
		num += Singleton<RedPointSystem>.Instance._0024XPb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame_Achievement);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame, num);
	}

	private static void UpdateFeelingRewardRedMark()
	{
		int num = 0;
		foreach (ConfigDataHotSpringRoleInfo value in ConfigDataLoader.Instance.GetAllConfigDataHotSpringRoleInfo().Values)
		{
			for (int i = 0; i < value.FeelingRewards.Count; i++)
			{
				if (GameStaticVar.gamePlayer._0024xde(value.ID, i, out var _))
				{
					num++;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame_FeelingReward, num);
	}

	private static void UpdateAchievementRedMark()
	{
		int num = 0;
		if (CommonActivityAchievementUITask.HasReadPoint(MissionType.MissionType_HotSpringDaily))
		{
			num++;
		}
		if (CommonActivityAchievementUITask.HasReadPoint(MissionType.MissionType_HotSpring))
		{
			num++;
		}
		if (HasUnCompleteMission(MissionType.MissionType_HotSpringDaily))
		{
			num++;
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame_Achievement, num);
	}

	private static bool HasUnCompleteMission(MissionType p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		foreach (ILBGamePlayerProcessingMissionBase item in gamePlayer._0024nyD(p1))
		{
			if (!gamePlayer._0024tyD(item._0024Gje().ID))
			{
				return true;
			}
		}
		return false;
	}

	public static int HardestLevelIdCanPlay()
	{
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = GameStaticVar.gamePlayer._0024vde();
		if (configDataHotSpringGameInfo == null)
		{
			Debug.LogError("没有找到当前活动对应的游戏配置数据");
			return 0;
		}
		for (int num = configDataHotSpringGameInfo.LevelList.Count - 1; num >= 0; num--)
		{
			if (GameStaticVar.gamePlayer._0024Vde(configDataHotSpringGameInfo.LevelList.get_Item(num), out var _))
			{
				return configDataHotSpringGameInfo.LevelList.get_Item(num);
			}
		}
		Debug.LogError($"没有找到可玩关卡,gameinfoId:{configDataHotSpringGameInfo.ID}");
		return 0;
	}
}
