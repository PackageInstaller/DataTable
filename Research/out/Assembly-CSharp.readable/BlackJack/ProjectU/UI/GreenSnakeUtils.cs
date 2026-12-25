using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class GreenSnakeUtils
{
	public const string m_snakeBgSpine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Baisheillation_ABS/Baisheillation_post_Graphic_Prefab.prefab";

	public const string m_snakeFontSpine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Baisheillation_ABS/Baisheillation_front_Graphic_Prefab.prefab";

	public const string m_snakeChgSpine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Baisheillation_ABS/Baisheillation_Transition_Graphic_Prefab.prefab";

	public const string m_entryBg1Spine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Qingshe_ABS/Scene_Qingshe1_Graphic_Prefab.prefab";

	public const string m_entryBg2Spine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Qingshe_ABS/Scene_Qingshe2_Graphic_Prefab.prefab";

	public const string m_entryBg3Spine = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Qingshe_ABS/Scene_Qingshe3_Graphic_Prefab.prefab";

	public const int m_showEffNode = 1407;

	public static ILBOperationalActivityBase GetSnakeActivityInfo()
	{
		return OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_GreenSnake);
	}

	public static TimeSpan GetLeftOpenTime(ConfigDataUnrealSeaInfo p1)
	{
		if (p1.DaysSinceFuncOpen == 0)
		{
			return TimeSpan.Zero;
		}
		DateTime dateTime = GetSnakeActivityInfo()._0024Gke();
		DateTime dateTime2 = GameStaticVar.gamePlayer._0024PUd();
		DateTime p2 = dateTime.AddDays(p1.DaysSinceFuncOpen);
		DateTime dateTime3 = GameStaticVar.gamePlayer._0024FJD(p2);
		if (dateTime2 < dateTime3)
		{
			return dateTime3 - dateTime2;
		}
		return TimeSpan.Zero;
	}

	public static string GetEntryBgStr()
	{
		string result = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Qingshe_ABS/Scene_Qingshe3_Graphic_Prefab.prefab";
		ILBOperationalActivityBase snakeActivityInfo = GetSnakeActivityInfo();
		if (snakeActivityInfo == null)
		{
			return result;
		}
		int p = 0;
		if (GameStaticVar.gamePlayer._0024Rae(snakeActivityInfo._0024eke(), ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GreenSnakeSpeicalNode2), out p))
		{
			result = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Qingshe_ABS/Scene_Qingshe2_Graphic_Prefab.prefab";
		}
		else if (GameStaticVar.gamePlayer._0024Rae(snakeActivityInfo._0024eke(), ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_GreenSnakeSpeicalNode1), out p))
		{
			result = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Qingshe_ABS/Scene_Qingshe1_Graphic_Prefab.prefab";
		}
		return result;
	}

	public static bool IsActivityOpen(bool p1 = false)
	{
		ILBOperationalActivityBase snakeActivityInfo = GetSnakeActivityInfo();
		if (snakeActivityInfo == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GreenSnake, p1))
		{
			return false;
		}
		if (!snakeActivityInfo._0024ike(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static bool IsSectionNodeHasRepeat(ConfigDataUnrealSeaInfo p1)
	{
		if (p1.BattleSectionId == 0)
		{
			return false;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p1.BattleSectionId);
		List<ConfigDataUnrealSeaLevelInfo> list = new List<ConfigDataUnrealSeaLevelInfo>();
		GetBattleLevelList(configDataUnrealSeaBattleSectionInfo, list);
		foreach (ConfigDataUnrealSeaLevelInfo item in list)
		{
			if (item.LoopStage)
			{
				return true;
			}
		}
		return false;
	}

	public static void GetBattleLevelList(ConfigDataUnrealSeaBattleSectionInfo p1, List<ConfigDataUnrealSeaLevelInfo> p2)
	{
		p2.Clear();
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p1.StartLevel);
		int num = 0;
		while (configDataUnrealSeaLevelInfo != null && num < 100)
		{
			p2.Add(configDataUnrealSeaLevelInfo);
			configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
			num++;
		}
	}

	public static bool IsActivityEnd(bool p1 = false)
	{
		ILBOperationalActivityBase snakeActivityInfo = GetSnakeActivityInfo();
		if (snakeActivityInfo == null)
		{
			return true;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GreenSnake, p1))
		{
			return true;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (!snakeActivityInfo._0024Kke(currServerTime) || snakeActivityInfo._0024Jke(currServerTime))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return true;
		}
		return false;
	}

	public static void GetConfList(ref ConfigDataUnrealSeaSetting p1, List<ConfigDataUnrealSeaInfo> p2)
	{
		ILBOperationalActivityBase snakeActivityInfo = GetSnakeActivityInfo();
		if (snakeActivityInfo == null || !ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(snakeActivityInfo._0024eke(), out p1))
		{
			return;
		}
		int startID = p1.StartID;
		int endID = p1.EndID;
		for (int i = startID; i <= endID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo != null)
			{
				p2.Add(configDataUnrealSeaInfo);
			}
		}
	}

	public static void UpdateRedPoint()
	{
		if (!IsActivityOpen())
		{
			return;
		}
		XianJianChallengeUtils.UpdateChallengeRedPoint();
		ConfigDataUnrealSeaSetting p = null;
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		GetConfList(ref p, list);
		int p2 = 0;
		foreach (ConfigDataUnrealSeaInfo item in list)
		{
			if (item.DaysSinceFuncOpen > 0)
			{
				bool flag = GameStaticVar.gamePlayer._0024Rae(GetSnakeActivityInfo()._0024eke(), item.ID, out p2);
				if (!GameStaticVar.gamePlayer._0024Qae(item.ID) & flag)
				{
					Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_GREENSNAKE), 1);
					return;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024WPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_GREENSNAKE), 0);
	}

	public static bool IsEffectActivityOpen()
	{
		int p = 0;
		ILBOperationalActivityBase snakeActivityInfo = GetSnakeActivityInfo();
		if (snakeActivityInfo == null)
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_GreenSnake, 1407, out p);
		if (GameStaticVar.gamePlayer._0024Rae(snakeActivityInfo._0024eke(), 1407, out var _) && snakeActivityInfo._0024eke() != 0 && p != snakeActivityInfo._0024eke())
		{
			GameStaticVar.gamePlayer._0024cAD(GameFunctionType.GameFunctionType_GreenSnake);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_GreenSnake, 0, snakeActivityInfo._0024eke());
			return true;
		}
		return false;
	}
}
