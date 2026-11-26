using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Azur.StatisticPoint;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using LitJson;
using MJUnionSDK;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticPointManager : BasePlay<EStatisticPointEvent>
{
	private static Dictionary<string, IStatistic> m_DicLog = new Dictionary<string, IStatistic>();

	public string servetId = string.Empty;

	public string nodeId = string.Empty;

	private bool _gameActOnTop;

	private bool _dungeonEntrustOnTop;

	private int SysHeartUpdateEvent;

	private const float UI_STACK_REPORT_INTERVAL = 60f;

	private double _lastUiStackReportTime;

	private bool _uiStackReportUpdateRegistered;

	private Action _onGameStoreEnterGame;

	protected override void OnCreate()
	{
		base.OnCreate();
		ExternalManager.AddEvent(EExternalEventType.BattleEnter, OnBattleEnter);
		ExternalManager.AddEvent(EExternalEventType.BattleExit, OnBattleExit);
		ExternalManager.AddEvent(EExternalEventType.ChallengeEnter, OnChallengeEnter);
		ExternalManager.AddEvent(EExternalEventType.ChallengeExit, OnChallengeExit);
		ExternalManager.AddEvent(EExternalEventType.PetFightStart, OnPetFightStart);
		ExternalManager.AddEvent(EExternalEventType.PetFightEnd, OnPetFightEnd);
		ExternalManager.AddEvent(EExternalEventType.PetHomeEnter, OnPetHomeEnter);
		ExternalManager.AddEvent(EExternalEventType.PetHomeExit, OnPetHomeExit);
		RegisterEvent(EStatisticPointEvent.EPetPuzzle, OnPetPuzzle);
		RegisterEvent(EStatisticPointEvent.EStoryTextOption, OnStoryTextOption);
		RegisterEvent(EStatisticPointEvent.ECameraSettings, OnCameraSettings);
		RegisterEvent(EStatisticPointEvent.EGraphicsSettings, OnGraphicsSettings);
		RegisterEvent(EStatisticPointEvent.EResourceDownload, OnResourceDownload);
		RegisterEvent(EStatisticPointEvent.ESceneLoading, OnSceneLoading);
		RegisterEvent(EStatisticPointEvent.EMailURLJump, OnMailURLJump);
		RegisterEvent(EStatisticPointEvent.EPerformanceData, OnPerformanceData);
		RegisterEvent(EStatisticPointEvent.EHomeCenter, OnHomeCenter);
		RegisterEvent(EStatisticPointEvent.EPamiLetterClick, OnPamiLetterClick);
		RegisterEvent(EStatisticPointEvent.EEnterMall, OnEnterMall);
		RegisterEvent(EStatisticPointEvent.ERedirect, OnRedirect);
		RegisterEvent(EStatisticPointEvent.EClientKeyboard, OnClientKeyboard);
		RegisterEvent(EStatisticPointEvent.EShare, OnShare);
		RegisterEvent(EStatisticPointEvent.EShareActivity, OnShareActivity);
		RegisterEvent(EStatisticPointEvent.EShareGacha, OnShareGacha);
		RegisterEvent(EStatisticPointEvent.EWeaponRecommend, OnWeaponRecommend);
		RegisterEvent(EStatisticPointEvent.EMainPage2, OnMainPage2);
		RegisterEvent(EStatisticPointEvent.EHomeDormFurnitureInteract, OnHomeDormFurnitureInteract);
		RegisterEvent(EStatisticPointEvent.EHomeDormFurnitureStocking, OnHomeDormFurnitureStocking);
		RegisterEvent(EStatisticPointEvent.EXiaoyuSession, OnXiaoyuSession);
		RegisterEvent(EStatisticPointEvent.EShopRecommendJumpClick, OnShopRecommndJumpClick);
		RegisterEvent(EStatisticPointEvent.EGamepadConnect, OnGamepadConnectSession);
		RegisterEvent(EStatisticPointEvent.EGamepadDuration, OnGamepadDurationSession);
		RegisterEvent(EStatisticPointEvent.EActivityQuickUnlock, OnActivityQuickUnlock);
		RegisterEvent(EStatisticPointEvent.EPatchEnterGame, OnPackageGame);
		RegisterEvent(EStatisticPointEvent.ERechargeClick, OnRechargeClickMall);
		RegisterEvent(EStatisticPointEvent.ERechargeStart, OnRechargeStartMall);
		RegisterEvent(EStatisticPointEvent.ERechargeReceive, OnRechargeReceiveMall);
		RegisterEvent(EStatisticPointEvent.ERechargeDeliver, OnRechargeDeliverMall);
		RegisterEvent(EStatisticPointEvent.ERoleFaceRcmd, OnRoleFaceRcmd);
		RegisterEvent(EStatisticPointEvent.ESdkTriggerPage, OnSdkTriggerPage);
		RegisterEvent(EStatisticPointEvent.EXiaoyuClick, OnXiaoyuClick);
		RegisterEvent(EStatisticPointEvent.EQiandaiClick, OnQiandaiClick);
		MJSDKManager.OnShowWeixinMiniPrograms -= OnShowWeixinMiniPrograms;
		MJSDKManager.OnShowWeixinMiniPrograms += OnShowWeixinMiniPrograms;
		UIManager.RegisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		_onGameStoreEnterGame = OnGameStoreEnterGame;
		LuaTable gameStore = LuaShitManager.GameStore;
		if (gameStore != null)
		{
			gameStore.DoAction("listenCallFunc", "gameStore_enterGame", _onGameStoreEnterGame);
		}
		TryStartUiStackReportUpdate();
	}

	public static T GetBusinessPoint<T>(string eventName) where T : class, IStatistic, new()
	{
		if (!m_DicLog.ContainsKey(eventName))
		{
			m_DicLog.set_Item(eventName, (IStatistic)new T());
		}
		return m_DicLog.get_Item(eventName) as T;
	}

	public static void ToPointLogEvent<T>(string eventName, T vars) where T : IStatistic
	{
		StatisticBase statisticBase = ClassManager.Get<StatisticBase>();
		if (!m_DicLog.ContainsKey(eventName) && vars != null)
		{
			m_DicLog.set_Item(eventName, (IStatistic)vars);
		}
		statisticBase.InitData(eventName);
		ToPoint(eventName, statisticBase, vars);
		ClassManager.Free(statisticBase);
	}

	public static void ToPointLogEvent<T>(string eventName, VarList vars) where T : class, IStatistic, new()
	{
		StatisticBase statisticBase = ClassManager.Get<StatisticBase>();
		T val = new T();
		val.SetVarData(vars);
		statisticBase.InitData(eventName);
		ToPoint(eventName, statisticBase, val);
		ClassManager.Free(statisticBase);
	}

	public static void ToPointLogChannelsEvent(string eventName, string eventAlias = "")
	{
		var customObj = new
		{
			channels = new
			{
				AppsFlyer = new
				{
					event_alias = eventAlias
				},
				Firebase = new
				{
					event_alias = eventAlias
				}
			}
		};
		ToPoint(eventName, null, null, customObj);
	}

	public static void ToPointLogChannelsEvent<T>(string eventName, T customData, string eventAlias = "") where T : IStatistic
	{
		var customObj = new
		{
			channels = new
			{
				AppsFlyer = new
				{
					event_alias = eventAlias,
					custom_data = customData
				},
				Firebase = new
				{
					event_alias = eventAlias,
					custom_data = customData
				}
			}
		};
		ToPoint(eventName, null, null, customObj);
	}

	public void DispatchMainPage2(string pageName, int type, string param)
	{
		if (!Macro.IsBattleSimulator)
		{
			Dispatch(EStatisticPointEvent.EMainPage2, VarList.Get() < pageName < type < param < string.Empty);
		}
	}

	public void LogFunnelEvent(string eventName)
	{
		StatisticPointMgr.LogFunnelEvent(eventName);
	}

	protected override void OnDispose()
	{
		UnregisterEvent(EStatisticPointEvent.EPetPuzzle, OnPetPuzzle);
		UnregisterEvent(EStatisticPointEvent.EStoryTextOption, OnStoryTextOption);
		UnregisterEvent(EStatisticPointEvent.ECameraSettings, OnCameraSettings);
		UnregisterEvent(EStatisticPointEvent.EGraphicsSettings, OnGraphicsSettings);
		UnregisterEvent(EStatisticPointEvent.EResourceDownload, OnResourceDownload);
		UnregisterEvent(EStatisticPointEvent.ESceneLoading, OnSceneLoading);
		UnregisterEvent(EStatisticPointEvent.EMailURLJump, OnMailURLJump);
		UnregisterEvent(EStatisticPointEvent.EPerformanceData, OnPerformanceData);
		UnregisterEvent(EStatisticPointEvent.EHomeCenter, OnHomeCenter);
		UnregisterEvent(EStatisticPointEvent.EPamiLetterClick, OnPamiLetterClick);
		UnregisterEvent(EStatisticPointEvent.EEnterMall, OnEnterMall);
		UnregisterEvent(EStatisticPointEvent.ERedirect, OnRedirect);
		UnregisterEvent(EStatisticPointEvent.EClientKeyboard, OnClientKeyboard);
		UnregisterEvent(EStatisticPointEvent.EShare, OnShare);
		UnregisterEvent(EStatisticPointEvent.EShareActivity, OnShareActivity);
		UnregisterEvent(EStatisticPointEvent.EShareGacha, OnShareGacha);
		UnregisterEvent(EStatisticPointEvent.EWeaponRecommend, OnWeaponRecommend);
		UnregisterEvent(EStatisticPointEvent.EMainPage2, OnMainPage2);
		UnregisterEvent(EStatisticPointEvent.EMultiPlayerCityChange, OnMultiPlayerCityChange);
		UnregisterEvent(EStatisticPointEvent.EMultiPlayerCityLineChange, OnMultiPlayerLineChange);
		UnregisterEvent(EStatisticPointEvent.EHomeDormFurnitureInteract, OnHomeDormFurnitureInteract);
		UnregisterEvent(EStatisticPointEvent.EXiaoyuSession, OnXiaoyuSession);
		UnregisterEvent(EStatisticPointEvent.EHomeDormFurnitureStocking, OnHomeDormFurnitureStocking);
		UnregisterEvent(EStatisticPointEvent.EGamepadConnect, OnGamepadConnectSession);
		UnregisterEvent(EStatisticPointEvent.EGamepadDuration, OnGamepadDurationSession);
		UnregisterEvent(EStatisticPointEvent.EActivityQuickUnlock, OnActivityQuickUnlock);
		UnregisterEvent(EStatisticPointEvent.EPatchEnterGame, OnPackageGame);
		UnregisterEvent(EStatisticPointEvent.EShopRecommendJumpClick, OnShopRecommndJumpClick);
		ExternalManager.RemoveEvent(EExternalEventType.BattleEnter, OnBattleEnter);
		ExternalManager.RemoveEvent(EExternalEventType.BattleExit, OnBattleExit);
		ExternalManager.RemoveEvent(EExternalEventType.ChallengeEnter, OnChallengeEnter);
		ExternalManager.RemoveEvent(EExternalEventType.ChallengeExit, OnChallengeExit);
		ExternalManager.RemoveEvent(EExternalEventType.PetFightStart, OnPetFightStart);
		ExternalManager.RemoveEvent(EExternalEventType.PetFightEnd, OnPetFightEnd);
		ExternalManager.RemoveEvent(EExternalEventType.PetHomeEnter, OnPetHomeEnter);
		ExternalManager.RemoveEvent(EExternalEventType.PetHomeExit, OnPetHomeExit);
		UnregisterEvent(EStatisticPointEvent.ERechargeClick, OnRechargeClickMall);
		UnregisterEvent(EStatisticPointEvent.ERechargeStart, OnRechargeStartMall);
		UnregisterEvent(EStatisticPointEvent.ERechargeReceive, OnRechargeReceiveMall);
		UnregisterEvent(EStatisticPointEvent.ERechargeDeliver, OnRechargeDeliverMall);
		UnregisterEvent(EStatisticPointEvent.ERoleFaceRcmd, OnRoleFaceRcmd);
		UnregisterEvent(EStatisticPointEvent.ESdkTriggerPage, OnSdkTriggerPage);
		UnregisterEvent(EStatisticPointEvent.EXiaoyuClick, OnXiaoyuClick);
		UnregisterEvent(EStatisticPointEvent.EQiandaiClick, OnQiandaiClick);
		MJSDKManager.OnShowWeixinMiniPrograms -= OnShowWeixinMiniPrograms;
		UIManager.UnregisterEvent(EUIStatus.PreOpen, OnPagePreOpen);
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		StopUiStackReportUpdate();
		if (_onGameStoreEnterGame != null)
		{
			LuaTable gameStore = LuaShitManager.GameStore;
			if (gameStore != null)
			{
				gameStore.DoAction("unListenCallFunc", "gameStore_enterGame", _onGameStoreEnterGame);
			}
			_onGameStoreEnterGame = null;
		}
		m_DicLog.Clear();
	}

	private static void ToPoint(string eventName, object baseObj, object eventObj, object customObj = null)
	{
		StatisticPointMgr.LogEvent(eventName, baseObj, eventObj, customObj);
	}

	private void OnPetPuzzle(EStatisticPointEvent id, VarList args)
	{
		int actType = args.GetInt(0);
		int num = args.GetInt(1);
		int num2 = args.GetInt(2);
		ulong num3 = args.GetUlong(3);
		RelativeTransform obj = args.GetObject(4) as RelativeTransform;
		int num4 = args.GetInt(5);
		Vector3 position = obj.position;
		Vector3 position2 = obj.position;
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (!(EntityManager.ControllingHeroEntity.entity is HeroEntity heroEntity))
		{
			return;
		}
		if (num4 > 0)
		{
			PlayableUnit unit = AzurWorld.PlayableUnitMgr.GetUnit(num4);
			if (unit == null)
			{
				return;
			}
			position2 = unit.Pos;
		}
		else
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(num);
			if (worldMapUnit == null)
			{
				return;
			}
			position2 = worldMapUnit.BornPos;
		}
		ulong uUID = heroEntity.data.UUID;
		int configId = heroEntity.data.configId;
		int petId = num2;
		ulong petGuid = num3;
		StatisticPetPuzzle businessPoint = GetBusinessPoint<StatisticPetPuzzle>("pet_puzzle");
		businessPoint.ActType = actType;
		businessPoint.HeroGuid = uUID;
		businessPoint.HeroId = configId;
		businessPoint.PetId = petId;
		businessPoint.PetGuid = petGuid;
		businessPoint.PuzzleId = num;
		businessPoint.MapId = curWorldId;
		businessPoint.Coordinate = StatisticPointHelper.ToString(heroEntity.transform.position);
		businessPoint.PuzzleCoordinate = StatisticPointHelper.ToString(position2);
		businessPoint.PetCoordinate = StatisticPointHelper.ToString(position);
		ToPointLogEvent("pet_puzzle", businessPoint);
	}

	private void OnStoryTextOption(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			StatisticStoryTextOption businessPoint = GetBusinessPoint<StatisticStoryTextOption>("story_option");
			businessPoint.StoryTextId = args.GetInt(0);
			businessPoint.StoryTextType = args.GetInt(1);
			businessPoint.Option = args.GetInt(2);
			businessPoint.Type = args.GetInt(3);
			ToPointLogEvent("story_option", businessPoint);
		}
	}

	private void OnCameraSettings(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			StatisticCameraSettings businessPoint = GetBusinessPoint<StatisticCameraSettings>("camera_setup");
			businessPoint.set_type = args.GetInt(0);
			businessPoint.sensitivity = args.GetInt(1);
			businessPoint.soft = args.GetInt(2);
			businessPoint.battle_auto_return = args.GetInt(3);
			businessPoint.role_skill = args.GetInt(4);
			businessPoint.pet_skill = args.GetInt(5);
			businessPoint.pet_summon = args.GetInt(6);
			businessPoint.pet_combo_attack = args.GetInt(7);
			businessPoint.custom_data = args.GetString(8);
			ToPointLogEvent("camera_setup", businessPoint);
		}
	}

	private void OnGraphicsSettings(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			StatisticGraphicsSettings businessPoint = GetBusinessPoint<StatisticGraphicsSettings>("image_setup");
			businessPoint.SetVarData(args);
			ToPointLogEvent("image_setup", businessPoint);
		}
	}

	private void OnResourceDownload(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			StatisticResourceDownload businessPoint = GetBusinessPoint<StatisticResourceDownload>("resource_loading");
			businessPoint.SetVarData(args);
			ToPointLogEvent("resource_loading", businessPoint);
		}
	}

	private void OnSceneLoading(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			StatisticSceneLoading businessPoint = GetBusinessPoint<StatisticSceneLoading>("client_loading");
			businessPoint.map_before = args.GetInt(0);
			businessPoint.map_after = args.GetInt(1);
			businessPoint.time = args.GetInt(2);
			ToPointLogEvent("client_loading", businessPoint);
		}
	}

	private void OnMailURLJump(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			StatisticMailURLJump businessPoint = GetBusinessPoint<StatisticMailURLJump>("mail_click");
			businessPoint.mail_id = args.GetInt(0);
			businessPoint.mail_guid = args.GetLong(1);
			businessPoint.mail_title = args.GetString(2);
			businessPoint.link = args.GetString(3);
			businessPoint.custom_data = args.GetString(4);
			ToPointLogEvent("mail_click", businessPoint);
		}
	}

	private void OnPerformanceData(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			StatisticPerformanceData businessPoint = GetBusinessPoint<StatisticPerformanceData>("client_performance");
			businessPoint.stage_type = args.GetInt(0);
			businessPoint.stage_id = args.GetInt(1);
			businessPoint.map_id = args.GetInt(2);
			businessPoint.coordinate = args.GetString(3);
			businessPoint.avg_fps = args.GetInt(4);
			businessPoint.min_fps = args.GetInt(5);
			businessPoint.duration = args.GetInt(6);
			businessPoint.jank = args.GetInt(7);
			businessPoint.big_jank = args.GetInt(8);
			businessPoint.custom_data = args.GetString(9);
			ToPointLogEvent("client_performance", businessPoint);
		}
	}

	private void OnHomeCenter(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			StatisticHomeCenter businessPoint = GetBusinessPoint<StatisticHomeCenter>("client_home_center");
			businessPoint.act_type = args.GetInt(0);
			businessPoint.duration = args.GetInt(1);
			businessPoint.custom_data = args.GetString(2);
			ToPointLogEvent("client_home_center", businessPoint);
		}
	}

	private void OnPamiLetterClick(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticPamiLetterClick>("pami_letter_click", args);
		}
	}

	private void OnEnterMall(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticEnterMall>("shop_enter", args);
		}
	}

	private void OnRechargeClickMall(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticRechargeClickMall>("client_recharge_click", args);
		}
	}

	private void OnRechargeStartMall(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticRechargeStartMall>("client_recharge_start", args);
		}
	}

	private void OnRechargeReceiveMall(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticRechargeReceiveMall>("client_recharge_receive", args);
		}
	}

	private void OnRechargeDeliverMall(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticRechargeDeliverMall>("client_recharge_deliver", args);
		}
	}

	private void OnRoleFaceRcmd(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticRoleFaceRcmd>("role_face_rcmd", args);
	}

	private void OnSdkTriggerPage(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticSdkTriggerPage>("sdk_trigger_page", args);
		}
	}

	private void OnShowWeixinMiniPrograms(int sceneId)
	{
		if (!Macro.IsBattleSimulator)
		{
			Dispatch(EStatisticPointEvent.ESdkTriggerPage, VarList.Get() < sceneId < string.Empty);
		}
	}

	private void OnRedirect(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticRedirect>("redirect", args);
		}
	}

	private void OnShare(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticShare>("share", args);
		}
	}

	private void OnShareActivity(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticShareActivity>("share_activity", args);
		}
	}

	private void OnShareGacha(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticShareGacha>("share_gacha", args);
		}
	}

	private void OnWeaponRecommend(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticWeaponRecommend>("client_equip_recomd", args);
		}
	}

	private void OnMultiPlayerCityChange(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticMultiPlayerCityChange>("multiplayer_city_mode", args);
	}

	private void OnMultiPlayerLineChange(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticMultiPlayerCityLineChange>("multiplayer_city_node", args);
	}

	private void OnHomeDormFurnitureInteract(EStatisticPointEvent id, VarList varList)
	{
		ToPointLogEvent<StatisticHomeDormFurnitureInteract>("dormitory_furniture_play", varList);
	}

	private void OnXiaoyuSession(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticXiaoyuSession>("xiaoyu_session", args);
	}

	private void OnXiaoyuClick(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticXiaoyuClick>("xiaoyu_click", args);
	}

	private void OnQiandaiClick(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticQiandaiClick>("qiandai_click", args);
	}

	private void OnGamepadConnectSession(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticGamepadConnectSession>("controller_connect", args);
	}

	private void OnGamepadDurationSession(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticGamepadDurationSession>("controller_duration", args);
	}

	private void OnHomeDormFurnitureStocking(EStatisticPointEvent id, VarList varList)
	{
		ToPointLogEvent<StatisticHomeDormFurnitureStocking>("dormitory_furniture_sock", varList);
	}

	private void OnPageShowed(EUIStatus state, VarList args)
	{
		if (Macro.IsBattleSimulator)
		{
			return;
		}
		string text = args.GetString(0);
		if (text == "pageGameAct")
		{
			_gameActOnTop = true;
		}
		else if (text == "pageDungeonEntrustEntrance")
		{
			_dungeonEntrustOnTop = true;
		}
		if (_gameActOnTop && text != "pageGameAct")
		{
			PageConfig pageConfig = UIManager.GetPageConfig(text);
			if (pageConfig.isValid && pageConfig.group == EUIGroup.Stack)
			{
				if (pageConfig.mode != EUIMode.Coexist)
				{
					_gameActOnTop = false;
				}
				DispatchMainPage2(text, 2, string.Empty);
			}
		}
		if (!_dungeonEntrustOnTop || !(text != "pageDungeonEntrustEntrance"))
		{
			return;
		}
		PageConfig pageConfig2 = UIManager.GetPageConfig(text);
		if (pageConfig2.isValid && pageConfig2.group == EUIGroup.Stack)
		{
			if (pageConfig2.mode != EUIMode.Coexist)
			{
				_dungeonEntrustOnTop = false;
			}
			DispatchMainPage2(text, 6, string.Empty);
		}
	}

	private void OnPagePreOpen(EUIStatus state, VarList args)
	{
		if (Macro.IsBattleSimulator)
		{
			return;
		}
		string text = args.GetString(0);
		int num;
		if (!(text == "PageShopUI"))
		{
			if (!(text == "pageGameAct"))
			{
				return;
			}
			num = 2;
		}
		else
		{
			num = 1;
		}
		JsonData jsonData = new JsonData();
		foreach (Page allPage in UIManager.GetGroup(EUIGroup.Stack).GetAllPages())
		{
			jsonData.Add(allPage.name);
		}
		ToPointLogEvent<StatisticMainPage1>("main_page_1", VarList.Get() < num < jsonData.ToJson());
	}

	private void OnClientKeyboard(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticClientKeyboard>("client_keyboard", args);
		}
	}

	private void OnMainPage2(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticMainPage2>("main_page_2", args);
		}
	}

	private void OnPackageGame(EStatisticPointEvent id, VarList args)
	{
		if (!Macro.IsBattleSimulator)
		{
			ToPointLogEvent<StatisticPlayGame>("patch_enter_game", args);
		}
	}

	private void ReportUiStackStatistic()
	{
		JsonData jsonData = new JsonData();
		UIGroupBase uIGroupBase = UIManager.GetGroup(EUIGroup.Stack);
		if (uIGroupBase != null)
		{
			foreach (Page allPage in uIGroupBase.GetAllPages())
			{
				jsonData.Add(allPage.name);
			}
		}
		int num = AzurWorld.Instance?.CurWorldId ?? (-1);
		ToPointLogEvent<StatisticSysHeart>("sys_heart", VarList.Get() < jsonData.ToJson() < num < string.Empty);
	}

	private void OnActivityQuickUnlock(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticActivityQuickUnlcok>("activity_quick_unlock", args);
	}

	private bool IsGameEnteredForUiStackReport()
	{
		if (Macro.IsBattleSimulator)
		{
			return false;
		}
		LuaTable gameStore = LuaShitManager.GameStore;
		if (gameStore == null)
		{
			return false;
		}
		if (gameStore.DoFunc<bool>("isEntered"))
		{
			return NetManager.GameConnectStatus == EGameConnectStatus.InGame;
		}
		return false;
	}

	private void TryStartUiStackReportUpdate()
	{
		if (!_uiStackReportUpdateRegistered && IsGameEnteredForUiStackReport())
		{
			_lastUiStackReportTime = TimeUtility.Now;
			SysHeartUpdateEvent = TimerMgr.instance.Repeat(OnUiStackReportUpdate, 60f);
			_uiStackReportUpdateRegistered = true;
		}
	}

	private void StopUiStackReportUpdate()
	{
		if (_uiStackReportUpdateRegistered)
		{
			TimerMgr.instance.Stop(SysHeartUpdateEvent);
			_uiStackReportUpdateRegistered = false;
		}
	}

	private void OnGameStoreEnterGame()
	{
		TryStartUiStackReportUpdate();
	}

	private void OnUiStackReportUpdate(float time)
	{
		if (!IsGameEnteredForUiStackReport())
		{
			StopUiStackReportUpdate();
			return;
		}
		double now = TimeUtility.Now;
		if (!(now - _lastUiStackReportTime < 60.0))
		{
			_lastUiStackReportTime = now;
			ReportUiStackStatistic();
		}
	}

	private void StartBattlePerformanceTimer(EPerformanceChannel channel)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (AzurWorld.proxyCenter.curProxy is IDungeonProxy dungeonProxy)
		{
			StatisticPointBattlePerformanceMgr.Instance.StartTimer(channel, dungeonProxy.GetDungeonId(), curWorldId, "", 1);
			return;
		}
		Vector3? vector = EntityManager.ControllingEntity?.entity?.transform?.position;
		StatisticPointBattlePerformanceMgr.Instance.StartTimer(channel, 0, curWorldId, vector.ToString(), 2);
	}

	private void OnBattleEnter(BaseEventArgs args)
	{
		StartBattlePerformanceTimer(EPerformanceChannel.Battle);
	}

	private void OnBattleExit(BaseEventArgs args)
	{
		StatisticPointBattlePerformanceMgr.Instance.EndTimer(EPerformanceChannel.Battle);
	}

	private void OnChallengeEnter(BaseEventArgs args)
	{
		StartBattlePerformanceTimer(EPerformanceChannel.Challenge);
	}

	private void OnChallengeExit(BaseEventArgs args)
	{
		StatisticPointBattlePerformanceMgr.Instance.EndTimer(EPerformanceChannel.Challenge);
	}

	private void OnPetFightStart(BaseEventArgs args)
	{
		StartBattlePerformanceTimer(EPerformanceChannel.Battle);
	}

	private void OnPetFightEnd(BaseEventArgs args)
	{
		StatisticPointBattlePerformanceMgr.Instance.EndTimer(EPerformanceChannel.Battle);
	}

	private void OnPetHomeEnter(BaseEventArgs args)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		string coordinate = (EntityManager.ControllingEntity?.entity?.transform?.position).ToString();
		int stageType = 4;
		StatisticPointBattlePerformanceMgr.Instance.StartTimer(EPerformanceChannel.Battle, 0, curWorldId, coordinate, stageType);
		StatisticPointBattlePerformanceMgr.Instance.SetMaxContinuousDuration(EPerformanceChannel.Battle, 20);
	}

	private void OnPetHomeExit(BaseEventArgs args)
	{
		StatisticPointBattlePerformanceMgr.Instance.EndTimer(EPerformanceChannel.Battle);
	}

	private void OnShopRecommndJumpClick(EStatisticPointEvent id, VarList args)
	{
		ToPointLogEvent<StatisticShopRecommendJumpClick>("shop_rcmd_page", args);
	}
}
