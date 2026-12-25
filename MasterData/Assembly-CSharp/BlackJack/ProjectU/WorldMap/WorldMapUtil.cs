using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.WorldMap;

public static class WorldMapUtil
{
	private static WorldEventOpenStrategyNormal m_openStrategyBase = new WorldEventOpenStrategyNormal();

	private static WorldEventOpenStrategyStarangeMaze m_openStrategyStrangemaze = new WorldEventOpenStrategyStarangeMaze();

	public static bool CurrentStateIsCamp
	{
		get
		{
			if (CampMapTask.Instance == null)
			{
				return false;
			}
			return CampMapTask.Instance.State == Task.TaskState.Running;
		}
	}

	public static bool CurrentStateIsXianJianCamp => CheckCurrentActivityCamp(OperationalActivityType.OperationalActivityType_XianJian);

	public static bool CurrentStateIsActivityCamp
	{
		get
		{
			if (ActivityCampMapTask.Instance == null)
			{
				return false;
			}
			return ActivityCampMapTask.Instance.State == Task.TaskState.Running;
		}
	}

	public static string GetWayPointResByType(WayPointType p1, int p2 = 0)
	{
		if (p1 == WayPointType.WayPointType_Event || p1 == WayPointType.WayPointType_Fortuitous || p1 == WayPointType.WayPointType_Mirror)
		{
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p2);
			if (configDataWorldMapInfo != null && configDataWorldMapInfo.Type == WorldMapType.WorldMapType_StrangeMaze)
			{
				return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/SmallCity02.prefab";
			}
			return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/SmallCity.prefab";
		}
		return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/EmptyCity.prefab";
	}

	public static string GetScenarioResByType(ConfigDataWorldMapInfo p1)
	{
		if (p1.Type == WorldMapType.WorldMapType_XianJian)
		{
			return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/MainGameIcon_01.prefab";
		}
		if (p1.Type == WorldMapType.WorldMapType_BaoQingTian)
		{
			return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/BaoQingTianMap/BaoQingTianIcon_Goto.prefab";
		}
		return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/MainGameIcon.prefab";
	}

	public static int GetCurMapId()
	{
		return GetCurMapInfo()?.ID ?? 0;
	}

	public static ConfigDataWorldMapInfo GetCurMapInfo()
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return null;
		}
		int p = playerContext.GamePlayer._0024mED();
		return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p);
	}

	public static bool IsCurMapWorldMap()
	{
		ConfigDataWorldMapInfo curMapInfo = GetCurMapInfo();
		if (curMapInfo != null)
		{
			return IsWorldMapByType(curMapInfo.Type);
		}
		return false;
	}

	public static bool IsWorldMapByType(WorldMapType p1)
	{
		if (p1 != WorldMapType.WorldMapType_Normal && p1 != WorldMapType.WorldMapType_Ghostdom)
		{
			return p1 == WorldMapType.WorldMapType_NewNormal;
		}
		return true;
	}

	public static int GetWorldMapIdByType(WorldMapType p1)
	{
		foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
		{
			if (item.Value.Type == p1)
			{
				return item.Value.ID;
			}
		}
		return 0;
	}

	public static ConfigDataWorldMapInfo GetWorldMapInfoByType(WorldMapType p1)
	{
		int worldMapIdByType = GetWorldMapIdByType(p1);
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(worldMapIdByType);
		if (configDataWorldMapInfo == null)
		{
			Debug.LogError("in ConfigDataWorldMapInfo, conf Error !");
			return null;
		}
		return configDataWorldMapInfo;
	}

	public static ConfigDataWorldMapInfo GetWorldMapInfoByEvent(ConfigDataWayPointEventInfo p1)
	{
		int wayPointId = p1.GetWayPointId();
		if (wayPointId == 0)
		{
			return null;
		}
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(wayPointId);
		if (configDataWayPointInfo == null)
		{
			return null;
		}
		int chapter = configDataWayPointInfo.Chapter;
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(chapter);
		if (configDataWayPointChapterInfo == null)
		{
			return null;
		}
		return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID);
	}

	public static void HideScene()
	{
	}

	public static void ShowScene()
	{
	}

	public static void DestroyScene(bool p1, bool p2 = true)
	{
		Action action = () =>
		{
			CampMapTask.StopTask();
			WorldMapTask.StopTask();
			ResourceManager.Instance.UnloadUnusedAssets();
			CommonUITask.Instance.EnterBattleState();
		};
		if (p2)
		{
			LoadingUITask.StopLoadingUITask();
		}
		if (p1)
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				action();
				CommonUITask.Instance.HideFadeOutLoadingFadeIn();
			});
		}
		else
		{
			action();
		}
	}

	public static void DestroySceneByUITaskWithFade<T>(out Action p1, Action p2 = null, float p3 = 0f, float p4 = 0f) where T : UITask
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			DestroyScene(p1: false);
			if (p2 != null)
			{
				p2();
			}
		}, FadeStyle.Black, p3, p4);
		p1 = () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(T));
		};
	}

	public static void CreateCampScene(Action p1, bool p2, bool p3 = true)
	{
		Func<bool> p4 = () =>
		{
			if (p3)
			{
				Singleton<GuideManager>.Instance.DisableTriggerCampGuide(p1: false);
			}
			if (p2 && CampMapTask.Instance != null && CampMapTask.Instance.m_mapUITask != null)
			{
				CampMapTask.Instance.m_mapUITask.Pause();
			}
			if (p1 != null)
			{
				p1();
			}
			return true;
		};
		Singleton<GuideManager>.Instance.DisableTriggerCampGuide(p3);
		CommonUITask.Instance.EnterCamp(p4);
	}

	public static bool CheckCurrentActivityCamp(OperationalActivityType p1)
	{
		if (ActivityCampMapTask.Instance != null && ActivityCampMapTask.Instance.State == Task.TaskState.Running)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(ActivityCampMapTask.CurrentActivityID());
			if (configDataOperationalActivityInfo != null)
			{
				return configDataOperationalActivityInfo.ActivityType == p1;
			}
		}
		return false;
	}

	public static bool CanStartWayPointEventWithOption(int p1, int p2, int p3, out int p4)
	{
		if (!GameStaticVar.gamePlayer._0024LXD(p1, p2, p3, out p4))
		{
			if (GameStaticVar.gamePlayer._0024mXD(p1, p2))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public static bool HaveEventInPath(List<int> p1)
	{
		if (p1.Count < 0)
		{
			return false;
		}
		for (int i = 0; i < p1.Count - 1; i++)
		{
			int happeningEventIdOnWayPoint = GetHappeningEventIdOnWayPoint(p1.get_Item(i));
			WayPointInfo wayPointInfo = GameStaticVar.gamePlayer._0024eXD(p1.get_Item(i));
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(happeningEventIdOnWayPoint);
			if (configDataWayPointEventInfo != null && !configDataWayPointEventInfo.FindPathSkip && wayPointInfo.m_state > WayPointState.Display)
			{
				return true;
			}
		}
		return false;
	}

	public static WorldEventOpenStrategyBase GetEventOpenStrategy()
	{
		ConfigDataWorldMapInfo curMapInfo = GetCurMapInfo();
		if (curMapInfo != null && curMapInfo.Type == WorldMapType.WorldMapType_StrangeMaze)
		{
			return m_openStrategyStrangemaze;
		}
		return m_openStrategyBase;
	}

	public static WorldWayPointEventInfo GetHappeningEventInfoOnWayPoint(int p1)
	{
		WorldWayPointEventInfo result = null;
		WorldEventOpenStrategyBase eventOpenStrategy = GetEventOpenStrategy();
		if (eventOpenStrategy != null)
		{
			result = eventOpenStrategy.GetHappeningEventInfoOnWayPoint(p1);
		}
		return result;
	}

	public static int GetHappeningEventIdOnWayPoint(int p1)
	{
		return GetHappeningEventInfoOnWayPoint(p1)?.EventId ?? 0;
	}

	public static int GetHappeningEventCountOnWayPoint(int p1)
	{
		int result = 0;
		WorldEventOpenStrategyBase eventOpenStrategy = GetEventOpenStrategy();
		if (eventOpenStrategy != null)
		{
			result = eventOpenStrategy.GetHappeningEventCountOnWayPoint(p1);
		}
		return result;
	}

	public static bool CanEventStart(IPointEvent p1)
	{
		bool result = false;
		WorldEventOpenStrategyBase eventOpenStrategy = GetEventOpenStrategy();
		if (eventOpenStrategy != null)
		{
			result = eventOpenStrategy.CanEventStart(p1);
		}
		return result;
	}

	public static int GetFirstWayPointId()
	{
		ConfigDataInitInfo configDataInitInfo = ConfigDataLoader.Instance.GetConfigDataInitInfo(1);
		if (configDataInitInfo != null)
		{
			return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataInitInfo.StartWorld).StartWayPoint;
		}
		return 0;
	}

	public static int GetFirstWayPointEventId()
	{
		return ConfigDataLoader.Instance.GetConfigDataInitInfo(1)?.StartWayPointEventId ?? 1;
	}

	public static int GetFirstXianJianEventId()
	{
		return ConfigDataLoader.Instance.GetConfigDataInitInfo(1)?.StartXiJianWayPointEventId ?? 0;
	}

	public static bool IsMatchWayPointEventCondition(int p1 = 0)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		if (p1 <= 0)
		{
			return true;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1);
		if (configDataWayPointEventInfo == null)
		{
			return true;
		}
		RepeatedField<ConditionInfo> unlockCondition = configDataWayPointEventInfo.UnlockCondition;
		int p2 = 1;
		return playerContext.GamePlayer._0024cQD(unlockCondition, out p2);
	}

	public static WorldChapterState GetChapterState(int p1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return WorldChapterState.Unlock;
		}
		return playerContext.GamePlayer._0024iXD(p1)?._0024WNE() ?? WorldChapterState.Unlock;
	}

	public static void GetMapGroupEventAndMonsterCount(int p1, ref int p2, ref int p3, ref int p4, ref int p5)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return;
		}
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
		if (configDataWorldMapInfo == null)
		{
			return;
		}
		ConfigDataWorldGroupInfo configDataWorldGroupInfo = ConfigDataLoader.Instance.GetConfigDataWorldGroupInfo(configDataWorldMapInfo.GroupId);
		if (configDataWorldGroupInfo == null)
		{
			return;
		}
		RepeatedField<int> battleEventProgress = configDataWorldGroupInfo.BattleEventProgress;
		RepeatedField<int> treasureBoxEventProgress = configDataWorldGroupInfo.TreasureBoxEventProgress;
		p2 = battleEventProgress.Count;
		p4 = treasureBoxEventProgress.Count;
		foreach (int item in battleEventProgress)
		{
			if (playerContext.GamePlayer._0024fXD(item))
			{
				p3++;
			}
		}
		foreach (int item2 in treasureBoxEventProgress)
		{
			if (playerContext.GamePlayer._0024fXD(item2))
			{
				p5++;
			}
		}
	}

	public static bool IsMapGroupBattleAndBoxEventComplete(int p1)
	{
		int p2 = 0;
		int p3 = 0;
		int p4 = 0;
		int p5 = 0;
		GetMapGroupEventAndMonsterCount(p1, ref p2, ref p3, ref p4, ref p5);
		if (p2 == p3 && p4 == p5)
		{
			return true;
		}
		return false;
	}

	public static int GetWorldMapIdByWayPointId(int p1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1);
		if (configDataWayPointInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter)?.WorldMapID ?? 0;
	}

	public static void HandlePlayerMoveError(int p1, int p2 = 0)
	{
		if (p1 == 2005)
		{
			BuyEnergyUITask.StartUITask();
		}
		else if (!IsMatchWayPointEventCondition(p2))
		{
			UnLockHintUITask.StartByWayPoint(p2);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
	}

	public static void HanleEnterLevelError(int p1)
	{
		if (p1 == 2005)
		{
			BuyEnergyUITask.StartUITask();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(p1);
		}
	}

	public static int GetShowCharIdBySlotType(Dictionary<int, CampSlotType> p1, CampSlotType p2)
	{
		int result = 0;
		if (p1.ContainsValue(p2))
		{
			foreach (KeyValuePair<int, CampSlotType> item in p1)
			{
				if (item.Value == p2)
				{
					result = item.Key;
				}
			}
		}
		return result;
	}

	public static void GetCharacterLst(ref List<int> p1, ref List<int> p2, ref bool p3)
	{
		if (GetCurMapInfo() != null)
		{
			if (GetCurMapInfo().Type == WorldMapType.WorldMapType_StrangeMaze)
			{
				GetCharacterLstInActivityMap(ref p1, ref p2);
				p3 = false;
			}
			else if (GetCurMapInfo().Type == WorldMapType.WorldMapType_XianJian && GetCharacterLstInActivityMap(ref p1, ref p2))
			{
				GetCharacterLstInActivityMap(ref p1, ref p2);
				p3 = false;
			}
			else if (GetCurMapInfo().Type == WorldMapType.WorldMapType_BaoQingTian)
			{
				GetCharacterLstInActivityMap(ref p1, ref p2);
				p3 = false;
			}
			else
			{
				GetCharacterLstInWorld(ref p1, ref p2);
				p3 = true;
			}
		}
	}

	private static bool GetCharacterLstInStrangeMaze(ref List<int> p1, ref List<int> p2)
	{
		p1.Clear();
		p2.Clear();
		if (GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024fXD(8011000))
		{
			p1 = new List<int> { 100100700, 100114500, 100111300, 0, 0 };
			p2 = new List<int> { 0, 0, 111301, 0, 0 };
		}
		else
		{
			p1 = new List<int> { 100100700, 0, 100111300, 0, 0 };
			p2 = new List<int> { 0, 0, 111301, 0, 0 };
		}
		return true;
	}

	private static bool GetCharacterLstInActivityMap(ref List<int> p1, ref List<int> p2)
	{
		p1.Clear();
		p2.Clear();
		int p3 = GameStaticVar.gamePlayer._0024mED();
		RepeatedField<int> showStageEventId = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p3).ShowStageEventId;
		if (showStageEventId.Count == 0)
		{
			Debug.LogError("in GetCharacterLstInActivityMap, eventList is zero !");
			return false;
		}
		int num = 0;
		foreach (int item in showStageEventId)
		{
			if (GameStaticVar.gamePlayer._0024fXD(item))
			{
				num = item;
			}
		}
		num = ((num != 0) ? num : showStageEventId.get_Item(0));
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num);
		if (configDataWayPointEventInfo == null)
		{
			Debug.LogError("in GetCharacterLstInXianJian, confEvent error !");
			return false;
		}
		if (configDataWayPointEventInfo.ShowStageCharId.Count == 0)
		{
			Debug.LogWarning("showEventId, ShowStageCharId is zero ! ", num);
			return false;
		}
		p2.AddRange(configDataWayPointEventInfo.ShowStageCharId);
		foreach (int item2 in p2)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(item2);
			if (configDataCharacterShowInfo != null)
			{
				p1.Add(configDataCharacterShowInfo.OwnerCharId);
			}
			else
			{
				p1.Add(0);
			}
		}
		return true;
	}

	private static void GetCharacterLstInWorld(ref List<int> p1, ref List<int> p2)
	{
		p1.Clear();
		List<int> collection = new List<int> { 0, 0, 0, 0, 0 };
		p2 = new List<int> { 0, 0, 0, 0, 0 };
		p1.AddRange(collection);
		Dictionary<int, CampSlotType> showCharacters = CampMapTask.ShowCharacters;
		if (showCharacters.Count > 0)
		{
			p1.set_Item(0, GetShowCharIdBySlotType(showCharacters, CampSlotType.CampSlotType_ALiang));
			p1.set_Item(1, GetShowCharIdBySlotType(showCharacters, CampSlotType.CampSlotType_YuXi));
			p1.set_Item(2, GetShowCharIdBySlotType(showCharacters, CampSlotType.CampSlotType_YiYi));
			foreach (KeyValuePair<int, CampSlotType> item in showCharacters)
			{
				if ((item.Value == CampSlotType.CampSlotType_MainRole || item.Value == CampSlotType.CampSlotType_Common) && (p1.get_Item(3) == 0 || p1.get_Item(4) == 0))
				{
					if (p1.get_Item(3) == 0)
					{
						p1.set_Item(3, item.Key);
					}
					else
					{
						p1.set_Item(4, item.Key);
					}
				}
			}
			if (p1.get_Item(3) == 0)
			{
				p1.set_Item(3, GetBattleComposeInfo(p1));
			}
			if (p1.get_Item(4) == 0)
			{
				p1.set_Item(4, GetBattleComposeInfo(p1));
			}
			ChangeFirst(p1);
		}
		else
		{
			GetCharacterNoCamp(ref p1);
			ChangeFirst(p1);
		}
	}

	private static void ChangeFirst(List<int> p1)
	{
		int num = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024YjD();
		if (num == 100100200)
		{
			num = 100100000;
		}
		for (int i = 0; i < 3; i++)
		{
			if (num == p1.get_Item(i))
			{
				int value = p1.get_Item(0);
				p1.set_Item(0, num);
				p1.set_Item(i, value);
				break;
			}
		}
	}

	private static int GetBattleComposeInfo(List<int> p1)
	{
		IEnumerable<IStaticActor> enumerable = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024SnD();
		int num = 0;
		int num2 = 0;
		foreach (IStaticActor item in enumerable)
		{
			int num3 = item._0024IJC();
			if (!p1.Contains(num3))
			{
				int num4 = item._0024AKC();
				if (num4 > num2)
				{
					num = num3;
					num2 = num4;
				}
				else if (num4 == num2 && num3 < num)
				{
					num = num3;
				}
			}
		}
		return num;
	}

	private static void GetCharacterNoCamp(ref List<int> p1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int p2 = 0;
		Dictionary<int, ConfigDataCharacterRefreshInCamp> allConfigDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetAllConfigDataCharacterRefreshInCamp();
		foreach (KeyValuePair<int, ConfigDataCharacterRefreshInCamp> item in allConfigDataCharacterRefreshInCamp)
		{
			CampSlotType validCampSlotType = item.Value.ValidCampSlotType;
			if (validCampSlotType != CampSlotType.CampSlotType_MainRole && validCampSlotType != CampSlotType.CampSlotType_ALiang && validCampSlotType != CampSlotType.CampSlotType_YiYi && validCampSlotType != CampSlotType.CampSlotType_YuXi)
			{
				continue;
			}
			List<int> characterID = item.Value.CharacterID;
			if (!playerContext.GamePlayer._0024zmD(item.Key, out p2))
			{
				continue;
			}
			foreach (int item2 in characterID)
			{
				ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(item2);
				if (p1.Contains(configDataCharacterInCamp.CharacterID) || ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInCamp.CharacterID) == null)
				{
					continue;
				}
				int characterID2 = configDataCharacterInCamp.CharacterID;
				switch (validCampSlotType)
				{
				case CampSlotType.CampSlotType_ALiang:
					p1.set_Item(0, characterID2);
					continue;
				case CampSlotType.CampSlotType_YuXi:
					p1.set_Item(1, characterID2);
					continue;
				case CampSlotType.CampSlotType_YiYi:
					p1.set_Item(2, characterID2);
					continue;
				}
				if (p1.get_Item(3) == 0)
				{
					p1.set_Item(3, characterID2);
				}
				else
				{
					p1.set_Item(4, characterID2);
				}
			}
		}
		foreach (KeyValuePair<int, ConfigDataCharacterRefreshInCamp> item3 in allConfigDataCharacterRefreshInCamp)
		{
			if (item3.Value.ValidCampSlotType == CampSlotType.CampSlotType_MainRole)
			{
				continue;
			}
			RepeatedField<int> characterID3 = item3.Value.CharacterID;
			bool flag = playerContext.GamePlayer._0024zmD(item3.Key, out p2);
			foreach (int item4 in characterID3)
			{
				ConfigDataCharacterInCamp configDataCharacterInCamp2 = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(item4);
				if (flag && !p1.Contains(configDataCharacterInCamp2.CharacterID) && ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInCamp2.CharacterID) != null)
				{
					int characterID4 = configDataCharacterInCamp2.CharacterID;
					if (p1.get_Item(3) == 0)
					{
						p1.set_Item(3, characterID4);
					}
					else
					{
						p1.set_Item(4, characterID4);
					}
				}
			}
		}
	}

	public static bool CheckXianJianOpen()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_XianJian);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(currServerTime))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityNotOpen));
			return false;
		}
		return true;
	}

	public static bool CheckQianNvOpen()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_QianNv);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024ike(currServerTime))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityNotOpen));
			return false;
		}
		return true;
	}
}
