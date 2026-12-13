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

	public static string GetWayPointResByType(WayPointType _1, int _1 = 0)
	{
		if (_1 == WayPointType.WayPointType_Event || _1 == WayPointType.WayPointType_Fortuitous || _1 == WayPointType.WayPointType_Mirror)
		{
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
			if (configDataWorldMapInfo != null && configDataWorldMapInfo.Type == WorldMapType.WorldMapType_StrangeMaze)
			{
				return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/SmallCity02.prefab";
			}
			return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/SmallCity.prefab";
		}
		return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/EmptyCity.prefab";
	}

	public static string GetScenarioResByType(ConfigDataWorldMapInfo _1)
	{
		if (_1.Type == WorldMapType.WorldMapType_XianJian)
		{
			return "Assets/GameProject/RuntimeAssets/Scenes/WorldMap/World/Prefab/MainGameIcon_01.prefab";
		}
		if (_1.Type == WorldMapType.WorldMapType_BaoQingTian)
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
		int num = playerContext.GamePlayer._0024kDD();
		return ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num);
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

	public static bool IsWorldMapByType(WorldMapType _1)
	{
		if (_1 != WorldMapType.WorldMapType_Normal && _1 != WorldMapType.WorldMapType_Ghostdom)
		{
			return _1 == WorldMapType.WorldMapType_NewNormal;
		}
		return true;
	}

	public static int GetWorldMapIdByType(WorldMapType _1)
	{
		foreach (KeyValuePair<int, ConfigDataWorldMapInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWorldMapInfo())
		{
			if (item.Value.Type == _1)
			{
				return item.Value.ID;
			}
		}
		return 0;
	}

	public static ConfigDataWorldMapInfo GetWorldMapInfoByType(WorldMapType _1)
	{
		int worldMapIdByType = GetWorldMapIdByType(_1);
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(worldMapIdByType);
		if (configDataWorldMapInfo == null)
		{
			Debug.LogError("in ConfigDataWorldMapInfo, conf Error !");
			return null;
		}
		return configDataWorldMapInfo;
	}

	public static ConfigDataWorldMapInfo GetWorldMapInfoByEvent(ConfigDataWayPointEventInfo _1)
	{
		int wayPointId = _1.GetWayPointId();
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

	public static void DestroyScene(bool _1, bool _1 = true)
	{
		Action action = () =>
		{
			CampMapTask.StopTask();
			WorldMapTask.StopTask();
			ResourceManager.Instance.UnloadUnusedAssets();
			CommonUITask.Instance.EnterBattleState();
		};
		if (_1)
		{
			LoadingUITask.StopLoadingUITask();
		}
		if (_1)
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

	public static void DestroySceneByUITaskWithFade<T>(out Action _1, Action _1 = null, float _1 = 0f, float _1 = 0f) where T : UITask
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
		{
			DestroyScene(false, true);
			if (_1 != null)
			{
				_1();
			}
		}, FadeStyle.Black, _1, _1);
		_1 = () =>
		{
			UIUtility.UITaskLoadAllResCompleted(typeof(T));
		};
	}

	public static void CreateCampScene(Action _1, bool _1, bool _1 = true)
	{
		Func<bool> func = () =>
		{
			if (_1)
			{
				Singleton<GuideManager>.Instance.DisableTriggerCampGuide(_1: false);
			}
			if (_1 && CampMapTask.Instance != null && CampMapTask.Instance.m_mapUITask != null)
			{
				CampMapTask.Instance.m_mapUITask.Pause();
			}
			if (_1 != null)
			{
				_1();
			}
			return true;
		};
		Singleton<GuideManager>.Instance.DisableTriggerCampGuide(_1);
		CommonUITask.Instance.EnterCamp(func);
	}

	public static bool CheckCurrentActivityCamp(OperationalActivityType _1)
	{
		if (ActivityCampMapTask.Instance != null && ActivityCampMapTask.Instance.State == Task.TaskState.Running)
		{
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(ActivityCampMapTask.CurrentActivityID());
			if (configDataOperationalActivityInfo != null)
			{
				return configDataOperationalActivityInfo.ActivityType == _1;
			}
		}
		return false;
	}

	public static bool CanStartWayPointEventWithOption(int _1, int _1, int _1, out int _1)
	{
		if (!GameStaticVar.gamePlayer._0024JWD(_1, _1, _1, out _1))
		{
			if (GameStaticVar.gamePlayer._0024kWD(_1, _1))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public static bool HaveEventInPath(List<int> _1)
	{
		if (_1.Count < 0)
		{
			return false;
		}
		for (int i = 0; i < _1.Count - 1; i++)
		{
			int happeningEventIdOnWayPoint = GetHappeningEventIdOnWayPoint(_1.get_Item(i));
			WayPointInfo wayPointInfo = GameStaticVar.gamePlayer._0024cWD(_1.get_Item(i));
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

	public static WorldWayPointEventInfo GetHappeningEventInfoOnWayPoint(int _1)
	{
		WorldWayPointEventInfo result = null;
		WorldEventOpenStrategyBase eventOpenStrategy = GetEventOpenStrategy();
		if (eventOpenStrategy != null)
		{
			result = eventOpenStrategy.GetHappeningEventInfoOnWayPoint(_1);
		}
		return result;
	}

	public static int GetHappeningEventIdOnWayPoint(int _1)
	{
		return GetHappeningEventInfoOnWayPoint(_1)?.EventId ?? 0;
	}

	public static int GetHappeningEventCountOnWayPoint(int _1)
	{
		int result = 0;
		WorldEventOpenStrategyBase eventOpenStrategy = GetEventOpenStrategy();
		if (eventOpenStrategy != null)
		{
			result = eventOpenStrategy.GetHappeningEventCountOnWayPoint(_1);
		}
		return result;
	}

	public static bool CanEventStart(IPointEvent _1)
	{
		bool result = false;
		WorldEventOpenStrategyBase eventOpenStrategy = GetEventOpenStrategy();
		if (eventOpenStrategy != null)
		{
			result = eventOpenStrategy.CanEventStart(_1);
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

	public static bool IsMatchWayPointEventCondition(int _1 = 0)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return false;
		}
		if (_1 <= 0)
		{
			return true;
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1);
		if (configDataWayPointEventInfo == null)
		{
			return true;
		}
		RepeatedField<ConditionInfo> unlockCondition = configDataWayPointEventInfo.UnlockCondition;
		int _2 = 1;
		return playerContext.GamePlayer._0024aPD(unlockCondition, out _2);
	}

	public static WorldChapterState GetChapterState(int _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return WorldChapterState.Unlock;
		}
		return playerContext.GamePlayer._0024gWD(_1)?._0024fME() ?? WorldChapterState.Unlock;
	}

	public static void GetMapGroupEventAndMonsterCount(int _1, ref int _1, ref int _1, ref int _1, ref int _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext == null)
		{
			return;
		}
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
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
		_1 = battleEventProgress.Count;
		_1 = treasureBoxEventProgress.Count;
		foreach (int item in battleEventProgress)
		{
			if (playerContext.GamePlayer._0024dWD(item))
			{
				_1++;
			}
		}
		foreach (int item2 in treasureBoxEventProgress)
		{
			if (playerContext.GamePlayer._0024dWD(item2))
			{
				_1++;
			}
		}
	}

	public static bool IsMapGroupBattleAndBoxEventComplete(int _1)
	{
		int _2 = 0;
		int _3 = 0;
		int _4 = 0;
		int _5 = 0;
		GetMapGroupEventAndMonsterCount(_1, ref _2, ref _3, ref _4, ref _5);
		if (_2 == _3 && _4 == _5)
		{
			return true;
		}
		return false;
	}

	public static int GetWorldMapIdByWayPointId(int _1)
	{
		ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1);
		if (configDataWayPointInfo == null)
		{
			return 0;
		}
		return ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter)?.WorldMapID ?? 0;
	}

	public static void HandlePlayerMoveError(int _1, int _1 = 0)
	{
		if (_1 == 2005)
		{
			BuyEnergyUITask.StartUITask();
		}
		else if (!IsMatchWayPointEventCondition(_1))
		{
			UnLockHintUITask.StartByWayPoint(_1);
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
	}

	public static void HanleEnterLevelError(int _1)
	{
		if (_1 == 2005)
		{
			BuyEnergyUITask.StartUITask();
		}
		else
		{
			CommonUtility.ShowErrorCodeStringInfo(_1);
		}
	}

	public static int GetShowCharIdBySlotType(Dictionary<int, CampSlotType> _1, CampSlotType _1)
	{
		int result = 0;
		if (_1.ContainsValue(_1))
		{
			foreach (KeyValuePair<int, CampSlotType> item in _1)
			{
				if (item.Value == _1)
				{
					result = item.Key;
				}
			}
		}
		return result;
	}

	public static void GetCharacterLst(ref List<int> _1, ref List<int> _1, ref bool _1)
	{
		if (GetCurMapInfo() != null)
		{
			if (GetCurMapInfo().Type == WorldMapType.WorldMapType_StrangeMaze)
			{
				GetCharacterLstInActivityMap(ref _1, ref _1);
				_1 = false;
			}
			else if (GetCurMapInfo().Type == WorldMapType.WorldMapType_XianJian && GetCharacterLstInActivityMap(ref _1, ref _1))
			{
				GetCharacterLstInActivityMap(ref _1, ref _1);
				_1 = false;
			}
			else if (GetCurMapInfo().Type == WorldMapType.WorldMapType_BaoQingTian)
			{
				GetCharacterLstInActivityMap(ref _1, ref _1);
				_1 = false;
			}
			else
			{
				GetCharacterLstInWorld(ref _1, ref _1);
				_1 = true;
			}
		}
	}

	private static bool GetCharacterLstInStrangeMaze(ref List<int> _1, ref List<int> _1)
	{
		_1.Clear();
		_1.Clear();
		if (GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024dWD(8011000))
		{
			_1 = new List<int> { 100100700, 100114500, 100111300, 0, 0 };
			_1 = new List<int> { 0, 0, 111301, 0, 0 };
		}
		else
		{
			_1 = new List<int> { 100100700, 0, 100111300, 0, 0 };
			_1 = new List<int> { 0, 0, 111301, 0, 0 };
		}
		return true;
	}

	private static bool GetCharacterLstInActivityMap(ref List<int> _1, ref List<int> _1)
	{
		_1.Clear();
		_1.Clear();
		int num = GameStaticVar.gamePlayer._0024kDD();
		RepeatedField<int> showStageEventId = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(num).ShowStageEventId;
		if (showStageEventId.Count == 0)
		{
			Debug.LogError("in GetCharacterLstInActivityMap, eventList is zero !");
			return false;
		}
		int num2 = 0;
		foreach (int item in showStageEventId)
		{
			if (GameStaticVar.gamePlayer._0024dWD(item))
			{
				num2 = item;
			}
		}
		num2 = ((num2 != 0) ? num2 : showStageEventId.get_Item(0));
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num2);
		if (configDataWayPointEventInfo == null)
		{
			Debug.LogError("in GetCharacterLstInXianJian, confEvent error !");
			return false;
		}
		if (configDataWayPointEventInfo.ShowStageCharId.Count == 0)
		{
			Debug.LogWarning("showEventId, ShowStageCharId is zero ! ", num2);
			return false;
		}
		_1.AddRange(configDataWayPointEventInfo.ShowStageCharId);
		foreach (int item2 in _1)
		{
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(item2);
			if (configDataCharacterShowInfo != null)
			{
				_1.Add(configDataCharacterShowInfo.OwnerCharId);
			}
			else
			{
				_1.Add(0);
			}
		}
		return true;
	}

	private static void GetCharacterLstInWorld(ref List<int> _1, ref List<int> _1)
	{
		_1.Clear();
		List<int> collection = new List<int> { 0, 0, 0, 0, 0 };
		_1 = new List<int> { 0, 0, 0, 0, 0 };
		_1.AddRange(collection);
		Dictionary<int, CampSlotType> showCharacters = CampMapTask.ShowCharacters;
		if (showCharacters.Count > 0)
		{
			_1.set_Item(0, GetShowCharIdBySlotType(showCharacters, CampSlotType.CampSlotType_ALiang));
			_1.set_Item(1, GetShowCharIdBySlotType(showCharacters, CampSlotType.CampSlotType_YuXi));
			_1.set_Item(2, GetShowCharIdBySlotType(showCharacters, CampSlotType.CampSlotType_YiYi));
			foreach (KeyValuePair<int, CampSlotType> item in showCharacters)
			{
				if ((item.Value == CampSlotType.CampSlotType_MainRole || item.Value == CampSlotType.CampSlotType_Common) && (_1.get_Item(3) == 0 || _1.get_Item(4) == 0))
				{
					if (_1.get_Item(3) == 0)
					{
						_1.set_Item(3, item.Key);
					}
					else
					{
						_1.set_Item(4, item.Key);
					}
				}
			}
			if (_1.get_Item(3) == 0)
			{
				_1.set_Item(3, GetBattleComposeInfo(_1));
			}
			if (_1.get_Item(4) == 0)
			{
				_1.set_Item(4, GetBattleComposeInfo(_1));
			}
			ChangeFirst(_1);
		}
		else
		{
			GetCharacterNoCamp(ref _1);
			ChangeFirst(_1);
		}
	}

	private static void ChangeFirst(List<int> _1)
	{
		int num = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024WiD();
		if (num == 100100200)
		{
			num = 100100000;
		}
		for (int i = 0; i < 3; i++)
		{
			if (num == _1.get_Item(i))
			{
				int value = _1.get_Item(0);
				_1.set_Item(0, num);
				_1.set_Item(i, value);
				break;
			}
		}
	}

	private static int GetBattleComposeInfo(List<int> _1)
	{
		IEnumerable<IStaticActor> enumerable = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().GamePlayer._0024QmD();
		int num = 0;
		int num2 = 0;
		foreach (IStaticActor item in enumerable)
		{
			int num3 = item._0024MIC();
			if (!_1.Contains(num3))
			{
				int num4 = item._0024dJC();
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

	private static void GetCharacterNoCamp(ref List<int> _1)
	{
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		int _2 = 0;
		Dictionary<int, ConfigDataCharacterRefreshInCamp> allConfigDataCharacterRefreshInCamp = ConfigDataLoader.Instance.GetAllConfigDataCharacterRefreshInCamp();
		foreach (KeyValuePair<int, ConfigDataCharacterRefreshInCamp> item in allConfigDataCharacterRefreshInCamp)
		{
			CampSlotType validCampSlotType = item.Value.ValidCampSlotType;
			if (validCampSlotType != CampSlotType.CampSlotType_MainRole && validCampSlotType != CampSlotType.CampSlotType_ALiang && validCampSlotType != CampSlotType.CampSlotType_YiYi && validCampSlotType != CampSlotType.CampSlotType_YuXi)
			{
				continue;
			}
			List<int> characterID = item.Value.CharacterID;
			if (!playerContext.GamePlayer._0024xlD(item.Key, out _2))
			{
				continue;
			}
			foreach (int item2 in characterID)
			{
				ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(item2);
				if (_1.Contains(configDataCharacterInCamp.CharacterID) || ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInCamp.CharacterID) == null)
				{
					continue;
				}
				int characterID2 = configDataCharacterInCamp.CharacterID;
				switch (validCampSlotType)
				{
				case CampSlotType.CampSlotType_ALiang:
					_1.set_Item(0, characterID2);
					continue;
				case CampSlotType.CampSlotType_YuXi:
					_1.set_Item(1, characterID2);
					continue;
				case CampSlotType.CampSlotType_YiYi:
					_1.set_Item(2, characterID2);
					continue;
				}
				if (_1.get_Item(3) == 0)
				{
					_1.set_Item(3, characterID2);
				}
				else
				{
					_1.set_Item(4, characterID2);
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
			bool flag = playerContext.GamePlayer._0024xlD(item3.Key, out _2);
			foreach (int item4 in characterID3)
			{
				ConfigDataCharacterInCamp configDataCharacterInCamp2 = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(item4);
				if (flag && !_1.Contains(configDataCharacterInCamp2.CharacterID) && ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInCamp2.CharacterID) != null)
				{
					int characterID4 = configDataCharacterInCamp2.CharacterID;
					if (_1.get_Item(3) == 0)
					{
						_1.set_Item(3, characterID4);
					}
					else
					{
						_1.set_Item(4, characterID4);
					}
				}
			}
		}
	}

	public static bool CheckXianJianOpen()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_XianJian);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(currServerTime))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityNotOpen));
			return false;
		}
		return true;
	}

	public static bool CheckQianNvOpen()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_QianNv);
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024tIe(currServerTime))
		{
			TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityNotOpen));
			return false;
		}
		return true;
	}
}
