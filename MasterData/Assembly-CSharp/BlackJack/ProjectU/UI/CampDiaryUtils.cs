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

	public static void OnOperationCb(ConfigDataOperationInCamp _1)
	{
		if (!GamePlayer._0024ALD(_1.ID))
		{
			string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_CampDiaryTip3);
			ConfigDataCurrencyInfo configDataCurrencyInfo = ConfigDataCurrencyInfo.Type2Data.get_Item(_1.ReCallCurrencyType);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCurrencyInfo.ID);
			string arg = ((configDataItemInfo != null) ? ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey) : "");
			MessageBox.Show(string.Format(format, arg, _1.ReCallCost), () =>
			{
				CheckMoneyOperation(_1);
			}, null);
		}
		else
		{
			CheckMoneyOperation(_1);
		}
	}

	public static void CheckMoneyOperation(ConfigDataOperationInCamp _1)
	{
		if (!(UIManager.Instance.FindUITaskWithName(typeof(CampDiaryUITask).Name) is CampDiaryUITask campDiaryUITask))
		{
			Debug.LogError("in CheckMoneyOperation, get CampDiaryUITask error !");
		}
		else if (!GamePlayer._0024ALD(_1.ID))
		{
			if (UIUtility.IsCurrencyEnough(_1.ReCallCurrencyType, _1.ReCallCost))
			{
				campDiaryUITask.CampDiaryMemoryListUIContrloller_CampDialog(_1);
				return;
			}
			int num = (int)Math.Abs(UIUtility.GetCurrencyLeft(_1.ReCallCurrencyType, _1.ReCallCost));
			campDiaryUITask.CampDiaryUIController_ShowItemApproach(ItemType.ItemType_Currency, (int)_1.ReCallCurrencyType, num);
		}
		else
		{
			campDiaryUITask.CampDiaryMemoryListUIContrloller_CampDialog(_1);
		}
	}

	public static void GetOperationsByCharId(ref List<ConfigDataOperationInCamp> _1, int _1)
	{
		_1.Clear();
		if (_1 <= 0)
		{
			return;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_completeleteLst.Clear();
		m_unLockleteLst.Clear();
		Dictionary<int, ConfigDataCharacterRefreshInCamp>.ValueCollection values = ConfigDataLoader.Instance.GetAllConfigDataCharacterRefreshInCamp().Values;
		int _2 = 0;
		foreach (ConfigDataCharacterRefreshInCamp item in values)
		{
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(item.CharacterID.get_Item(0));
			if (configDataCharacterInCamp.CharacterID != _1 || configDataCharacterInCamp.OperationIDs.Count <= 0 || !projectUPlayerContext.GamePlayer._0024aPD(item.AppearCondition, out _2))
			{
				continue;
			}
			for (int i = 0; i < configDataCharacterInCamp.OperationIDs.Count; i++)
			{
				int num = configDataCharacterInCamp.OperationIDs.get_Item(i);
				ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(num);
				if (!projectUPlayerContext.GamePlayer._0024WlD(configDataCharacterInCamp.ID, num, out _2) && configDataOperationInCamp.IsInDiary && projectUPlayerContext.GamePlayer._0024aPD(configDataOperationInCamp.AppearCondition, out _2) && !m_unLockleteLst.Contains(configDataOperationInCamp) && !m_completeleteLst.Contains(configDataOperationInCamp))
				{
					if (!projectUPlayerContext.GamePlayer._0024ALD(num))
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
		_1.AddRange(m_completeleteLst);
		_1.AddRange(m_unLockleteLst);
	}

	private static int SortLst(ConfigDataOperationInCamp _1, ConfigDataOperationInCamp _1)
	{
		return _1.ID - _1.ID;
	}

	public static int SortOperationInCamp(ConfigDataOperationInCamp _1, ConfigDataOperationInCamp _1)
	{
		ProjectUPlayerContext obj = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = obj.GamePlayer._0024ALD(_1.ID);
		bool flag2 = obj.GamePlayer._0024ALD(_1.ID);
		if (flag != flag2)
		{
			return flag.CompareTo(flag2);
		}
		return _1.ID - _1.ID;
	}

	public static void UpdateRedPoint()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext && projectUPlayerContext.GamePlayer._0024bUD(GameFunctionType.GameFunctionType_Diary, out var ))
		{
			bool flag = projectUPlayerContext.GamePlayer._0024SlD(out );
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_DIARY_UPGRADE, flag ? 1 : 0);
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
			bool flag = projectUPlayerContext.GamePlayer._0024cLD(value.ID);
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(value.WorldMapID);
			if (configDataWorldMapInfo != null && WorldMapUtil.IsWorldMapByType(configDataWorldMapInfo.Type) && flag)
			{
				bool flag2 = projectUPlayerContext.GamePlayer._0024GWD(value.ID, out var _);
				string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DIARY_DIARYBOOK_CHAPTER_ID), value.ID);
				Singleton<RedPointSystem>.Instance._0024ppb(text, flag2 ? 1 : 0);
			}
		}
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Story, _1: false))
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataCampDiaryScenarioGroup> item2 in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryScenarioGroup())
		{
			ConfigDataCampDiaryScenarioGroup value2 = item2.Value;
			bool flag3 = projectUPlayerContext.GamePlayer._0024DLD(value2.ID, out var _);
			string text2 = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DIARY_DIARYBOOK_STORY_ID), value2.ID);
			if (flag3 && value2.CompleteEventGroup)
			{
				Singleton<RedPointSystem>.Instance._0024ppb(text2, 1);
			}
			else
			{
				Singleton<RedPointSystem>.Instance._0024ppb(text2, 0);
			}
		}
	}

	public static void UpdateCampRecordRedPoint()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShareBook, _1: false))
		{
			return;
		}
		Dictionary<int, ConfigDataPictureAlbumOpenInfo> allConfigDataPictureAlbumOpenInfo = ConfigDataLoader.Instance.GetAllConfigDataPictureAlbumOpenInfo();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<int, ConfigDataPictureAlbumOpenInfo> item in allConfigDataPictureAlbumOpenInfo)
		{
			ConfigDataPictureAlbumOpenInfo value = item.Value;
			PictureAlbumState pictureAlbumState = projectUPlayerContext.GamePlayer._0024QAD(value.ID);
			bool flag = false;
			if (CanShare(pictureAlbumState))
			{
				stringBuilder.Length = 0;
				stringBuilder.Append(projectUPlayerContext.GamePlayer._0024ojD()).Append("ConfigDataPictureAlbumOpenInfo").Append(value.ID);
				flag = !PlayerPrefs.HasKey(stringBuilder.ToString());
			}
			string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DIARY_RECORD_ID), value.ID);
			Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
		}
	}

	public static bool CanShare(PictureAlbumState _1)
	{
		if (_1 != PictureAlbumState.UnLock)
		{
			return _1 == PictureAlbumState.ShareAgain;
		}
		return true;
	}

	public static bool IsScenarioGroupComplete(int _1)
	{
		if (GamePlayer == null)
		{
			DebugUtility._0024rdb("CampDiaryUtils::IsCampDiaryScenarioGroupComplete GamePlayer is null");
			return false;
		}
		return GamePlayer._0024qDD(_1);
	}

	public static bool IsScenarioGroupOpen(int _1)
	{
		if (GamePlayer == null)
		{
			DebugUtility._0024rdb("CampDiaryUtils::IsCampDiaryScenarioGroupOpen GamePlayer is null");
			return false;
		}
		return GamePlayer._0024QDD(_1);
	}

	public static bool CanShowChapterList(ConfigDataWayPointEventInfo _1)
	{
		if (_1.ID == WorldMapUtil.GetFirstWayPointEventId())
		{
			return false;
		}
		if (_1.FuncType == WayPointEventFuncType.WayPointEventFuncType_TreasureBox || _1.FuncType == WayPointEventFuncType.WayPointEventFuncType_TransferWayPoint || _1.FuncType == WayPointEventFuncType.WayPointEventFuncType_Transfer)
		{
			return false;
		}
		return true;
	}
}
