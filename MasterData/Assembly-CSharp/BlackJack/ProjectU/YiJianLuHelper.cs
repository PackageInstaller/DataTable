using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU;

public static class YiJianLuHelper
{
	private static int s_activityRedPointIndex = 1;

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[YiJianLuHelper] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuHelper] {p1}");
		}
	}

	public static bool CheckOpen(bool p1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_YiJianLu, p1))
		{
			Log("CheckFunctionGMTClose 'ClientFuncEntry_YiJianLu' is close");
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_YiJianLu, p1))
		{
			Log("CheckFunctionOpen 'GameFunctionType_YiJianLu' is not open");
			return false;
		}
		return true;
	}

	public static List<ConfigDataSwordCompetitionChapterInfo> GetDisplayChapterInfos()
	{
		return (from p1 in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo().Values
			where p1.IsOpened
			orderby p1.ID
			select p1).ToList();
	}

	public static List<ConfigDataSwordCompetitionCharacterInfo> GetDisplayCharacterInfos()
	{
		return (from p1 in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionCharacterInfo().Values
			orderby p1.ID
			where p1.UnlockPointIds == 0 || IsLevelUnlock(p1.UnlockPointIds)
			select p1).ToList();
	}

	public static bool IsChapterUnlock(ConfigDataSwordCompetitionChapterInfo p1)
	{
		int p2 = ((p1 == null) ? 12401 : 12402);
		if (p1 == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024sCe(p1.ID, out p2);
	}

	public static bool IsChapterUnlock(int p1)
	{
		int p2 = int.MinValue;
		return GameStaticVar.gamePlayer._0024sCe(p1, out p2);
	}

	public static bool IsChapterCompleted(ConfigDataSwordCompetitionChapterInfo p1)
	{
		return p1?.SwordCompetitionPointIds.All((int p2) => IsLevelCompleted(p2)) ?? false;
	}

	public static bool IsChapterCompleted(int p1)
	{
		return IsChapterCompleted(ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(p1));
	}

	public static bool IsLevelUnlock(ConfigDataSwordCompetitionPointInfo p1)
	{
		int p2 = ((p1 == null) ? 12400 : int.MinValue);
		if (p1 == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024RCe(p1.ID, out p2);
	}

	public static bool IsLevelUnlock(int p1)
	{
		int p2 = int.MinValue;
		return GameStaticVar.gamePlayer._0024RCe(p1, out p2);
	}

	public static bool IsLevelCompleted(ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1 != null)
		{
			return IsLevelCompleted(p1.ID);
		}
		return false;
	}

	public static bool IsLevelCompleted(int p1)
	{
		return GameStaticVar.gamePlayer._0024SCe(p1);
	}

	public static bool HasYiJianLuBookAchievementRedPoint()
	{
		foreach (ConfigDataSwordCompetitionCharacterInfo displayCharacterInfo in GetDisplayCharacterInfos())
		{
			if (displayCharacterInfo.SwordAchievements.IsNullOrEmpty())
			{
				continue;
			}
			foreach (int swordAchievement in displayCharacterInfo.SwordAchievements)
			{
				ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(swordAchievement);
				if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
				{
					return true;
				}
			}
		}
		return false;
	}

	public static List<ConfigDataSwordCompetitionPointInfo> GetLevelInfos(this ConfigDataSwordCompetitionChapterInfo p1)
	{
		List<ConfigDataSwordCompetitionPointInfo> list = new List<ConfigDataSwordCompetitionPointInfo>();
		if (p1 != null)
		{
			foreach (int swordCompetitionPointId in p1.SwordCompetitionPointIds)
			{
				ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(swordCompetitionPointId);
				if (configDataSwordCompetitionPointInfo != null)
				{
					list.Add(configDataSwordCompetitionPointInfo);
				}
			}
		}
		return list;
	}

	public static int GetNodeLocation(this ConfigDataSwordCompetitionPointInfo p1)
	{
		int result = -1;
		if (p1.NameNums.IsIndexValid(0))
		{
			result = p1.NameNums.get_Item(0);
		}
		return result;
	}

	public static int GetNodeGroup(this ConfigDataSwordCompetitionPointInfo p1)
	{
		int result = -1;
		if (p1.NameNums.IsIndexValid(1))
		{
			result = p1.NameNums.get_Item(1);
		}
		return result;
	}

	public static YiJianLuLevelNodeViewType GetNodeViewType(this ConfigDataSwordCompetitionPointInfo p1)
	{
		YiJianLuLevelNodeViewType result = YiJianLuLevelNodeViewType.None;
		try
		{
			result = (YiJianLuLevelNodeViewType)Enum.Parse(typeof(YiJianLuLevelNodeViewType), p1.PointState, ignoreCase: true);
		}
		catch (Exception)
		{
			Debug.LogErrorFormat("Unknown enum YiJianLuLevelNodeViewType '{0}', parse failed!", p1.PointState);
		}
		return result;
	}

	public static ConfigDataDialogueInfo GetDialogInfo(this ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1.DialogPointId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataDialogueInfo(p1.DialogPointId);
	}

	public static ConfigDataDialogueInfo GetBeforeBattleDialogInfo(this ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1.DialogBeforeId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataDialogueInfo(p1.DialogBeforeId);
	}

	public static ConfigDataDialogueInfo GetAfterBattleDialogInfo(this ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1.DialogAfterId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataDialogueInfo(p1.DialogAfterId);
	}

	public static ConfigDataCutInVideo GetBeforeBattleVideoInfo(this ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1.LoadInVideoId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCutInVideo(p1.LoadInVideoId);
	}

	public static ConfigDataCutInVideo GetAfterBattleVideoInfo(this ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1.LoadOutVideoId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCutInVideo(p1.LoadOutVideoId);
	}

	public static bool HasLeftConnectorFlag(YiJianLuLevelNodeConnectorDir p1)
	{
		return (p1 & YiJianLuLevelNodeConnectorDir.Left) == YiJianLuLevelNodeConnectorDir.Left;
	}

	public static bool HasRightConnectorFlag(YiJianLuLevelNodeConnectorDir p1)
	{
		return (p1 & YiJianLuLevelNodeConnectorDir.Right) == YiJianLuLevelNodeConnectorDir.Right;
	}

	public static bool HasBottomConnectorFlag(YiJianLuLevelNodeConnectorDir p1)
	{
		return (p1 & YiJianLuLevelNodeConnectorDir.Bottom) == YiJianLuLevelNodeConnectorDir.Bottom;
	}

	public static string GetLocName(this ConfigDataSwordCompetitionChapterInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.NameStrKey);
		}
		return string.Empty;
	}

	public static string GetLocDesc(this ConfigDataSwordCompetitionChapterInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.DescStrKey);
		}
		return string.Empty;
	}

	public static string GetLocName(this ConfigDataSwordCompetitionPointInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.NameStrKey);
		}
		return string.Empty;
	}

	public static string GetLocName(this ConfigDataSwordCompetitionCharacterInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.NameStrKey);
		}
		return string.Empty;
	}

	public static string GetLocDesc(this ConfigDataSwordCompetitionCharacterInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.CharacterTextStrKey);
		}
		return string.Empty;
	}

	public static bool HasNewChapter()
	{
		foreach (ConfigDataSwordCompetitionChapterInfo value in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo().Values)
		{
			if (IsNewChapter(value.ID))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasYongBing()
	{
		foreach (ConfigDataSwordCompetitionBattleInfo value in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionBattleInfo().Values)
		{
			if (RiftYongBingPanelUITask.HasYongBingPool(value.BattleSceneId))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsNewChapter(int p1)
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(p1);
		if (configDataSwordCompetitionChapterInfo == null)
		{
			return false;
		}
		ILBOperationalActivityBase chapterActivity = GetChapterActivity(p1);
		if (!configDataSwordCompetitionChapterInfo.NewChapter)
		{
			return chapterActivity?._0024kke(GameStaticVar.playerContext.GetCurrServerTime()) ?? false;
		}
		return true;
	}

	public static ILBOperationalActivityBase GetChapterActivity(int p1)
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(p1);
		if (configDataSwordCompetitionChapterInfo == null)
		{
			return null;
		}
		return GameStaticVar.gamePlayer._0024XZD(configDataSwordCompetitionChapterInfo.ActivityID);
	}

	public static int GetStoreId(int p1)
	{
		ILBOperationalActivityBase chapterActivity = GetChapterActivity(p1);
		if (chapterActivity == null || !chapterActivity._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return 0;
		}
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(chapterActivity._0024eke());
		if (!recycleStoreInstanceId.HasValue)
		{
			return 0;
		}
		return recycleStoreInstanceId.Value;
	}

	public static float GetProcess()
	{
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataSwordCompetitionChapterInfo value in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo().Values)
		{
			foreach (int swordCompetitionPointId in value.SwordCompetitionPointIds)
			{
				num++;
				if (GameStaticVar.gamePlayer._0024SCe(swordCompetitionPointId))
				{
					num2++;
				}
			}
		}
		if (num == 0)
		{
			return 1f;
		}
		return (float)num2 * 1f / (float)num;
	}

	public static bool IsActivityCheck(int p1)
	{
		if (p1 == 0)
		{
			return true;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return true;
		}
		int p2 = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_YiJianLu, s_activityRedPointIndex, out p2);
		return p2 == p1;
	}

	public static void CheckActivity(int p1)
	{
		if (p1 != 0)
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_YiJianLu, s_activityRedPointIndex);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_YiJianLu, s_activityRedPointIndex, p1);
		}
	}
}
