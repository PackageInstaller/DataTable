using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class FlopGameUtils
{
	public const string ItemBg1 = "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_06.png@Wulei_06";

	public const string ItemBg2 = "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_06.png@Wulei_06";

	public const string ItemBg3 = "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_07.png@Wulei_07";

	public const string ItemBg4 = "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_07.png@Wulei_07";

	public const string ItemBg5 = "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Luanshi_01.png@Luanshi_01";

	public const string ItemBg6 = "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Luanshi_02.png@Luanshi_02";

	public static int GetGameConfigId()
	{
		return ConfigDataLoader.Instance.GetAllTearlessGateGameInfo().FirstOrDefault().ID;
	}

	public static void StartEventNetTask(TearlessGateGridInfo _1, int _1, Action<Grid2D, TearlessGateGridType, int, List<TearlessGateResultInfo>, int> _1)
	{
		int evId = _1.EventId;
		TearlessGateGridType gridType = _1.GridType;
		TearlessGateCompleteEventNetTask tearlessGateCompleteEventNetTask = new TearlessGateCompleteEventNetTask(_1.Pos, _1.EventId, _1);
		tearlessGateCompleteEventNetTask.EventOnStop += (Task task) =>
		{
			TearlessGateCompleteEventNetTask tearlessGateCompleteEventNetTask2 = task as TearlessGateCompleteEventNetTask;
			if (tearlessGateCompleteEventNetTask2.Result == 0)
			{
				if (_1 != null)
				{
					_1(tearlessGateCompleteEventNetTask2.m_pos, gridType, tearlessGateCompleteEventNetTask2.m_eventId, tearlessGateCompleteEventNetTask2.m_resultInfos, _1);
				}
			}
			else
			{
				ShowEventCode(evId, tearlessGateCompleteEventNetTask2.Result);
			}
		};
		tearlessGateCompleteEventNetTask.Start();
	}

	public static int GetSignRestraint(BagItem _1, ActorSign _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		return GetSignRestraint(ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1.m_itemId)?.Sign ?? ActorSign.ActorSign_None, _1);
	}

	public static int GetSignRestraint(ActorSign _1, ActorSign _1)
	{
		_1 = ((_1 != ActorSign.ActorSign_Unknow) ? _1 : ActorSign.ActorSign_None);
		return ActorSignMultHelper.GetActorSignRestraint(_1, _1);
	}

	public static void ShowEventCode(int _1, int _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1);
		string text = ((configDataTearlessGateEventInfo != null) ? configDataTearlessGateEventInfo.CondTip : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			if (_1 != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(_1);
			}
		}
		else
		{
			TipWindowUITask.ShowTipWindow(text);
		}
	}

	public static void ResetTween(GameObject _1)
	{
		TweenCGAlpha component = _1.GetComponent<TweenCGAlpha>();
		if ((bool)component)
		{
			component.ResetToBeginning();
			component.Play();
		}
	}

	public static bool CanCreateActor(TearlessGateGridInfo _1)
	{
		if (_1.EventId <= 0 || _1.GridState == TearlessGateGridState.Init || _1.GridState == TearlessGateGridState.Complete)
		{
			return false;
		}
		if (_1.GridType == TearlessGateGridType.Destination)
		{
			return false;
		}
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
		if (configDataTearlessGateEventInfo == null)
		{
			Debug.LogError("in ShowActors,  Info conf is null, eventId is" + _1.EventId);
			return false;
		}
		if (string.IsNullOrEmpty(configDataTearlessGateEventInfo.EventIcon) && _1.GridType != TearlessGateGridType.Battle)
		{
			return false;
		}
		return true;
	}

	public static string GetRandomIconBg(Grid2D _1)
	{
		switch (_1._0024yEb() % 4)
		{
		case 0:
			return "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_06.png@Wulei_06";
		case 1:
			return "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_06.png@Wulei_06";
		default:
			_ = 2;
			return "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Wulei_07.png@Wulei_07";
		}
	}

	public static string GetRandomIconBg2(Grid2D _1)
	{
		if (_1._0024yEb() % 2 == 1)
		{
			return "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Luanshi_01.png@Luanshi_01";
		}
		return "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Luanshi_02.png@Luanshi_02";
	}

	public static bool CheckFlopOpen(bool _1)
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_TearlessGate, _1))
		{
			return !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_TearlessGate, _1);
		}
		return false;
	}

	public static bool CanStart(int _1, List<int> _1)
	{
		TearlessGateGameInfo tearlessGateGameInfo = GameStaticVar.gamePlayer._0024pCD();
		if (tearlessGateGameInfo == null)
		{
			GameStaticVar.gamePlayer._0024ace(_1, new List<int>(), out var _);
			return false;
		}
		return tearlessGateGameInfo.GameConfId == _1;
	}

	public static void GetItemBuff(int _1, List<ConfigDataTearlessGateBufInfo> _1)
	{
		_1.Clear();
		foreach (int showEffectBuf in ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1).ShowEffectBufs)
		{
			if (GameStaticVar.gamePlayer._0024ddD(showEffectBuf) != null)
			{
				ConfigDataTearlessGateBufInfo configDataTearlessGateBufInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(showEffectBuf);
				_1.Add(configDataTearlessGateBufInfo);
			}
		}
	}

	public static string GetArtifactDesc(int _1)
	{
		string empty = string.Empty;
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
			if (configDataItemInfo == null)
			{
				return string.Empty;
			}
			return ConfigDataUtils._0024MGb(configDataItemInfo.ItemDescStrKey);
		}
		empty = ConfigDataUtils._0024MGb(configDataTearlessGateItemInfo.DescStrKey);
		if (empty.Contains("#damage1#"))
		{
			empty = empty.Replace("#damage1#", GameStaticVar.gamePlayer._0024xCD(_1).ToString());
		}
		if (empty.Contains("#damage2#"))
		{
			empty = empty.Replace("#damage2#", GameStaticVar.gamePlayer._0024xCD(_1, 1).ToString());
		}
		if (empty.Contains("#count#"))
		{
			empty = empty.Replace("#count#", GameStaticVar.gamePlayer._0024XCD(_1).ToString());
		}
		return empty;
	}

	public static string GetFaBaoDesc(int _1)
	{
		string empty = string.Empty;
		int num = GameStaticVar.gamePlayer._0024kce(_1);
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(num);
		if (configDataTearlessGateItemInfo == null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
			if (configDataItemInfo == null)
			{
				return string.Empty;
			}
			return ConfigDataUtils._0024MGb(configDataItemInfo.ItemDescStrKey);
		}
		empty = ConfigDataUtils._0024MGb(configDataTearlessGateItemInfo.DescStrKey);
		if (empty.Contains("#damage1#"))
		{
			empty = empty.Replace("#damage1#", GameStaticVar.gamePlayer._0024yCD(_1).ToString());
		}
		if (empty.Contains("#damage2#"))
		{
			empty = empty.Replace("#damage2#", GameStaticVar.gamePlayer._0024yCD(_1, 1).ToString());
		}
		if (empty.Contains("#count#"))
		{
			empty = empty.Replace("#count#", GameStaticVar.gamePlayer._0024YCD(_1).ToString());
		}
		return empty;
	}

	public static ConfigDataTearlessGateDamageInfo GetDamageConf(int _1)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null || configDataTearlessGateItemInfo.Effects.Count == 0)
		{
			Debug.LogError("in OnItemClick, OnItemClick OnItemClick~~~ ");
			return null;
		}
		int num = configDataTearlessGateItemInfo.Effects.get_Item(0);
		ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEffectInfo(num);
		if (configDataTearlessGateEffectInfo.EffectType != TearlessGateItemEffectType.TearlessGateItemEffectType_Damage)
		{
			Debug.LogWarning("in OnItemClick, EffectType!= TearlessGateItemEffectType.TearlessGateItemEffectType_Damage ");
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(configDataTearlessGateEffectInfo.P1);
	}

	public static bool CanStartEvent(TearlessGateGridInfo _1, int _1, bool _1)
	{
		bool flag = GameStaticVar.gamePlayer._0024Bce(_1.Pos, _1.EventId, _1, out var _2);
		if (_1 && !flag)
		{
			ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1.EventId);
			if (configDataTearlessGateEventInfo != null && configDataTearlessGateEventInfo.EventType == TearlessGateEventType.TearlessGateEventType_Choose && GetChooseEventConf(_1.EventId, _1) != null)
			{
				configDataTearlessGateEventInfo = GetChooseEventConf(_1.EventId, _1);
			}
			string text = ((configDataTearlessGateEventInfo != null) ? configDataTearlessGateEventInfo.CondTip : string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				CommonUtility.ShowErrorCodeStringInfo(_2);
			}
			else
			{
				TipWindowUITask.ShowTipWindow(text);
			}
		}
		return flag;
	}

	public static int GetFatigueCost()
	{
		TearlessGateGameInfo tearlessGateGameInfo = GameStaticVar.gamePlayer._0024pCD();
		int fatigueCostRuleGroup = ConfigDataLoader.Instance.GetConfigDataTearlessGateGameInfo(tearlessGateGameInfo.GameConfId).FatigueCostRuleGroup;
		int num = int.MaxValue;
		foreach (KeyValuePair<int, ConfigDataTearlessGateFatigueCostRuleInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateFatigueCostRuleInfo())
		{
			if (item.Value.Group == fatigueCostRuleGroup && item.Value.FatigueCost <= num)
			{
				num = item.Value.FatigueCost;
			}
		}
		return num;
	}

	public static ConfigDataTearlessGateEventInfo GetChooseEventConf(int _1, int _1)
	{
		ConfigDataTearlessGateEventInfo configDataTearlessGateEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(_1);
		if (configDataTearlessGateEventInfo == null)
		{
			return null;
		}
		ConfigDataTearlessGateChooseEventInfo configDataTearlessGateChooseEventInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventInfo(configDataTearlessGateEventInfo.Param1);
		if (configDataTearlessGateChooseEventInfo == null)
		{
			return null;
		}
		int num = configDataTearlessGateChooseEventInfo.ChooseEffectList.get_Item(_1);
		ConfigDataTearlessGateChooseEventEffectInfo configDataTearlessGateChooseEventEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateChooseEventEffectInfo(num);
		if (configDataTearlessGateChooseEventEffectInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(configDataTearlessGateChooseEventEffectInfo.P1);
	}

	public static bool HasGateFishCoin(List<BagItem> _1)
	{
		foreach (BagItem item in _1)
		{
			if (item.m_itemId == ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_TearlessGateFishCoin))
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataTearlessGateDamageInfo GetGateDamageInfo(int _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1).Effects.get_Item(0);
		ConfigDataTearlessGateEffectInfo configDataTearlessGateEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateEffectInfo(num);
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateDamageInfo(configDataTearlessGateEffectInfo.P1);
	}

	public static int GetUnlockFlopGameVersion()
	{
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_TearlessGate2, _1: false))
		{
			return 2;
		}
		if (UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_TearlessGate, _1: false))
		{
			return 1;
		}
		return 0;
	}

	public static void GetFaBaoBuff(int _1, List<ConfigDataActorBufInfo> _1)
	{
		_1.Clear();
		foreach (int missionId in ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyInfo(_1).MissionIds)
		{
			ConfigDataTearlessGateFaBaoFacultyMissionEffectInfo configDataTearlessGateFaBaoFacultyMissionEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyMissionEffectInfo(missionId);
			ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyMissionEffectInfo.EffectId);
			if (configDataTearlessGateFacultyEffectInfo != null && configDataTearlessGateFacultyEffectInfo.FuncType == TearlessGateFacultyFuncType.TearlessGateFacultyFuncType_Buf)
			{
				ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(configDataTearlessGateFacultyEffectInfo.P1);
				if (configDataActorBufInfo != null)
				{
					_1.Add(configDataActorBufInfo);
				}
			}
		}
	}

	public static bool HasMonster(TearlessGateGridInfo _1, ConfigDataTearlessGateItemInfo _1)
	{
		ConfigDataTearlessGateDamageInfo gateDamageInfo = GetGateDamageInfo(_1.ID);
		foreach (Grid2D item in GameStaticVar.gamePlayer._0024FdD(gateDamageInfo.DamageFormType, _1.Pos))
		{
			if (!CanCreateActor(GameStaticVar.gamePlayer._0024ZBe(item)))
			{
				return true;
			}
		}
		return false;
	}

	public static void UpdateRedPoint()
	{
		if (CheckFlopOpen(_1: false))
		{
			UpdateWeeklyRedPoint();
			UpdateCollectionRedPoint();
			UpdateHandbookRedPoint();
			UpdateMissionEntryRedPoint();
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_JIANGHU_FLOPGAME, Singleton<RedPointSystem>.Instance._0024qpb(RedPointSystem.E_UIList.E_MAIN_FlopGame));
		}
	}

	public static void UpdateWeeklyRedPoint()
	{
	}

	public static void UpdateCollectionRedPoint()
	{
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_FlopGame_Collection, IsCollectionShowRedPoint() ? 1 : 0);
	}

	public static void UpdateHandbookRedPoint()
	{
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_FlopGame_TreasureHandbook, IsHandbookShowRedPoint() ? 1 : 0);
	}

	public static void UpdateMissionEntryRedPoint()
	{
		FlopGameMissionUIHelper.UpdateMissionEntryRedPoint();
	}

	public static ConfigDataTearlessGateEffectInfo GetFlopItemEffectInfo(int _1)
	{
		ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(_1);
		if (configDataTearlessGateItemInfo == null)
		{
			return null;
		}
		int num = configDataTearlessGateItemInfo.Effects.get_Item(0);
		return ConfigDataLoader.Instance.GetConfigDataTearlessGateEffectInfo(num);
	}

	public static FlopGameCollectionData GetCollectionData(int _1, int _1)
	{
		FlopGameCollectionData flopGameCollectionData = new FlopGameCollectionData();
		flopGameCollectionData.activityId = _1;
		flopGameCollectionData.version = _1;
		flopGameCollectionData.tabs = new List<FlopGameCollectionTabData>();
		List<FlopGameCollectionTabData> tabs = flopGameCollectionData.tabs;
		ConfigDataTearlessGateCollectionBasicInfo configDataTearlessGateCollectionBasicInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateCollectionBasicInfo(1);
		if (configDataTearlessGateCollectionBasicInfo != null)
		{
			for (int i = 0; i < configDataTearlessGateCollectionBasicInfo.GroupList.Count; i++)
			{
				int num = configDataTearlessGateCollectionBasicInfo.GroupList.get_Item(i);
				if (num / 100 > _1)
				{
					continue;
				}
				ConfigDataTearlessGateCollectionGroup configDataTearlessGateCollectionGroup = ConfigDataLoader.Instance.GetConfigDataTearlessGateCollectionGroup(num);
				if (configDataTearlessGateCollectionGroup == null)
				{
					continue;
				}
				FlopGameCollectionTabData flopGameCollectionTabData = new FlopGameCollectionTabData();
				tabs.Add(flopGameCollectionTabData);
				flopGameCollectionTabData.tabId = num;
				flopGameCollectionTabData.tabCfg = configDataTearlessGateCollectionGroup;
				flopGameCollectionTabData.series = new List<FlopGameCollectionSeriesData>(configDataTearlessGateCollectionGroup.SeriesList.Count);
				List<FlopGameCollectionSeriesData> series = flopGameCollectionTabData.series;
				for (int j = 0; j < configDataTearlessGateCollectionGroup.SeriesList.Count; j++)
				{
					int num2 = configDataTearlessGateCollectionGroup.SeriesList.get_Item(j);
					ConfigDataTearlessGateCollectionSeries configDataTearlessGateCollectionSeries = ConfigDataLoader.Instance.GetConfigDataTearlessGateCollectionSeries(num2);
					if (configDataTearlessGateCollectionSeries == null)
					{
						continue;
					}
					FlopGameCollectionSeriesData flopGameCollectionSeriesData = new FlopGameCollectionSeriesData();
					series.Add(flopGameCollectionSeriesData);
					flopGameCollectionSeriesData.id = num2;
					flopGameCollectionSeriesData.rewardState = FlopGameRewardState.CanNotGet;
					flopGameCollectionSeriesData.seriesCfg = configDataTearlessGateCollectionSeries;
					flopGameCollectionSeriesData.items = new List<FlopGameCollectionItemData>(configDataTearlessGateCollectionSeries.ItemList.Count);
					List<FlopGameCollectionItemData> items = flopGameCollectionSeriesData.items;
					for (int k = 0; k < configDataTearlessGateCollectionSeries.ItemList.Count; k++)
					{
						int num3 = configDataTearlessGateCollectionSeries.ItemList.get_Item(k);
						ConfigDataTearlessGateCollectionItem configDataTearlessGateCollectionItem = ConfigDataLoader.Instance.GetConfigDataTearlessGateCollectionItem(num3);
						if (configDataTearlessGateCollectionItem != null)
						{
							FlopGameCollectionItemData flopGameCollectionItemData = new FlopGameCollectionItemData();
							items.Add(flopGameCollectionItemData);
							flopGameCollectionItemData.id = num3;
							flopGameCollectionItemData.rewardState = FlopGameRewardState.CanNotGet;
							flopGameCollectionItemData.collectionCfg = configDataTearlessGateCollectionItem;
						}
					}
				}
			}
		}
		UpdateCollectionData(flopGameCollectionData);
		return flopGameCollectionData;
	}

	public static void UpdateCollectionData(FlopGameCollectionData _1)
	{
		if (_1 == null)
		{
			return;
		}
		List<FlopGameCollectionTabData> tabs = _1.tabs;
		for (int i = 0; i < tabs.Count; i++)
		{
			for (int j = 0; j < tabs.get_Item(i).series.Count; j++)
			{
				FlopGameCollectionSeriesData flopGameCollectionSeriesData = tabs.get_Item(i).series.get_Item(j);
				flopGameCollectionSeriesData.rewardState = GetCollectionRelatedMissionState(flopGameCollectionSeriesData.missionId);
				for (int k = 0; k < flopGameCollectionSeriesData.items.Count; k++)
				{
					FlopGameCollectionItemData flopGameCollectionItemData = flopGameCollectionSeriesData.items.get_Item(k);
					flopGameCollectionItemData.rewardState = GetCollectionRelatedMissionState(flopGameCollectionItemData.missionId);
				}
			}
		}
	}

	public static FlopGameRewardState GetCollectionRelatedMissionState(int _1)
	{
		if (_1 == 0)
		{
			return FlopGameRewardState.CanNotGet;
		}
		ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(_1);
		if (iLBGamePlayerProcessingMissionBase != null)
		{
			if (iLBGamePlayerProcessingMissionBase._0024tHe())
			{
				return FlopGameRewardState.CanGet;
			}
			return FlopGameRewardState.CanNotGet;
		}
		if (GameStaticVar.gamePlayer._0024rxD(_1))
		{
			return FlopGameRewardState.HasGot;
		}
		return FlopGameRewardState.CanNotGet;
	}

	public static bool IsCollectionShowRedPoint()
	{
		if (!CheckFlopOpen(_1: false))
		{
			return false;
		}
		ConfigDataTearlessGateCollectionBasicInfo configDataTearlessGateCollectionBasicInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateCollectionBasicInfo(1);
		if (configDataTearlessGateCollectionBasicInfo == null)
		{
			return false;
		}
		int unlockFlopGameVersion = GetUnlockFlopGameVersion();
		for (int i = 0; i < configDataTearlessGateCollectionBasicInfo.GroupList.Count; i++)
		{
			int num = configDataTearlessGateCollectionBasicInfo.GroupList.get_Item(i);
			if (num / 100 > unlockFlopGameVersion)
			{
				continue;
			}
			ConfigDataTearlessGateCollectionGroup configDataTearlessGateCollectionGroup = ConfigDataLoader.Instance.GetConfigDataTearlessGateCollectionGroup(num);
			if (configDataTearlessGateCollectionGroup == null)
			{
				continue;
			}
			for (int j = 0; j < configDataTearlessGateCollectionGroup.SeriesList.Count; j++)
			{
				int num2 = configDataTearlessGateCollectionGroup.SeriesList.get_Item(j);
				ConfigDataTearlessGateCollectionSeries configDataTearlessGateCollectionSeries = ConfigDataLoader.Instance.GetConfigDataTearlessGateCollectionSeries(num2);
				if (configDataTearlessGateCollectionSeries == null)
				{
					continue;
				}
				if (GetCollectionRelatedMissionState(configDataTearlessGateCollectionSeries.CompleteCondition) == FlopGameRewardState.CanGet)
				{
					return true;
				}
				for (int k = 0; k < configDataTearlessGateCollectionSeries.ItemList.Count; k++)
				{
					int num3 = configDataTearlessGateCollectionSeries.ItemList.get_Item(k);
					ConfigDataTearlessGateCollectionItem configDataTearlessGateCollectionItem = ConfigDataLoader.Instance.GetConfigDataTearlessGateCollectionItem(num3);
					if (configDataTearlessGateCollectionItem != null && GetCollectionRelatedMissionState(configDataTearlessGateCollectionItem.GetCondition) == FlopGameRewardState.CanGet)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static FlopGameTreasureHandbookData GetHandbookData(int _1, int _1)
	{
		FlopGameTreasureHandbookData flopGameTreasureHandbookData = new FlopGameTreasureHandbookData();
		flopGameTreasureHandbookData.activityId = _1;
		flopGameTreasureHandbookData.version = _1;
		flopGameTreasureHandbookData.tabs = new List<FlopGameTreasureHandbookTabData>();
		List<FlopGameTreasureHandbookTabData> tabs = flopGameTreasureHandbookData.tabs;
		foreach (KeyValuePair<int, ConfigDataTearlessGateHandbookChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateHandbookChapterInfo())
		{
			if (item.Key % 10 > _1)
			{
				continue;
			}
			FlopGameTreasureHandbookTabData flopGameTreasureHandbookTabData = new FlopGameTreasureHandbookTabData();
			tabs.Add(flopGameTreasureHandbookTabData);
			flopGameTreasureHandbookTabData.id = item.Key;
			flopGameTreasureHandbookTabData.tabCfg = item.Value;
			flopGameTreasureHandbookTabData.series = new List<FlopGameTreasureHandbookSeriesData>();
			flopGameTreasureHandbookTabData.slots = new List<FlopGameTreasureHandbookTabData.ProgressSlotData>(item.Value.Rewards.Count);
			List<FlopGameTreasureHandbookTabData.ProgressSlotData> slots = flopGameTreasureHandbookTabData.slots;
			for (int i = 0; i < item.Value.Rewards.Count; i++)
			{
				KeyValueInfo keyValueInfo = item.Value.Rewards.get_Item(i);
				FlopGameTreasureHandbookTabData.ProgressSlotData progressSlotData = new FlopGameTreasureHandbookTabData.ProgressSlotData();
				slots.Add(progressSlotData);
				progressSlotData.key = keyValueInfo.Key;
				progressSlotData.value = keyValueInfo.Value;
				progressSlotData.rewardState = FlopGameRewardState.CanNotGet;
			}
			slots.Sort((FlopGameTreasureHandbookTabData.ProgressSlotData progressSlotData2, FlopGameTreasureHandbookTabData.ProgressSlotData progressSlotData3) => progressSlotData2.key - progressSlotData3.key);
			List<FlopGameTreasureHandbookSeriesData> series = flopGameTreasureHandbookTabData.series;
			foreach (KeyValuePair<int, ConfigDataTearlessGateHandbookSeriesInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateHandbookSeriesInfo())
			{
				if (item2.Value.ChapterId != flopGameTreasureHandbookTabData.id)
				{
					continue;
				}
				FlopGameTreasureHandbookSeriesData flopGameTreasureHandbookSeriesData = new FlopGameTreasureHandbookSeriesData();
				series.Add(flopGameTreasureHandbookSeriesData);
				flopGameTreasureHandbookSeriesData.id = item2.Key;
				flopGameTreasureHandbookSeriesData.rewardState = FlopGameRewardState.CanNotGet;
				flopGameTreasureHandbookSeriesData.seriesCfg = item2.Value;
				flopGameTreasureHandbookSeriesData.items = new List<FlopGameTreasureHandbookItemData>(item2.Value.ItemIds.Count);
				List<FlopGameTreasureHandbookItemData> items = flopGameTreasureHandbookSeriesData.items;
				for (int num = 0; num < item2.Value.ItemIds.Count; num++)
				{
					int num2 = item2.Value.ItemIds.get_Item(num);
					ConfigDataTearlessGateItemInfo configDataTearlessGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(num2);
					if (configDataTearlessGateItemInfo != null)
					{
						FlopGameTreasureHandbookItemData flopGameTreasureHandbookItemData = new FlopGameTreasureHandbookItemData();
						items.Add(flopGameTreasureHandbookItemData);
						flopGameTreasureHandbookItemData.id = num2;
						flopGameTreasureHandbookItemData.itemCfg = configDataTearlessGateItemInfo;
						flopGameTreasureHandbookItemData.rewardState = FlopGameRewardState.CanNotGet;
					}
				}
			}
		}
		UpdateHandbookData(flopGameTreasureHandbookData);
		return flopGameTreasureHandbookData;
	}

	public static void UpdateHandbookData(FlopGameTreasureHandbookData _1)
	{
		if (_1 == null)
		{
			return;
		}
		List<FlopGameTreasureHandbookTabData> tabs = _1.tabs;
		for (int i = 0; i < tabs.Count; i++)
		{
			List<FlopGameTreasureHandbookTabData.ProgressSlotData> slots = tabs.get_Item(i).slots;
			for (int j = 0; j < slots.Count; j++)
			{
				slots.get_Item(j).rewardState = GetHandbookChapterProgressBoxRewardState(tabs.get_Item(i).id, slots.get_Item(j).key);
			}
			List<FlopGameTreasureHandbookSeriesData> series = tabs.get_Item(i).series;
			for (int k = 0; k < series.Count; k++)
			{
				int num = 0;
				List<FlopGameTreasureHandbookItemData> items = series.get_Item(k).items;
				for (int l = 0; l < items.Count; l++)
				{
					FlopGameTreasureHandbookItemData flopGameTreasureHandbookItemData = items.get_Item(l);
					if (GameStaticVar.gamePlayer._0024bdD(flopGameTreasureHandbookItemData.id))
					{
						flopGameTreasureHandbookItemData.rewardState = FlopGameRewardState.HasGot;
						num++;
					}
					else if (GameStaticVar.gamePlayer._0024AdD(flopGameTreasureHandbookItemData.id))
					{
						flopGameTreasureHandbookItemData.rewardState = FlopGameRewardState.CanGet;
						num++;
					}
					else
					{
						flopGameTreasureHandbookItemData.rewardState = FlopGameRewardState.CanNotGet;
					}
				}
				if (GameStaticVar.gamePlayer._0024BdD(series.get_Item(k).id))
				{
					series.get_Item(k).rewardState = FlopGameRewardState.HasGot;
				}
				else if (num >= items.Count)
				{
					series.get_Item(k).rewardState = FlopGameRewardState.CanGet;
				}
				else
				{
					series.get_Item(k).rewardState = FlopGameRewardState.CanNotGet;
				}
			}
		}
	}

	public static int GetHandbookChapterProgress(int _1)
	{
		return GameStaticVar.gamePlayer._0024cdD(_1);
	}

	public static FlopGameRewardState GetHandbookChapterProgressBoxRewardState(int _1, int _1)
	{
		if (GameStaticVar.gamePlayer._0024CdD(_1, _1))
		{
			return FlopGameRewardState.HasGot;
		}
		if (GetHandbookChapterProgress(_1) < _1)
		{
			return FlopGameRewardState.CanNotGet;
		}
		return FlopGameRewardState.CanGet;
	}

	public static bool IsHandbookShowRedPoint()
	{
		if (!CheckFlopOpen(_1: false))
		{
			return false;
		}
		int unlockFlopGameVersion = GetUnlockFlopGameVersion();
		foreach (KeyValuePair<int, ConfigDataTearlessGateHandbookChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateHandbookChapterInfo())
		{
			if (item.Key % 10 > unlockFlopGameVersion)
			{
				continue;
			}
			for (int i = 0; i < item.Value.Rewards.Count; i++)
			{
				if (GetHandbookChapterProgressBoxRewardState(item.Key, item.Value.Rewards.get_Item(i).Key) == FlopGameRewardState.CanGet)
				{
					return true;
				}
			}
			foreach (KeyValuePair<int, ConfigDataTearlessGateHandbookSeriesInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataTearlessGateHandbookSeriesInfo())
			{
				if (item2.Value.ChapterId != item.Key)
				{
					continue;
				}
				int num = 0;
				for (int j = 0; j < item2.Value.ItemIds.Count; j++)
				{
					int num2 = item2.Value.ItemIds.get_Item(j);
					if (GameStaticVar.gamePlayer._0024bdD(num2))
					{
						num++;
					}
					else if (GameStaticVar.gamePlayer._0024AdD(num2))
					{
						num++;
						return true;
					}
				}
				if (num >= item2.Value.ItemIds.Count && !GameStaticVar.gamePlayer._0024BdD(item2.Key))
				{
					return true;
				}
			}
		}
		return false;
	}
}
