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

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[YiJianLuHelper] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[YiJianLuHelper] {_1}");
		}
	}

	public static bool CheckOpen(bool _1)
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_YiJianLu, _1))
		{
			Log("CheckFunctionGMTClose 'ClientFuncEntry_YiJianLu' is close");
			return false;
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_YiJianLu, _1))
		{
			Log("CheckFunctionOpen 'GameFunctionType_YiJianLu' is not open");
			return false;
		}
		return true;
	}

	public static List<ConfigDataSwordCompetitionChapterInfo> GetDisplayChapterInfos()
	{
		return (from configDataSwordCompetitionChapterInfo in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo().Values
			where configDataSwordCompetitionChapterInfo.IsOpened
			orderby configDataSwordCompetitionChapterInfo.ID
			select configDataSwordCompetitionChapterInfo).ToList();
	}

	public static List<ConfigDataSwordCompetitionCharacterInfo> GetDisplayCharacterInfos()
	{
		return (from configDataSwordCompetitionCharacterInfo in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionCharacterInfo().Values
			orderby configDataSwordCompetitionCharacterInfo.ID
			where configDataSwordCompetitionCharacterInfo.UnlockPointIds == 0 || IsLevelUnlock(configDataSwordCompetitionCharacterInfo.UnlockPointIds)
			select configDataSwordCompetitionCharacterInfo).ToList();
	}

	public static bool IsChapterUnlock(ConfigDataSwordCompetitionChapterInfo _1)
	{
		int _2 = ((_1 == null) ? 12401 : 12402);
		if (_1 == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024YwD(_1.ID, out _2);
	}

	public static bool IsChapterUnlock(int _1)
	{
		int _2 = int.MinValue;
		return GameStaticVar.gamePlayer._0024YwD(_1, out _2);
	}

	public static bool IsChapterCompleted(ConfigDataSwordCompetitionChapterInfo _1)
	{
		return _1?.SwordCompetitionPointIds.All((int num) => IsLevelCompleted(num)) ?? false;
	}

	public static bool IsChapterCompleted(int _1)
	{
		return IsChapterCompleted(ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(_1));
	}

	public static bool IsLevelUnlock(ConfigDataSwordCompetitionPointInfo _1)
	{
		int _2 = ((_1 == null) ? 12400 : int.MinValue);
		if (_1 == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024ywD(_1.ID, out _2);
	}

	public static bool IsLevelUnlock(int _1)
	{
		int _2 = int.MinValue;
		return GameStaticVar.gamePlayer._0024ywD(_1, out _2);
	}

	public static bool IsLevelCompleted(ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1 != null)
		{
			return IsLevelCompleted(_1.ID);
		}
		return false;
	}

	public static bool IsLevelCompleted(int _1)
	{
		return GameStaticVar.gamePlayer._0024zwD(_1);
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
				ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024URD(swordAchievement);
				if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024hBe())
				{
					return true;
				}
			}
		}
		return false;
	}

	public static List<ConfigDataSwordCompetitionPointInfo> GetLevelInfos(this ConfigDataSwordCompetitionChapterInfo _1)
	{
		List<ConfigDataSwordCompetitionPointInfo> list = new List<ConfigDataSwordCompetitionPointInfo>();
		if (_1 != null)
		{
			foreach (int swordCompetitionPointId in _1.SwordCompetitionPointIds)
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

	public static int GetNodeLocation(this ConfigDataSwordCompetitionPointInfo _1)
	{
		int result = -1;
		if (_1.NameNums.IsIndexValid(0))
		{
			result = _1.NameNums.get_Item(0);
		}
		return result;
	}

	public static int GetNodeGroup(this ConfigDataSwordCompetitionPointInfo _1)
	{
		int result = -1;
		if (_1.NameNums.IsIndexValid(1))
		{
			result = _1.NameNums.get_Item(1);
		}
		return result;
	}

	public static YiJianLuLevelNodeViewType GetNodeViewType(this ConfigDataSwordCompetitionPointInfo _1)
	{
		YiJianLuLevelNodeViewType result = YiJianLuLevelNodeViewType.None;
		try
		{
			result = (YiJianLuLevelNodeViewType)Enum.Parse(typeof(YiJianLuLevelNodeViewType), _1.PointState, ignoreCase: true);
		}
		catch (Exception)
		{
			Debug.LogErrorFormat("Unknown enum YiJianLuLevelNodeViewType '{0}', parse failed!", _1.PointState);
		}
		return result;
	}

	public static ConfigDataDialogueInfo GetDialogInfo(this ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1.DialogPointId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1.DialogPointId);
	}

	public static ConfigDataDialogueInfo GetBeforeBattleDialogInfo(this ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1.DialogBeforeId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1.DialogBeforeId);
	}

	public static ConfigDataDialogueInfo GetAfterBattleDialogInfo(this ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1.DialogAfterId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataDialogueInfo(_1.DialogAfterId);
	}

	public static ConfigDataCutInVideo GetBeforeBattleVideoInfo(this ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1.LoadInVideoId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCutInVideo(_1.LoadInVideoId);
	}

	public static ConfigDataCutInVideo GetAfterBattleVideoInfo(this ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1.LoadOutVideoId <= 0)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataCutInVideo(_1.LoadOutVideoId);
	}

	public static bool HasLeftConnectorFlag(YiJianLuLevelNodeConnectorDir _1)
	{
		return (_1 & YiJianLuLevelNodeConnectorDir.Left) == YiJianLuLevelNodeConnectorDir.Left;
	}

	public static bool HasRightConnectorFlag(YiJianLuLevelNodeConnectorDir _1)
	{
		return (_1 & YiJianLuLevelNodeConnectorDir.Right) == YiJianLuLevelNodeConnectorDir.Right;
	}

	public static bool HasBottomConnectorFlag(YiJianLuLevelNodeConnectorDir _1)
	{
		return (_1 & YiJianLuLevelNodeConnectorDir.Bottom) == YiJianLuLevelNodeConnectorDir.Bottom;
	}

	public static string GetLocName(this ConfigDataSwordCompetitionChapterInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.NameStrKey);
		}
		return string.Empty;
	}

	public static string GetLocDesc(this ConfigDataSwordCompetitionChapterInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.DescStrKey);
		}
		return string.Empty;
	}

	public static string GetLocName(this ConfigDataSwordCompetitionPointInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.NameStrKey);
		}
		return string.Empty;
	}

	public static string GetLocName(this ConfigDataSwordCompetitionCharacterInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.NameStrKey);
		}
		return string.Empty;
	}

	public static string GetLocDesc(this ConfigDataSwordCompetitionCharacterInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.CharacterTextStrKey);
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

	public static bool IsNewChapter(int _1)
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(_1);
		if (configDataSwordCompetitionChapterInfo == null)
		{
			return false;
		}
		ILBOperationalActivityBase chapterActivity = GetChapterActivity(_1);
		if (!configDataSwordCompetitionChapterInfo.NewChapter)
		{
			return chapterActivity?._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()) ?? false;
		}
		return true;
	}

	public static ILBOperationalActivityBase GetChapterActivity(int _1)
	{
		ConfigDataSwordCompetitionChapterInfo configDataSwordCompetitionChapterInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionChapterInfo(_1);
		if (configDataSwordCompetitionChapterInfo == null)
		{
			return null;
		}
		return GameStaticVar.gamePlayer._0024eTD(configDataSwordCompetitionChapterInfo.ActivityID);
	}

	public static int GetStoreId(int _1)
	{
		ILBOperationalActivityBase chapterActivity = GetChapterActivity(_1);
		if (chapterActivity == null || !chapterActivity._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return 0;
		}
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(chapterActivity._0024dCe());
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
				if (GameStaticVar.gamePlayer._0024zwD(swordCompetitionPointId))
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

	public static bool IsActivityCheck(int _1)
	{
		if (_1 == 0)
		{
			return true;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024eTD(_1);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024jCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return true;
		}
		int _2 = 0;
		GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_YiJianLu, s_activityRedPointIndex, out _2);
		return _2 == _1;
	}

	public static void CheckActivity(int _1)
	{
		if (_1 != 0)
		{
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_YiJianLu, s_activityRedPointIndex);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_YiJianLu, s_activityRedPointIndex, _1);
		}
	}
}
