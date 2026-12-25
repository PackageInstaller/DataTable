using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class CampDiaryUtils
{
	private static Dictionary<int, ILBGamePlayerProcessingMissionBase> m_completeMissionsDic = new Dictionary<int, ILBGamePlayerProcessingMissionBase>();

	private static List<ConfigDataOperationInCamp> m_completeleteLst = new List<ConfigDataOperationInCamp>();

	private static List<ConfigDataOperationInCamp> m_unLockleteLst = new List<ConfigDataOperationInCamp>();

	private static IGamePlayer GamePlayer
	{
		get
		{
			if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
			{
				return null;
			}
			return projectUPlayerContext.GamePlayer;
		}
	}

	public static void OnOperationCb(ConfigDataOperationInCamp p1)
	{
		if (!GamePlayer._0024CMD(p1.ID))
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampDiaryTip3);
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(p1.ReCallCurrencyType);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCurrencyInfo.ID);
			string arg = ((configDataItemInfo != null) ? ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey) : "");
			MessageBox.Show(string.Format(format, arg, p1.ReCallCost), () =>
			{
				CheckMoneyOperation(p1);
			}, null);
		}
		else
		{
			CheckMoneyOperation(p1);
		}
	}

	public static void CheckMoneyOperation(ConfigDataOperationInCamp p1)
	{
		if (!(UIManager.Instance.FindUITaskWithName(typeof(CampDiaryUITask).Name) is CampDiaryUITask campDiaryUITask))
		{
			Debug.LogError("in CheckMoneyOperation, get CampDiaryUITask error !");
		}
		else if (!GamePlayer._0024CMD(p1.ID))
		{
			if (UIUtility.IsCurrencyEnough(p1.ReCallCurrencyType, p1.ReCallCost))
			{
				campDiaryUITask.CampDiaryMemoryListUIContrloller_CampDialog(p1);
				return;
			}
			int p2 = (int)Math.Abs(UIUtility.GetCurrencyLeft(p1.ReCallCurrencyType, p1.ReCallCost));
			campDiaryUITask.CampDiaryUIController_ShowItemApproach(ItemType.ItemType_Currency, (int)p1.ReCallCurrencyType, p2);
		}
		else
		{
			campDiaryUITask.CampDiaryMemoryListUIContrloller_CampDialog(p1);
		}
	}

	public static void GetOperationsByCharId(ref List<ConfigDataOperationInCamp> p1, int p2)
	{
		p1.Clear();
		if (p2 <= 0)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_completeleteLst.Clear();
		m_unLockleteLst.Clear();
		Dictionary<int, ConfigDataCharacterRefreshInCamp>.ValueCollection values = ConfigDataLoader.Instance.GetAllConfigDataCharacterRefreshInCamp().Values;
		int p3 = 0;
		foreach (ConfigDataCharacterRefreshInCamp item in values)
		{
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(item.CharacterID.get_Item(0));
			if (configDataCharacterInCamp.CharacterID != p2 || configDataCharacterInCamp.OperationIDs.Count <= 0 || !projectUPlayerContext.GamePlayer._0024cQD(item.AppearCondition, out p3))
			{
				continue;
			}
			for (int i = 0; i < configDataCharacterInCamp.OperationIDs.Count; i++)
			{
				int num = configDataCharacterInCamp.OperationIDs.get_Item(i);
				ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(num);
				if (!projectUPlayerContext.GamePlayer._0024YmD(configDataCharacterInCamp.ID, num, out p3) && configDataOperationInCamp.IsInDiary && projectUPlayerContext.GamePlayer._0024cQD(configDataOperationInCamp.AppearCondition, out p3) && !m_unLockleteLst.Contains(configDataOperationInCamp) && !m_completeleteLst.Contains(configDataOperationInCamp))
				{
					if (!projectUPlayerContext.GamePlayer._0024CMD(num))
					{
						m_unLockleteLst.Add(configDataOperationInCamp);
					}
					else
					{
						m_completeleteLst.Add(configDataOperationInCamp);
					}
				}
			}
		}
		m_unLockleteLst.Sort(SortLst);
		m_completeleteLst.Sort(SortLst);
		p1.AddRange(m_completeleteLst);
		p1.AddRange(m_unLockleteLst);
	}

	private static int SortLst(ConfigDataOperationInCamp p1, ConfigDataOperationInCamp p2)
	{
		return p1.ID - p2.ID;
	}

	public static int SortOperationInCamp(ConfigDataOperationInCamp p1, ConfigDataOperationInCamp p2)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = obj.GamePlayer._0024CMD(p1.ID);
		bool flag2 = obj.GamePlayer._0024CMD(p2.ID);
		if (flag != flag2)
		{
			return flag.CompareTo(flag2);
		}
		return p1.ID - p2.ID;
	}

	public static void UpdateRedPoint()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && projectUPlayerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_Diary, out var p))
		{
			bool flag = projectUPlayerContext.GamePlayer._0024UmD(out p);
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_DIARY_UPGRADE, flag ? 1 : 0);
			CampCliqueManualUITask.UpdateRedPoint();
			UpdateCampDiaryRedPoint();
			UpdateCampRecordRedPoint();
		}
	}

	public static void UpdateCampDiaryRedPoint()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext))
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo())
		{
			ConfigDataWayPointChapterInfo value = item.Value;
			bool flag = projectUPlayerContext.GamePlayer._0024eMD(value.ID);
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(value.WorldMapID);
			if (configDataWorldMapInfo != null && WorldMapUtil.IsWorldMapByType(configDataWorldMapInfo.Type) && flag)
			{
				bool flag2 = projectUPlayerContext.GamePlayer._0024IXD(value.ID, out var _);
				string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DIARY_DIARYBOOK_CHAPTER_ID), value.ID);
				Singleton<RedPointSystem>.Instance._0024WPb(p2, flag2 ? 1 : 0);
			}
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Story, p2: false))
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataCampDiaryScenarioGroup> item2 in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryScenarioGroup())
		{
			ConfigDataCampDiaryScenarioGroup value2 = item2.Value;
			bool flag3 = projectUPlayerContext.GamePlayer._0024FMD(value2.ID, out var _);
			string p4 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DIARY_DIARYBOOK_STORY_ID), value2.ID);
			if (flag3 && value2.CompleteEventGroup)
			{
				Singleton<RedPointSystem>.Instance._0024WPb(p4, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024WPb(p4, 0);
			}
		}
	}

	public static void UpdateCampRecordRedPoint()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShareBook, p2: false))
		{
			return;
		}
		Dictionary<int, ConfigDataPictureAlbumOpenInfo> allConfigDataPictureAlbumOpenInfo = ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in allConfigDataPictureAlbumOpenInfo)
		{
			ConfigDataPictureAlbumOpenInfo value = item.Value;
			PictureAlbumState p = projectUPlayerContext.GamePlayer._0024SBD(value.ID);
			bool flag = false;
			if (CanShare(p))
			{
				stringBuilder.Length = 0;
				stringBuilder.Append(projectUPlayerContext.GamePlayer._0024qkD()).Append("ConfigDataPictureAlbumOpenInfo").Append(value.ID);
				flag = !PlayerPrefs.HasKey(stringBuilder.ToString());
			}
			string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DIARY_RECORD_ID), value.ID);
			Singleton<RedPointSystem>.Instance._0024WPb(p2, flag ? 1 : 0);
		}
	}

	public static bool CanShare(PictureAlbumState p1)
	{
		if (p1 != PictureAlbumState.UnLock)
		{
			return p1 == PictureAlbumState.ShareAgain;
		}
		return true;
	}

	public static bool IsScenarioGroupComplete(int p1)
	{
		if (GamePlayer == null)
		{
			DebugUtility._0024WDb("CampDiaryUtils::IsCampDiaryScenarioGroupComplete GamePlayer is null");
			return false;
		}
		return GamePlayer._0024sED(p1);
	}

	public static bool IsScenarioGroupOpen(int p1)
	{
		if (GamePlayer == null)
		{
			DebugUtility._0024WDb("CampDiaryUtils::IsCampDiaryScenarioGroupOpen GamePlayer is null");
			return false;
		}
		return GamePlayer._0024SED(p1);
	}

	public static bool CanShowChapterList(ConfigDataWayPointEventInfo p1)
	{
		if (p1.ID == WorldMapUtil.GetFirstWayPointEventId())
		{
			return false;
		}
		if (p1.FuncType == WayPointEventFuncType.WayPointEventFuncType_TreasureBox || p1.FuncType == WayPointEventFuncType.WayPointEventFuncType_TransferWayPoint || p1.FuncType == WayPointEventFuncType.WayPointEventFuncType_Transfer)
		{
			return false;
		}
		return true;
	}
}
