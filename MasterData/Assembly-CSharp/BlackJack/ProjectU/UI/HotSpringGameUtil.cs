using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;

namespace BlackJack.ProjectU.UI;

public class HotSpringGameUtil
{
	public static void UpdateRedPoint(bool _1 = false)
	{
		if (GameStaticVar.gamePlayer._0024BxD() == null)
		{
			Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame, 0);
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
				if (GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_HotSpring, key, out var _2))
				{
					if (_1 && _2 > 0)
					{
						GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_HotSpring, key);
						GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_HotSpring, key, 0);
					}
				}
				else if (festivalInfo._0024gde() >= item.Value.SpringFestivalLevel)
				{
					GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_HotSpring, key, 1);
				}
				GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_HotSpring, key, out _2);
				num += _2;
			}
		}
		num += Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame_FeelingReward);
		num += Singleton<RedPointSystem>.Instance._0024Mpb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame_Achievement);
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame, num);
	}

	private static void UpdateFeelingRewardRedMark()
	{
		int num = 0;
		foreach (ConfigDataHotSpringRoleInfo value in ConfigDataLoader.Instance.GetAllConfigDataHotSpringRoleInfo().Values)
		{
			for (int i = 0; i < value.FeelingRewards.Count; i++)
			{
				if (GameStaticVar.gamePlayer._0024DxD(value.ID, i, out var _))
				{
					num++;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame_FeelingReward, num);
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
		Singleton<RedPointSystem>.Instance._0024npb(RedPointSystem.E_UIList.E_MAIN_HotSpringGame_Achievement, num);
	}

	private static bool HasUnCompleteMission(MissionType _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		foreach (ILBGamePlayerProcessingMissionBase item in gamePlayer._0024TRD(_1))
		{
			if (!gamePlayer._0024ZRD(item._0024FBe().ID))
			{
				return true;
			}
		}
		return false;
	}

	public static int HardestLevelIdCanPlay()
	{
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = GameStaticVar.gamePlayer._0024BxD();
		if (configDataHotSpringGameInfo == null)
		{
			Debug.LogError("没有找到当前活动对应的游戏配置数据");
			return 0;
		}
		for (int num = configDataHotSpringGameInfo.LevelList.Count - 1; num >= 0; num--)
		{
			if (GameStaticVar.gamePlayer._0024cxD(configDataHotSpringGameInfo.LevelList.get_Item(num), out var _))
			{
				return configDataHotSpringGameInfo.LevelList.get_Item(num);
			}
		}
		Debug.LogError($"没有找到可玩关卡,gameinfoId:{configDataHotSpringGameInfo.ID}");
		return 0;
	}
}
