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

	public static TimeSpan GetLeftOpenTime(ConfigDataUnrealSeaInfo _1)
	{
		if (_1.DaysSinceFuncOpen == 0)
		{
			return TimeSpan.Zero;
		}
		DateTime dateTime = GetSnakeActivityInfo()._0024RIe();
		DateTime dateTime2 = GameStaticVar.gamePlayer._0024NTd();
		DateTime dateTime3 = dateTime.AddDays(_1.DaysSinceFuncOpen);
		DateTime dateTime4 = GameStaticVar.gamePlayer._0024DID(dateTime3);
		if (dateTime2 < dateTime4)
		{
			return dateTime4 - dateTime2;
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
		int  = 0;
		if (GameStaticVar.gamePlayer._0024PzD(snakeActivityInfo._0024pIe(), ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_GreenSnakeSpeicalNode2), out ))
		{
			result = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Qingshe_ABS/Scene_Qingshe2_Graphic_Prefab.prefab";
		}
		else if (GameStaticVar.gamePlayer._0024PzD(snakeActivityInfo._0024pIe(), ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_GreenSnakeSpeicalNode1), out ))
		{
			result = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Qingshe_ABS/Scene_Qingshe1_Graphic_Prefab.prefab";
		}
		return result;
	}

	public static bool IsActivityOpen(bool _1 = false)
	{
		ILBOperationalActivityBase snakeActivityInfo = GetSnakeActivityInfo();
		if (snakeActivityInfo == null)
		{
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GreenSnake, _1))
		{
			return false;
		}
		if (!snakeActivityInfo._0024tIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static bool IsSectionNodeHasRepeat(ConfigDataUnrealSeaInfo _1)
	{
		if (_1.BattleSectionId == 0)
		{
			return false;
		}
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId);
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

	public static void GetBattleLevelList(ConfigDataUnrealSeaBattleSectionInfo _1, List<ConfigDataUnrealSeaLevelInfo> _1)
	{
		_1.Clear();
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(_1.StartLevel);
		int num = 0;
		while (configDataUnrealSeaLevelInfo != null && num < 100)
		{
			_1.Add(configDataUnrealSeaLevelInfo);
			configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
			num++;
		}
	}

	public static bool IsActivityEnd(bool _1 = false)
	{
		ILBOperationalActivityBase snakeActivityInfo = GetSnakeActivityInfo();
		if (snakeActivityInfo == null)
		{
			return true;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_GreenSnake, _1))
		{
			return true;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (!snakeActivityInfo._0024VIe(currServerTime) || snakeActivityInfo._0024UIe(currServerTime))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			return true;
		}
		return false;
	}

	public static void GetConfList(ref ConfigDataUnrealSeaSetting _1, List<ConfigDataUnrealSeaInfo> _1)
	{
		ILBOperationalActivityBase snakeActivityInfo = GetSnakeActivityInfo();
		if (snakeActivityInfo == null || !ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(snakeActivityInfo._0024pIe(), out _1))
		{
			return;
		}
		int startID = _1.StartID;
		int endID = _1.EndID;
		for (int i = startID; i <= endID; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i);
			if (configDataUnrealSeaInfo != null)
			{
				_1.Add(configDataUnrealSeaInfo);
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
		ConfigDataUnrealSeaSetting  = null;
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		GetConfList(ref , list);
		int _2 = 0;
		foreach (ConfigDataUnrealSeaInfo item in list)
		{
			if (item.DaysSinceFuncOpen > 0)
			{
				bool flag = GameStaticVar.gamePlayer._0024PzD(GetSnakeActivityInfo()._0024pIe(), item.ID, out _2);
				if (!GameStaticVar.gamePlayer._0024OzD(item.ID) & flag)
				{
					Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_GREENSNAKE), 1);
					return;
				}
			}
		}
		Singleton<RedPointSystem>.Instance._0024ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_GREENSNAKE), 0);
	}

	public static bool IsEffectActivityOpen()
	{
		int  = 0;
		ILBOperationalActivityBase snakeActivityInfo = GetSnakeActivityInfo();
		if (snakeActivityInfo == null)
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_GreenSnake, 1407, out );
		if (GameStaticVar.gamePlayer._0024PzD(snakeActivityInfo._0024pIe(), 1407, out var _) && snakeActivityInfo._0024pIe() != 0 &&  != snakeActivityInfo._0024pIe())
		{
			GameStaticVar.gamePlayer._0024aZd(GameFunctionType.GameFunctionType_GreenSnake);
			GameStaticVar.gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_GreenSnake, 0, snakeActivityInfo._0024pIe());
			return true;
		}
		return false;
	}
}
