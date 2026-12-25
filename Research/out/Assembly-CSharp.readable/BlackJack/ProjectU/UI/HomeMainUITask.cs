using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HomeMainUITask(string p1) : UITask(typeof(HomeMainUITask).Name)
{
	public enum HomeMainUIState
	{
		Main,
		Decorate,
		SceneShow
	}

	private enum PipeLineStateMaskType
	{
		Init,
		LayerChg,
		BuildingSignRefresh
	}

	private HomeMainUIController m_mainCtrl;

	private HomeSceneController m_sceneCtrl;

	private UnitySceneLayer m_unitySceneLayer;

	private HomeCharHudUIController m_charUICtrl;

	private SceneLayerBase m_charLayerBase;

	private SceneLayerBase m_decorateLayer;

	private HomeDecorateUIController m_decorateCtrl;

	private WorldMapChatUIController m_mapChatUICtrl;

	private HomeBubbleController m_bubbleCtrl;

	private CampTimeLinePlayer m_timeLinePlayer = new CampTimeLinePlayer();

	private HomeMainUIState m_curUIState;

	private HomeCurrencyUIController m_currencyCtrl;

	private long m_selectCharacterId;

	protected bool m_isDraging;

	protected HomeCustomizeSlotSetting m_sourceLocation;

	protected bool m_isTouchMove;

	protected bool m_isPlayTimeLine;

	private LayerDesc[] m_layerDescArray = new LayerDesc[4]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeMainUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeMainUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = false,
			m_layerName = "HomeSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Maps/Camp_JiaYuan_ABS/Camp_JiaYuan.unity"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeDecorateUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeSetupUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeCharHudUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/Home_ABS/HomeChatMsgUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[6]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeMainUILayer",
			m_attachPath = "/",
			m_ctrlName = "HomeMainUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeMainUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HomeDecorateUILayer",
			m_attachPath = "/",
			m_ctrlName = "HomeDecorateUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeDecorateUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HomeMainUILayer",
			m_attachPath = "./ChatSlip",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMapChatUIController"),
			m_ctrlName = "WorldMapChatUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HomeMainUILayer",
			m_attachPath = "./PlayerCurrencyPanel",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeCurrencyUIController"),
			m_ctrlName = "HomeCurrencyUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HomeMainUILayer",
			m_attachPath = "./BubbleGroupDummy",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeBubbleController"),
			m_ctrlName = "HomeBubbleController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "HomeCharHudUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HomeCharHudUIController"),
			m_ctrlName = "HomeCharHudUIController"
		}
	};

	public HomeCustomizeSlotSetting m_curCustomSlot;

	public static bool IsActive
	{
		get
		{
			HomeMainUITask homeMainUITask = UIUtility.FindUITaskWithType<HomeMainUITask>();
			if (homeMainUITask == null)
			{
				return false;
			}
			return homeMainUITask.State != TaskState.Stopped;
		}
	}

	private bool IsPlayTimeLine => m_isPlayTimeLine;

	public HomeSceneController HomeSceneController => m_sceneCtrl;

	protected bool IsDraging
	{
		get
		{
			return m_isDraging;
		}
		set
		{
			_ = m_isDraging;
			m_isDraging = value;
		}
	}

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HomeMainUITask StartUITask(Action p1)
	{
		UIIntentCustom p2 = new UIIntentCustom(typeof(HomeMainUITask).Name);
		if (!(UIManager.Instance.StartUITask(p2, p2: true, p3: false, p1) is HomeMainUITask result))
		{
			Debug.LogError("start HomeMainUITask error! ");
			return null;
		}
		CommonUITask.Instance.EnterMapType = EnterMapType.Home;
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		PlayBgMusic();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Home);
		}
		return base.OnStart(p1, p2);
	}

	public void ShowScene(bool p1)
	{
		if (m_unitySceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in m_unitySceneLayer.UnitySceneRootObjs)
			{
				unitySceneRootObj.SetActiveSafely(p1);
			}
		}
		if (p1)
		{
			UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_unitySceneLayer.Scene);
			m_sceneCtrl.RefreshActor();
		}
	}

	protected override void OnStop()
	{
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.UnLockTeamInvite(ETeamInviteLockType.Home);
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.StopCameraTouchMoving();
		}
		ShowScene(p1: false);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitIntent(p1 as UIIntentCustom);
		PlayBgMusic();
		ShowScene(p1: true);
		return base.OnResume(p1, p2);
	}

	public static void PlayBgMusic()
	{
		AudioPlayUtility.ExitCurrentUIAndResetEnvSound();
		AudioPlayUtility.ExitCurrentUIAndUnmuteEnvSound();
		HomeBGMHelper.PlayHomeBGM();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void StartLoadStaticRes()
	{
		base.StartLoadStaticRes();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		m_assets.Add(ConstDefine.m_homeCommonUpgradeBtnUIResPath);
		CollectBuildingRes();
		CollectOtherRes();
		return m_assets;
	}

	private void CollectBuildingRes()
	{
		foreach (KeyValuePair<int, ConfigDataHomeBuildingInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeBuildingInfo())
		{
			HomeBuilding homeBuilding = m_playerContext.GamePlayer._0024Bce<HomeBuilding>(item.Key);
			if (homeBuilding == null)
			{
				continue;
			}
			ConfigDataHomeBuildingLevelInfo levelConfInfo = homeBuilding.GetConfig().GetLevelConfInfo(homeBuilding.GetLevel());
			if (levelConfInfo != null)
			{
				if (homeBuilding.GetState(m_playerContext.GetCurrServerTime()) == HomeBuildingState.InLevelUp)
				{
					CollectSprite(m_assets, levelConfInfo.UpgradeModel);
				}
				else
				{
					CollectSprite(m_assets, levelConfInfo.Model);
				}
			}
		}
		CollectSprite(m_assets, "Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Props_ABS/Prefabs/JiaYuan01_Statue_Camp_01_Stc.prefab");
		CollectSprite(m_assets, "Assets/GameProject/RuntimeAssets/Scenes/JiaYuan01Series/Props_ABS/Prefabs/JiaYuan01_Statue_Camp_04_Stc.prefab");
	}

	private void CollectOtherRes()
	{
		CollectSprite(m_assets, "Assets/GameProject/RuntimeAssets/UI/UIImage/Home_ABS/Bubble_Travel1.png@Bubble_Travel1");
		CollectSprite(m_assets, "Assets/GameProject/RuntimeAssets/UI/UIImage/Home_ABS/Bubble_Travel2.png@Bubble_Travel2");
		CollectSprite(m_assets, ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_HomeTipBubbleDefault));
		CollectSprite(m_assets, ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_HomeFlowerBubbleImg));
		foreach (ConfigDataHomeSeedInfo value in ConfigDataLoader.Instance.GetAllConfigDataHomeSeedInfo().Values)
		{
			CollectSprite(m_assets, value.SeedIcon);
			CollectSprite(m_assets, value.RipeIcon);
			if (value.Produce.IsNullOrEmpty())
			{
				continue;
			}
			foreach (ItemInfo item in value.Produce)
			{
				if (item != null)
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.ItemId);
					if (configDataItemInfo != null)
					{
						CollectSprite(m_assets, configDataItemInfo.ItemIcon);
					}
				}
			}
		}
		foreach (ConfigDataFlowerPoolNodeInfo value2 in ConfigDataLoader.Instance.GetAllConfigDataFlowerPoolNodeInfo().Values)
		{
			CollectSprite(m_assets, value2.Icon);
		}
		foreach (int key in ConfigDataLoader.Instance.GetAllConfigDataFoodInfo().Keys)
		{
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(key);
			if (configDataItemInfo2 != null)
			{
				CollectSprite(m_assets, configDataItemInfo2.ItemIcon);
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override void OnTick()
	{
		base.OnTick();
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.Tick();
		}
		if (m_mainCtrl != null && m_sceneCtrl.CampCamera != null)
		{
			m_mainCtrl.Tick(Time.deltaTime, m_sceneCtrl.CampCamera);
		}
		if (m_bubbleCtrl != null && m_sceneCtrl.CampCamera != null)
		{
			m_bubbleCtrl.Tick(Time.deltaTime, m_sceneCtrl.CampCamera);
		}
		if (m_charUICtrl != null)
		{
			m_charUICtrl.Tick(Time.deltaTime);
		}
		m_timeLinePlayer.Update(null);
	}

	protected override void OnLoadStaticResCompleted()
	{
		base.OnLoadStaticResCompleted();
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HomeMainUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_campButton", OnBack);
				m_mainCtrl.SetButtonClickListener("m_setupButton", OnSceneSetCb);
				m_mainCtrl.SetButtonClickListener("m_mainButton", OnQuickCb);
				m_mainCtrl.SetButtonClickListener("m_returnButton", OnReturnCb);
				m_mainCtrl.SetButtonClickListener("m_watchButton", OnWatchCb);
				m_mainCtrl.SetButtonClickListener("m_reputationButton", OnReputationCb);
				m_mainCtrl.SetButtonClickListener("m_xianLingEntryButton", OnHomeXianLinCb);
			}
			if (m_uiCtrlArray.Length > 1)
			{
				m_decorateCtrl = m_uiCtrlArray[1] as HomeDecorateUIController;
				m_decorateCtrl.SetButtonClickListener("m_setupButton", HomeDecorateUI_OnSetSaveCb);
				m_decorateCtrl.SetButtonClickListener("m_watchButton", HomeDecorateUI_OnWatchCb);
				m_decorateCtrl.SetButtonClickListener("m_backButton", HomeDecorateUI_OnBack);
				m_decorateCtrl.EventOnClick += DecorateCtrlOnEventOnClick;
				m_decorateCtrl.EventOnBagItemClick += DecorateCtrlOnBagItemClick;
				m_decorateCtrl.EventOnCameraLookAt += DecorateCtrlOnEventOnCameraLookAt;
				m_decorateCtrl.EventOnDragBeginInFormation += EventOnDragBegin;
				m_decorateCtrl.EventOnDragEndInFormation += EventOnDragEnd;
				m_decorateLayer = m_layerArray[2];
			}
			if (m_layerArray.Length > 1)
			{
				m_unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
				m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<HomeSceneController>(m_unitySceneLayer.gameObject);
				m_sceneCtrl.Init(m_unitySceneLayer);
				UnityEngine.SceneManagement.SceneManager.SetActiveScene(m_unitySceneLayer.Scene);
				m_sceneCtrl.mCameraCtrl.EventOnTouchBegan += EventOnFingerDragBegin;
				m_sceneCtrl.mCameraCtrl.EventOnTouchMoved += EventOnFingerDrag;
				m_sceneCtrl.mCameraCtrl.EventOnTouchEnded += EventOnFingerDragEnd;
			}
			m_mapChatUICtrl = m_uiCtrlArray[2] as WorldMapChatUIController;
			m_currencyCtrl = m_uiCtrlArray[3] as HomeCurrencyUIController;
			if (m_currencyCtrl != null)
			{
				m_currencyCtrl.m_belongTask = this;
			}
			m_bubbleCtrl = m_uiCtrlArray[4] as HomeBubbleController;
			if (m_bubbleCtrl != null)
			{
				m_bubbleCtrl.OnSceneActorClick += BubbleCtrlOnOnSceneActorClick;
			}
			m_charUICtrl = m_uiCtrlArray[5] as HomeCharHudUIController;
			m_charLayerBase = m_layerArray[3];
			m_charUICtrl.SetBelongTask(this);
			Singleton<EventManager>.Instance._0024xob<ChatInfo, ChatChannelType>(EventID.ChatChannelMessage, OnChatMessage);
			Singleton<EventManager>.Instance._0024Wob<HomeBuildingType>(EventID.HomeBuilding_Click, OnHomeBuildingClick);
			Singleton<EventManager>.Instance._0024Wob<HomeBuildingType>(EventID.HomeBuilding_Upgrade, HomeBuildingUpgrade);
			m_playerContext.GamePlayer._0024mPd(OnEventGetBagItem, ItemType.ItemType_HomeMaterial, 0);
			Singleton<EventManager>.Instance._0024Wob<int>(EventID.HomeBuilding_CharClick, OnCharActorClick);
			Singleton<EventManager>.Instance._0024Wob<HomeBuildingType>(EventID.HomeBuilding_BubbleTipClick, OnBubbleTipClick);
			Singleton<EventManager>.Instance._0024Wob<HomeCustomizeSlotSetting>(EventID.HomeBuilding_CustomizeSlotClick, OnHomeCustomizeSlotSetting);
			m_playerContext.EventOnUnlockFlowerPoolNodeCompleteNtf += PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf;
			Singleton<EventManager>.Instance._0024wob(EventID.HomeBuilding_Refresh, OnRefresh);
			RefreshBuildingSign();
		}
	}

	private void RefreshBuildingSign()
	{
		if (m_mainCtrl != null && m_sceneCtrl != null)
		{
			m_mainCtrl.ShowBuildSign(m_sceneCtrl.GetSlotSetting(), m_sceneCtrl.CampCamera);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		m_decorateCtrl.EventOnClick -= DecorateCtrlOnEventOnClick;
		m_decorateCtrl.EventOnBagItemClick -= DecorateCtrlOnBagItemClick;
		m_decorateCtrl.EventOnCameraLookAt -= DecorateCtrlOnEventOnCameraLookAt;
		m_decorateCtrl.EventOnDragBeginInFormation -= EventOnDragBegin;
		m_decorateCtrl.EventOnDragEndInFormation -= EventOnDragEnd;
		m_sceneCtrl.mCameraCtrl.EventOnTouchBegan -= EventOnFingerDragBegin;
		m_sceneCtrl.mCameraCtrl.EventOnTouchMoved -= EventOnFingerDrag;
		m_sceneCtrl.mCameraCtrl.EventOnTouchEnded -= EventOnFingerDragEnd;
		m_sceneCtrl.Clear();
		m_bubbleCtrl.OnSceneActorClick -= BubbleCtrlOnOnSceneActorClick;
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024Zob<ChatInfo, ChatChannelType>(EventID.ChatChannelMessage, OnChatMessage);
		Singleton<EventManager>.Instance._0024zob<HomeBuildingType>(EventID.HomeBuilding_Click, OnHomeBuildingClick);
		Singleton<EventManager>.Instance._0024zob<HomeBuildingType>(EventID.HomeBuilding_Upgrade, HomeBuildingUpgrade);
		Singleton<EventManager>.Instance._0024zob<HomeBuildingType>(EventID.HomeBuilding_BubbleTipClick, OnBubbleTipClick);
		m_playerContext.GamePlayer._0024MPd(OnEventGetBagItem, ItemType.ItemType_HomeMaterial, 0);
		Singleton<EventManager>.Instance._0024zob<int>(EventID.HomeBuilding_CharClick, OnCharActorClick);
		m_playerContext.EventOnUnlockFlowerPoolNodeCompleteNtf -= PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf;
		Singleton<EventManager>.Instance._0024zob<HomeCustomizeSlotSetting>(EventID.HomeBuilding_CustomizeSlotClick, OnHomeCustomizeSlotSetting);
		Singleton<EventManager>.Instance._0024Yob(EventID.HomeBuilding_Refresh, OnRefresh);
	}

	private void OnChatMessage(ChatInfo p1, ChatChannelType p2)
	{
		if ((bool)m_mapChatUICtrl && State == TaskState.Running && m_curUIState == HomeMainUIState.Main)
		{
			m_mapChatUICtrl.AddChatMsg(p1, p2);
		}
	}

	protected override void UpdateView()
	{
		UpdateLayerState();
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mapChatUICtrl.SetTextActive(p1: false);
			if (IsFirstEnter())
			{
				PlayEnterVideo(OnPlayVideoEnd);
			}
			else
			{
				UpdateWhenInit();
			}
		}
		m_decorateCtrl.SetBelongTask(this);
		if (m_curUIState == HomeMainUIState.Main)
		{
			m_mainCtrl.UpdateView();
			m_sceneCtrl.SetSettingsEffectVisible(p1: false);
			m_bubbleCtrl.ShowView(this);
			RefreshBuildingSign();
		}
		else
		{
			m_sceneCtrl.SetSettingsEffectVisible(p1: true);
			m_decorateCtrl.UpdateView();
			if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.LayerChg))
			{
				m_decorateCtrl.UpdateCameraSetting();
			}
		}
		m_currencyCtrl.ShowCurrency();
	}

	public void OnPlayVideoEnd()
	{
		if (!PlayTimeLine(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_HomeTimeLine), () =>
		{
			UpdateWhenInit();
		}))
		{
			UpdateWhenInit();
		}
	}

	private void UpdateWhenInit()
	{
		if (m_curUIState == HomeMainUIState.Main)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		Singleton<EventManager>.Instance._0024bOb(EventID.Home_Enter);
		ShowOrHideLayer(p1: true, m_charLayerBase);
		m_charUICtrl.Init();
	}

	public void PlayEnterVideo(Action p1)
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(10026);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, p1);
		}
	}

	public bool IsFirstEnter()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024xaD(GameFunctionType.GameFunctionType_Home))
		{
			projectUPlayerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_Home);
			return true;
		}
		return false;
	}

	private void InitIntent(UIIntentCustom p1)
	{
	}

	public void UpdateLayerState()
	{
		if (m_curUIState == HomeMainUIState.Main)
		{
			ShowOrHideLayer(p1: true, MainLayer);
			ShowOrHideLayer(p1: false, m_decorateLayer);
		}
		else
		{
			ShowOrHideLayer(p1: false, MainLayer);
			ShowOrHideLayer(p1: true, m_decorateLayer);
		}
	}

	public void SetCameraEnable(bool p1)
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.SetCameraEnable(p1);
		}
	}

	public bool PlayTimeLine(string p1, Action p2, GameObject p3 = null)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return true;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(p1);
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			if (gameObject != null && p3 != null)
			{
				gameObject.SetParent(p3);
				gameObject.transform.localPosition = Vector3.zero;
				Button componentInChildren = gameObject.GetComponentInChildren<Button>(includeInactive: true);
				if (componentInChildren != null)
				{
					componentInChildren.onClick.RemoveAllListeners();
					componentInChildren.onClick.AddListener(OnTimelineStop);
				}
			}
			m_isPlayTimeLine = true;
			m_mainCtrl.SetActiveSafely(p2: false);
			m_timeLinePlayer.PlayTimeLine(gameObject, p2: true, m_sceneCtrl.CampCamera.GetComponent<CinemachineBrain>(), () =>
			{
				m_mainCtrl.SetActiveSafely(p2: true);
				if (p2 != null)
				{
					p2();
				}
				m_isPlayTimeLine = false;
			}, null);
			return true;
		}
		return false;
	}

	public void OnEventGetBagItem(BagItem p1)
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	public void OnRefresh()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void BubbleCtrlOnOnSceneActorClick(HomeDecBubbleUIItemController p1)
	{
		StartGetHomeSceneObjectGiftNetTask(p1.PosType);
	}

	public void DecorateCtrlOnEventOnCameraLookAt(HomeSceneCustsomizePosType p1)
	{
		m_sceneCtrl.SetCameraLookAtPos(p1);
	}

	private void OnTimelineStop()
	{
		m_timeLinePlayer.ForceStop();
	}

	public Camera GetCampCamera()
	{
		return m_sceneCtrl.CampCamera;
	}

	public BuildingSlotSetting GetBuildingSlot(HomeBuildingType p1)
	{
		return m_sceneCtrl.GetSlotSettingByType(p1);
	}

	public bool SetCameraToBuilding(HomeBuildingType p1, Action p2 = null)
	{
		return m_sceneCtrl.SetCameraToBuilding(p1, p2);
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)p1);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
	}

	private void EventOnDragBegin(long p1)
	{
		m_selectCharacterId = p1;
	}

	private void EventOnDragEnd(Vector2 p1)
	{
		if (m_selectCharacterId != -1)
		{
			if (m_sceneCtrl.GetPositionByScreenPosition(p1, out var p2) && m_sceneCtrl.CheckIsFormationGrid(p2, out var p3) && p3 != null && p3.ObjectType == m_decorateCtrl.m_tabGroupType)
			{
				StartPutOnSceneObjNetTask(p3.PosType, p3.ObjectType, m_selectCharacterId);
			}
			m_selectCharacterId = -1L;
		}
	}

	protected void EventOnFingerDragBegin(Vector2 p1)
	{
		m_isTouchMove = true;
		if (IsDraging || IsPlayTimeLine || m_curUIState != HomeMainUIState.Decorate)
		{
			return;
		}
		if (m_sceneCtrl.GetPositionByScreenPosition(p1, out var p2) && m_sceneCtrl.CheckIsFormationGrid(p2, out var p3) && p3 != null)
		{
			HomeSceneActorBase actorByPos = m_sceneCtrl.GetActorByPos(p3.PosType);
			if (actorByPos != null && actorByPos.HomeCustomizeSlotSetting.ObjectType == m_decorateCtrl.m_tabGroupType)
			{
				m_sourceLocation = p3;
				IsDraging = true;
				m_decorateCtrl.SetDragImagePos(p1);
				long num = actorByPos.Id;
				if (actorByPos as HomeCharActor != null && m_decorateCtrl.m_tabGroupType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_ShowerCharacter)
				{
					num = (actorByPos as HomeCharActor).m_skinId;
				}
				m_decorateCtrl.UpdateDragImageInfo(num);
				m_selectCharacterId = num;
			}
		}
		if (IsDraging)
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.HomeActor, p3: true);
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.HomeActor, p3: true);
		}
	}

	protected void EventOnFingerDrag(Vector2 p1)
	{
		if (m_curUIState == HomeMainUIState.Decorate && IsDraging)
		{
			m_decorateCtrl.SetDragImagePos(p1);
		}
	}

	protected void EventOnFingerDragEnd(Vector2 p1)
	{
		m_isTouchMove = false;
		if (m_curUIState != HomeMainUIState.Decorate)
		{
			return;
		}
		if (IsDraging)
		{
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchMoveLockEvent, TouchLockType.HomeActor, p3: false);
			Singleton<EventManager>.Instance._0024cOb(EventID.TouchClickLockEvent, TouchLockType.HomeActor, p3: false);
		}
		if (!IsDraging)
		{
			m_selectCharacterId = 0L;
			return;
		}
		IsDraging = false;
		if (!(m_sourceLocation == null))
		{
			m_decorateCtrl.ReleaseDragImage();
			m_sceneCtrl.GetPositionByScreenPosition(p1, out var p2);
			if (m_sceneCtrl.CheckIsFormationGrid(p2, out var p3) && m_sourceLocation != p3 && m_sourceLocation.ObjectType == p3.ObjectType)
			{
				m_sceneCtrl.GetActorByPos(p3.PosType);
				StartPutOnSceneObjNetTask(p3.PosType, p3.ObjectType, m_selectCharacterId);
				m_selectCharacterId = -1L;
			}
			else
			{
				StartPutOffSceneObjNetTask(m_sourceLocation.PosType);
				m_selectCharacterId = -1L;
			}
			UpdateView();
		}
	}

	private void DecorateCtrlOnEventOnClick(long p1)
	{
	}

	private void DecorateCtrlOnBagItemClick(BagItem p1)
	{
		HomeSceneCustsomizePosType p2 = ((m_curCustomSlot != null) ? m_curCustomSlot.PosType : HomeSceneCustsomizePosType.HomeSceneCustsomizePosType_CharacterPos1);
		if (m_sceneCtrl.GetActorByPos(p2) != null)
		{
			StartPutOffSceneObjNetTask(p2);
		}
		else
		{
			StartPutOnSceneObjNetTask(p2, HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal, p1.InstanceId);
		}
	}

	private void OnHomeBuildingClick(HomeBuildingType p1)
	{
		if (State != TaskState.Running || m_curUIState != HomeMainUIState.Main || (!UIUtility.CheckUILayerIsTop("HomeMainUILayer") && !UIUtility.CheckUILayerIsTop("HomeCharHudUILayer")) || m_isTouchMove || IsPlayTimeLine || !HomeUtility.CanShowBuildSign(p1))
		{
			return;
		}
		if (!HomeUtility.IsEntryBuildingType(p1))
		{
			IHomeBuilding homeBuilding = m_playerContext.GamePlayer._0024bce<IHomeBuilding>(p1);
			if (homeBuilding != null)
			{
				switch (homeBuilding.GetState(m_playerContext.GetCurrServerTime()))
				{
				case HomeBuildingState.LevelUpTimeEnd:
					StartUpgradeCompleteNetTask(homeBuilding.GetId());
					return;
				case HomeBuildingState.Unlock:
				case HomeBuildingState.Normal:
				{
					if (homeBuilding.GetLevel() == 0 && GameStaticVar.gamePlayer._0024cce(homeBuilding.GetId(), out var _))
					{
						BuildingUpgradeDescUITask.StartUITask(m_currIntent, homeBuilding.GetBuildingType());
						return;
					}
					break;
				}
				}
			}
		}
		if (HomeUtility.IsFuncBuildingType(p1))
		{
			BuildingUpgradePopUpUITask.StartUITask(p1);
			return;
		}
		switch (p1)
		{
		case HomeBuildingType.HomeBuildingType_FlowerPool:
			if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_FlowerPool))
			{
				break;
			}
			Pause();
			StartShowFadeOutLoadingFadeIn(() =>
			{
				FlowerPoolUITask.StartUITask(m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(FlowerPoolUITask));
				});
			});
			break;
		case HomeBuildingType.HomeBuildingType_Store:
			Pause();
			StartShowFadeOutLoadingFadeIn(() =>
			{
				HomeStoreUITask.StartUITask(StoreId.StoreId_HomeJournalStore, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(HomeStoreUITask));
				}, m_currIntent);
			});
			break;
		case HomeBuildingType.HomeBuildingType_WareHouse:
			Pause();
			StartShowFadeOutLoadingFadeIn(() =>
			{
				HomeBagUITask.StartUITask(m_currIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(HomeBagUITask));
				});
			});
			break;
		case HomeBuildingType.HomeBuildingType_Travel:
			OnClickTravelBuilding();
			break;
		case HomeBuildingType.HomeBuildingType_Plant:
			OnClickHomePlantBuilding();
			break;
		case HomeBuildingType.HomeBuildingType_Cook:
			OnClickCookingBuilding();
			break;
		case HomeBuildingType.HomeBuildingType_MusicGame:
			OnClickMusicGameBuilding();
			break;
		case HomeBuildingType.HomeBuildingType_MusicChange:
			OnClickBGMBuilding();
			break;
		default:
			Debug.LogError("OnHomeBuildingClick , type is " + p1);
			break;
		}
	}

	private void OnClickHomePlantBuilding()
	{
		if (!FarmUtility.IsFuncOpen(p1: true))
		{
			return;
		}
		Pause();
		StartShowFadeOutLoadingFadeIn(() =>
		{
			FarmUITask.StartTask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(FarmUITask));
			});
		});
	}

	private void OnClickCookingBuilding()
	{
		if (!MiniGameUtility.IsMiniGameOpen(p1: true))
		{
			return;
		}
		Pause();
		StartShowFadeOutLoadingFadeIn(() =>
		{
			CookingMiniGameEntryUITask.StartUITask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(CookingMiniGameEntryUITask));
			});
		});
	}

	private void OnClickTravelBuilding()
	{
		if (!TravelUITask.CheckOpen(p1: true))
		{
			return;
		}
		Pause();
		StartShowFadeOutLoadingFadeIn(() =>
		{
			TravelUITask.StartTask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(TravelUITask));
			});
		});
	}

	private void OnClickMusicGameBuilding()
	{
		if (!MusicGameUITask.CheckOpen(p1: true))
		{
			return;
		}
		Pause();
		StartShowFadeOutLoadingFadeIn(() =>
		{
			MusicGameUITask.StartTask(m_currIntent, () =>
			{
				UIUtility.UITaskLoadAllResCompleted(typeof(MusicGameUITask));
			});
		});
	}

	private void OnClickBGMBuilding()
	{
		HomeBGMUITask.StartTask(m_currIntent);
	}

	public void StartShowFadeOutLoadingFadeIn(Action p1, FadeStyle p2 = FadeStyle.Black)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(p1, p2);
	}

	private void HomeBuildingUpgrade(HomeBuildingType p1)
	{
		RefreshBuildingSign();
		m_sceneCtrl.RemoveBuilding(p1);
		m_sceneCtrl.AddBuilding(p1);
	}

	private void OnCharActorClick(int p1)
	{
		if (!IsPlayTimeLine)
		{
			m_charUICtrl.OnInteractionChar(p1);
		}
	}

	private void OnBubbleTipClick(HomeBuildingType p1)
	{
		SetCameraToBuilding(p1);
	}

	private void OnHomeCustomizeSlotSetting(HomeCustomizeSlotSetting p1)
	{
		m_sceneCtrl.OnHomeCustomizeSlotSetting(p1);
	}

	private void PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	public void StartUpgradeCompleteNetTask(int p1)
	{
		HomeBuildingUpgradeCompleteNetTask homeBuildingUpgradeCompleteNetTask = new HomeBuildingUpgradeCompleteNetTask(p1);
		homeBuildingUpgradeCompleteNetTask.EventOnStop += (Task task) =>
		{
			HomeBuildingUpgradeCompleteNetTask homeBuildingUpgradeCompleteNetTask2 = task as HomeBuildingUpgradeCompleteNetTask;
			if (homeBuildingUpgradeCompleteNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(homeBuildingUpgradeCompleteNetTask2.Result);
			}
			else
			{
				HomeBuilding homeBuilding = m_playerContext.GamePlayer._0024Bce<HomeBuilding>(p1);
				m_sceneCtrl.RemoveBuilding(homeBuilding.BuildingType);
				m_sceneCtrl.AddBuilding(homeBuilding.BuildingType);
				HomeBuildingActorBase buildingByType = m_sceneCtrl.GetBuildingByType(homeBuilding.BuildingType);
				int efxId = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeBuildUpgradeEffId);
				Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
				{
					EfxId = efxId,
					Offset = new Vector3(0f, 0f, 0f),
					Parent = buildingByType.transform,
					AutoRelease = true
				});
				PlayTimeLine(ConfigDataUtils._0024uhb(ConfigableConstId.ConfigableConstId_HomeBuildUpgradeTime), () =>
				{
					EnablePipelineStateMask(PipeLineStateMaskType.BuildingSignRefresh);
					StartUpdatePipeLine();
					HomeBuildingLevelUpUITask.StartUITask(homeBuilding.BuildingType);
				}, buildingByType.gameObject);
			}
		};
		homeBuildingUpgradeCompleteNetTask.Start();
	}

	private void StartPutOnSceneObjNetTask(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectType p2, long p3)
	{
		if (!m_playerContext.GamePlayer._0024Fce(p1, p2, p3, out var p4))
		{
			CommonUtility.ShowErrorCodeStringInfo(p4);
			return;
		}
		HomeSceneCustsomizePosType? oldPosType = null;
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in GameStaticVar.gamePlayer._0024fce().ToDictionary((KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Key, (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Value))
		{
			if (item.Value.CustomizeObjectId == p3 && item.Value.CustomizeObjectType == p2)
			{
				oldPosType = item.Key;
			}
		}
		PutOnHomeSceneCustomizeObjectNetTask putOnHomeSceneCustomizeObjectNetTask = new PutOnHomeSceneCustomizeObjectNetTask(p1, p2, p3);
		putOnHomeSceneCustomizeObjectNetTask.EventOnStop += (Task task) =>
		{
			PutOnHomeSceneCustomizeObjectNetTask putOnHomeSceneCustomizeObjectNetTask2 = task as PutOnHomeSceneCustomizeObjectNetTask;
			if (putOnHomeSceneCustomizeObjectNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(putOnHomeSceneCustomizeObjectNetTask2.Result);
			}
			else
			{
				m_sceneCtrl.RemoveActor(p1);
				if (oldPosType.HasValue)
				{
					m_sceneCtrl.RemoveActor(oldPosType.Value);
					m_sceneCtrl.AddActor(oldPosType.Value);
				}
				m_sceneCtrl.AddActor(p1);
				m_decorateCtrl.UpdateView();
				m_charUICtrl.Init();
			}
		};
		putOnHomeSceneCustomizeObjectNetTask.Start();
	}

	private void StartPutOffSceneObjNetTask(HomeSceneCustsomizePosType p1)
	{
		PutOffHomeSceneCustomizeObjectNetTask putOffHomeSceneCustomizeObjectNetTask = new PutOffHomeSceneCustomizeObjectNetTask(p1);
		putOffHomeSceneCustomizeObjectNetTask.EventOnStop += (Task task) =>
		{
			PutOffHomeSceneCustomizeObjectNetTask putOffHomeSceneCustomizeObjectNetTask2 = task as PutOffHomeSceneCustomizeObjectNetTask;
			if (putOffHomeSceneCustomizeObjectNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(putOffHomeSceneCustomizeObjectNetTask2.Result);
			}
			else
			{
				m_sceneCtrl.RemoveActor(p1);
				m_charUICtrl.Init();
				m_decorateCtrl.UpdateView();
			}
		};
		putOffHomeSceneCustomizeObjectNetTask.Start();
	}

	private void StartGetHomeSceneObjectGiftNetTask(HomeSceneCustsomizePosType p1)
	{
		GetHomeSceneObjectGiftNetTask getHomeSceneObjectGiftNetTask = new GetHomeSceneObjectGiftNetTask(p1);
		getHomeSceneObjectGiftNetTask.EventOnStop += (Task task) =>
		{
			GetHomeSceneObjectGiftNetTask returnTask = task as GetHomeSceneObjectGiftNetTask;
			if (returnTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(returnTask.Result);
			}
			else
			{
				HomeSceneActorBase actorByPos = m_sceneCtrl.GetActorByPos(p1);
				int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_HomeGiftEffId);
				ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(num);
				float p2 = ((configDataCharacterEffectInfo.HoldTime > 0f) ? configDataCharacterEffectInfo.HoldTime : 1.3f);
				if (actorByPos != null)
				{
					Singleton<ParticleManager>.Instance._0024Hpb(new EfxOptions
					{
						EfxId = num,
						Offset = new Vector3(0f, 0f, 0f),
						Parent = actorByPos.transform.parent.transform,
						AutoRelease = true
					});
					LockUITask.ShowLockUI(LockUIType.GameLock);
				}
				Singleton<TimerManager>.Instance.Start(p2, () =>
				{
					LockUITask.HideLockUI();
					if (returnTask.m_rewardItems != null && returnTask.m_rewardItems.Count > 0)
					{
						ShowRewardUITask.StartUITask(returnTask.m_rewardItems);
					}
				});
				m_bubbleCtrl.ShowView(this);
			}
		};
		getHomeSceneObjectGiftNetTask.Start();
	}

	private void OnQuickCb(UIControllerBase p1)
	{
		if (!IsPlayTimeLine)
		{
			QuickEnterUITask.SetBelongUITask(this);
		}
	}

	private void OnWatchCb(UIControllerBase p1)
	{
		if (!IsPlayTimeLine)
		{
			m_curUIState = HomeMainUIState.SceneShow;
			SetMainUIShow(p1: false);
		}
	}

	private void OnReturnCb(UIControllerBase p1)
	{
		if (!IsPlayTimeLine)
		{
			m_curUIState = HomeMainUIState.Main;
			SetMainUIShow(p1: true);
		}
	}

	public void SetMainUIShow(bool p1)
	{
		PlayUIProcess(m_mainCtrl.CreateInOutProcess(p1));
		m_mainCtrl.m_signGroupDummy.SetActiveSafely(p1);
		m_bubbleCtrl.SetActiveSafely(p1);
		m_charUICtrl.SetActiveSafely(p1);
	}

	private void OnReputationCb(UIControllerBase p1)
	{
		if (!IsPlayTimeLine && !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeReputation))
		{
			HomeHeroReputationUITask.StartTask(m_currIntent);
		}
	}

	private void OnHomeXianLinCb(UIControllerBase p1)
	{
		if (HomeUtility.IsAutoOpen())
		{
			HomeXianLinMainUITask.StartUITask(m_currIntent);
		}
	}

	private void OnSceneSetCb(UIControllerBase p1)
	{
		m_curUIState = HomeMainUIState.Decorate;
		EnablePipelineStateMask(PipeLineStateMaskType.LayerChg);
		StartUpdatePipeLine();
	}

	private void OnBack(UIControllerBase p1)
	{
		Stop();
		TryStopSubUITask();
		CommonUITask.Instance.EnterCamp();
	}

	private void TryStopSubUITask()
	{
		UIManager.Instance.StopUITask(typeof(HomeHeroReputationUITask).Name);
		UIManager.Instance.StopUITask(typeof(FlowerPoolUITask).Name);
		UIManager.Instance.StopUITask(typeof(BuildingUpgradeDescUITask).Name);
		UIManager.Instance.StopUITask(typeof(CookingGameAchievementUITask).Name);
		UIManager.Instance.StopUITask(typeof(CookingMiniGameEntryUITask).Name);
		UIManager.Instance.StopUITask(typeof(CookingGameSelectMenuUITask).Name);
		UIManager.Instance.StopUITask(typeof(CookingIngredientDetailUITask).Name);
		UIManager.Instance.StopUITask(typeof(CookingResultUITask).Name);
		UIManager.Instance.StopUITask(typeof(HomeDailyUITask).Name);
	}

	private void HomeDecorateUI_OnBack(UIControllerBase p1)
	{
		m_curUIState = HomeMainUIState.Main;
		EnablePipelineStateMask(PipeLineStateMaskType.LayerChg);
		StartUpdatePipeLine();
	}

	private void HomeDecorateUI_OnSetSaveCb(UIControllerBase p1)
	{
	}

	private void HomeDecorateUI_OnWatchCb(UIControllerBase p1)
	{
		m_decorateCtrl.UpdateCameraSetting();
	}

	public void SetCameraLookAtPos(HomeSceneCustsomizePosType p1, Action p2 = null)
	{
		m_sceneCtrl.SetCameraLookAtPos(p1);
	}
}
