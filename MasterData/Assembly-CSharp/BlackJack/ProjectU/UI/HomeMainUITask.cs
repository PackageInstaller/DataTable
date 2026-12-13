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

public class HomeMainUITask(string _1) : UITask(typeof(HomeMainUITask).Name)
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

	public static HomeMainUITask StartUITask(Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(HomeMainUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, _1: true, _1: false, _1) is HomeMainUITask result))
		{
			Debug.LogError("start HomeMainUITask error! ");
			return null;
		}
		CommonUITask.Instance.EnterMapType = EnterMapType.Home;
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		PlayBgMusic();
		if (CommonUITask.Instance != null)
		{
			CommonUITask.Instance.LockTeamInvite(ETeamInviteLockType.Home);
		}
		return base.OnStart(_1, _1);
	}

	public void ShowScene(bool _1)
	{
		if (m_unitySceneLayer != null)
		{
			foreach (GameObject unitySceneRootObj in m_unitySceneLayer.UnitySceneRootObjs)
			{
				unitySceneRootObj.SetActiveSafely(_1);
			}
		}
		if (_1)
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
		ShowScene(_1: false);
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		PlayBgMusic();
		ShowScene(_1: true);
		return base.OnResume(_1, _1);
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
			HomeBuilding homeBuilding = m_playerContext.GamePlayer._0024iVD<HomeBuilding>(item.Key);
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
		CollectSprite(m_assets, ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_HomeTipBubbleDefault));
		CollectSprite(m_assets, ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_HomeFlowerBubbleImg));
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
			Singleton<EventManager>.Instance._0024NNb<ChatInfo, ChatChannelType>(EventID.ChatChannelMessage, OnChatMessage);
			Singleton<EventManager>.Instance._0024nNb<HomeBuildingType>(EventID.HomeBuilding_Click, OnHomeBuildingClick);
			Singleton<EventManager>.Instance._0024nNb<HomeBuildingType>(EventID.HomeBuilding_Upgrade, HomeBuildingUpgrade);
			m_playerContext.GamePlayer._0024hkd(OnEventGetBagItem, ItemType.ItemType_HomeMaterial, 0);
			Singleton<EventManager>.Instance._0024nNb<int>(EventID.HomeBuilding_CharClick, OnCharActorClick);
			Singleton<EventManager>.Instance._0024nNb<HomeBuildingType>(EventID.HomeBuilding_BubbleTipClick, OnBubbleTipClick);
			Singleton<EventManager>.Instance._0024nNb<HomeCustomizeSlotSetting>(EventID.HomeBuilding_CustomizeSlotClick, OnHomeCustomizeSlotSetting);
			m_playerContext.EventOnUnlockFlowerPoolNodeCompleteNtf += PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf;
			Singleton<EventManager>.Instance._0024MNb(EventID.HomeBuilding_Refresh, OnRefresh);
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
		Singleton<EventManager>.Instance._0024qNb<ChatInfo, ChatChannelType>(EventID.ChatChannelMessage, OnChatMessage);
		Singleton<EventManager>.Instance._0024PNb<HomeBuildingType>(EventID.HomeBuilding_Click, OnHomeBuildingClick);
		Singleton<EventManager>.Instance._0024PNb<HomeBuildingType>(EventID.HomeBuilding_Upgrade, HomeBuildingUpgrade);
		Singleton<EventManager>.Instance._0024PNb<HomeBuildingType>(EventID.HomeBuilding_BubbleTipClick, OnBubbleTipClick);
		m_playerContext.GamePlayer._0024Hkd(OnEventGetBagItem, ItemType.ItemType_HomeMaterial, 0);
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.HomeBuilding_CharClick, OnCharActorClick);
		m_playerContext.EventOnUnlockFlowerPoolNodeCompleteNtf -= PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf;
		Singleton<EventManager>.Instance._0024PNb<HomeCustomizeSlotSetting>(EventID.HomeBuilding_CustomizeSlotClick, OnHomeCustomizeSlotSetting);
		Singleton<EventManager>.Instance._0024pNb(EventID.HomeBuilding_Refresh, OnRefresh);
	}

	private void OnChatMessage(ChatInfo _1, ChatChannelType _1)
	{
		if ((bool)m_mapChatUICtrl && State == TaskState.Running && m_curUIState == HomeMainUIState.Main)
		{
			m_mapChatUICtrl.AddChatMsg(_1, _1);
		}
	}

	protected override void UpdateView()
	{
		UpdateLayerState();
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			m_mapChatUICtrl.SetTextActive(_1: false);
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
			m_sceneCtrl.SetSettingsEffectVisible(_1: false);
			m_bubbleCtrl.ShowView(this);
			RefreshBuildingSign();
		}
		else
		{
			m_sceneCtrl.SetSettingsEffectVisible(_1: true);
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
		if (!PlayTimeLine(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_HomeTimeLine), () =>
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
		Singleton<EventManager>.Instance._0024RNb(EventID.Home_Enter);
		ShowOrHideLayer(_1: true, m_charLayerBase);
		m_charUICtrl.Init();
	}

	public void PlayEnterVideo(Action _1)
	{
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(10026);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, _1);
		}
	}

	public bool IsFirstEnter()
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return false;
		}
		if (!projectUPlayerContext.GamePlayer._0024lUd(GameFunctionType.GameFunctionType_Home))
		{
			projectUPlayerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_Home);
			return true;
		}
		return false;
	}

	private void InitIntent(UIIntentCustom _1)
	{
	}

	public void UpdateLayerState()
	{
		if (m_curUIState == HomeMainUIState.Main)
		{
			ShowOrHideLayer(_1: true, MainLayer);
			ShowOrHideLayer(_1: false, m_decorateLayer);
		}
		else
		{
			ShowOrHideLayer(_1: false, MainLayer);
			ShowOrHideLayer(_1: true, m_decorateLayer);
		}
	}

	public void SetCameraEnable(bool _1)
	{
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.SetCameraEnable(_1);
		}
	}

	public bool PlayTimeLine(string _1, Action _1, GameObject _1 = null)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return true;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1);
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			if (gameObject != null && _1 != null)
			{
				gameObject.SetParent(_1);
				gameObject.transform.localPosition = Vector3.zero;
				Button componentInChildren = gameObject.GetComponentInChildren<Button>(includeInactive: true);
				if (componentInChildren != null)
				{
					componentInChildren.onClick.RemoveAllListeners();
					componentInChildren.onClick.AddListener(OnTimelineStop);
				}
			}
			m_isPlayTimeLine = true;
			m_mainCtrl.SetActiveSafely(_1: false);
			m_timeLinePlayer.PlayTimeLine(gameObject, _1: true, m_sceneCtrl.CampCamera.GetComponent<CinemachineBrain>(), () =>
			{
				m_mainCtrl.SetActiveSafely(_1: true);
				if (_1 != null)
				{
					_1();
				}
				m_isPlayTimeLine = false;
			}, null);
			return true;
		}
		return false;
	}

	public void OnEventGetBagItem(BagItem _1)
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

	private void BubbleCtrlOnOnSceneActorClick(HomeDecBubbleUIItemController _1)
	{
		StartGetHomeSceneObjectGiftNetTask(_1.PosType);
	}

	public void DecorateCtrlOnEventOnCameraLookAt(HomeSceneCustsomizePosType _1)
	{
		m_sceneCtrl.SetCameraLookAtPos(_1);
	}

	private void OnTimelineStop()
	{
		m_timeLinePlayer.ForceStop();
	}

	public Camera GetCampCamera()
	{
		return m_sceneCtrl.CampCamera;
	}

	public BuildingSlotSetting GetBuildingSlot(HomeBuildingType _1)
	{
		return m_sceneCtrl.GetSlotSettingByType(_1);
	}

	public bool SetCameraToBuilding(HomeBuildingType _1, Action _1 = null)
	{
		return m_sceneCtrl.SetCameraToBuilding(_1, _1);
	}

	private bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	private void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		m_currPipeLineCtx.AddUpdateMask((int)_1);
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
	}

	private void EventOnDragBegin(long _1)
	{
		m_selectCharacterId = _1;
	}

	private void EventOnDragEnd(Vector2 _1)
	{
		if (m_selectCharacterId != -1)
		{
			if (m_sceneCtrl.GetPositionByScreenPosition(_1, out var _2) && m_sceneCtrl.CheckIsFormationGrid(_2, out var _3) && _3 != null && _3.ObjectType == m_decorateCtrl.m_tabGroupType)
			{
				StartPutOnSceneObjNetTask(_3.PosType, _3.ObjectType, m_selectCharacterId);
			}
			m_selectCharacterId = -1L;
		}
	}

	protected void EventOnFingerDragBegin(Vector2 _1)
	{
		m_isTouchMove = true;
		if (IsDraging || IsPlayTimeLine || m_curUIState != HomeMainUIState.Decorate)
		{
			return;
		}
		if (m_sceneCtrl.GetPositionByScreenPosition(_1, out var _2) && m_sceneCtrl.CheckIsFormationGrid(_2, out var _3) && _3 != null)
		{
			HomeSceneActorBase actorByPos = m_sceneCtrl.GetActorByPos(_3.PosType);
			if (actorByPos != null && actorByPos.HomeCustomizeSlotSetting.ObjectType == m_decorateCtrl.m_tabGroupType)
			{
				m_sourceLocation = _3;
				IsDraging = true;
				m_decorateCtrl.SetDragImagePos(_1);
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
			Singleton<EventManager>.Instance._0024SNb(EventID.TouchMoveLockEvent, TouchLockType.HomeActor, _1: true);
			Singleton<EventManager>.Instance._0024SNb(EventID.TouchClickLockEvent, TouchLockType.HomeActor, _1: true);
		}
	}

	protected void EventOnFingerDrag(Vector2 _1)
	{
		if (m_curUIState == HomeMainUIState.Decorate && IsDraging)
		{
			m_decorateCtrl.SetDragImagePos(_1);
		}
	}

	protected void EventOnFingerDragEnd(Vector2 _1)
	{
		m_isTouchMove = false;
		if (m_curUIState != HomeMainUIState.Decorate)
		{
			return;
		}
		if (IsDraging)
		{
			Singleton<EventManager>.Instance._0024SNb(EventID.TouchMoveLockEvent, TouchLockType.HomeActor, _1: false);
			Singleton<EventManager>.Instance._0024SNb(EventID.TouchClickLockEvent, TouchLockType.HomeActor, _1: false);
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
			m_sceneCtrl.GetPositionByScreenPosition(_1, out var _2);
			if (m_sceneCtrl.CheckIsFormationGrid(_2, out var _3) && m_sourceLocation != _3 && m_sourceLocation.ObjectType == _3.ObjectType)
			{
				m_sceneCtrl.GetActorByPos(_3.PosType);
				StartPutOnSceneObjNetTask(_3.PosType, _3.ObjectType, m_selectCharacterId);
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

	private void DecorateCtrlOnEventOnClick(long _1)
	{
	}

	private void DecorateCtrlOnBagItemClick(BagItem _1)
	{
		HomeSceneCustsomizePosType homeSceneCustsomizePosType = ((m_curCustomSlot != null) ? m_curCustomSlot.PosType : HomeSceneCustsomizePosType.HomeSceneCustsomizePosType_CharacterPos1);
		if (m_sceneCtrl.GetActorByPos(homeSceneCustsomizePosType) != null)
		{
			StartPutOffSceneObjNetTask(homeSceneCustsomizePosType);
		}
		else
		{
			StartPutOnSceneObjNetTask(homeSceneCustsomizePosType, HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal, _1.InstanceId);
		}
	}

	private void OnHomeBuildingClick(HomeBuildingType _1)
	{
		if (State != TaskState.Running || m_curUIState != HomeMainUIState.Main || (!UIUtility.CheckUILayerIsTop("HomeMainUILayer") && !UIUtility.CheckUILayerIsTop("HomeCharHudUILayer")) || m_isTouchMove || IsPlayTimeLine || !HomeUtility.CanShowBuildSign(_1))
		{
			return;
		}
		if (!HomeUtility.IsEntryBuildingType(_1))
		{
			IHomeBuilding homeBuilding = m_playerContext.GamePlayer._0024HVD<IHomeBuilding>(_1);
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
					if (homeBuilding.GetLevel() == 0 && GameStaticVar.gamePlayer._0024IVD(homeBuilding.GetId(), out var _))
					{
						BuildingUpgradeDescUITask.StartUITask(m_currIntent, homeBuilding.GetBuildingType());
						return;
					}
					break;
				}
				}
			}
		}
		if (HomeUtility.IsFuncBuildingType(_1))
		{
			BuildingUpgradePopUpUITask.StartUITask(_1);
			return;
		}
		switch (_1)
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
			Debug.LogError("OnHomeBuildingClick , type is " + _1);
			break;
		}
	}

	private void OnClickHomePlantBuilding()
	{
		if (!FarmUtility.IsFuncOpen(_1: true))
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
		if (!MiniGameUtility.IsMiniGameOpen(_1: true))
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
		if (!TravelUITask.CheckOpen(_1: true))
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
		if (!MusicGameUITask.CheckOpen(_1: true))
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

	public void StartShowFadeOutLoadingFadeIn(Action _1, FadeStyle _1 = FadeStyle.Black)
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(_1, _1);
	}

	private void HomeBuildingUpgrade(HomeBuildingType _1)
	{
		RefreshBuildingSign();
		m_sceneCtrl.RemoveBuilding(_1);
		m_sceneCtrl.AddBuilding(_1);
	}

	private void OnCharActorClick(int _1)
	{
		if (!IsPlayTimeLine)
		{
			m_charUICtrl.OnInteractionChar(_1);
		}
	}

	private void OnBubbleTipClick(HomeBuildingType _1)
	{
		SetCameraToBuilding(_1);
	}

	private void OnHomeCustomizeSlotSetting(HomeCustomizeSlotSetting _1)
	{
		m_sceneCtrl.OnHomeCustomizeSlotSetting(_1);
	}

	private void PlayerContextOnEventOnUnlockFlowerPoolNodeCompleteNtf()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	public void StartUpgradeCompleteNetTask(int _1)
	{
		HomeBuildingUpgradeCompleteNetTask homeBuildingUpgradeCompleteNetTask = new HomeBuildingUpgradeCompleteNetTask(_1);
		homeBuildingUpgradeCompleteNetTask.EventOnStop += (Task task) =>
		{
			HomeBuildingUpgradeCompleteNetTask homeBuildingUpgradeCompleteNetTask2 = task as HomeBuildingUpgradeCompleteNetTask;
			if (homeBuildingUpgradeCompleteNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(homeBuildingUpgradeCompleteNetTask2.Result);
			}
			else
			{
				HomeBuilding homeBuilding = m_playerContext.GamePlayer._0024iVD<HomeBuilding>(_1);
				m_sceneCtrl.RemoveBuilding(homeBuilding.BuildingType);
				m_sceneCtrl.AddBuilding(homeBuilding.BuildingType);
				HomeBuildingActorBase buildingByType = m_sceneCtrl.GetBuildingByType(homeBuilding.BuildingType);
				int efxId = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_HomeBuildUpgradeEffId);
				Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
				{
					EfxId = efxId,
					Offset = new Vector3(0f, 0f, 0f),
					Parent = buildingByType.transform,
					AutoRelease = true
				});
				PlayTimeLine(ConfigDataUtils._0024LGb(ConfigableConstId.ConfigableConstId_HomeBuildUpgradeTime), () =>
				{
					EnablePipelineStateMask(PipeLineStateMaskType.BuildingSignRefresh);
					StartUpdatePipeLine();
					HomeBuildingLevelUpUITask.StartUITask(homeBuilding.BuildingType);
				}, buildingByType.gameObject);
			}
		};
		homeBuildingUpgradeCompleteNetTask.Start();
	}

	private void StartPutOnSceneObjNetTask(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1)
	{
		if (!m_playerContext.GamePlayer._0024mVD(_1, _1, _1, out var _2))
		{
			CommonUtility.ShowErrorCodeStringInfo(_2);
			return;
		}
		HomeSceneCustsomizePosType? oldPosType = null;
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in GameStaticVar.gamePlayer._0024LVD().ToDictionary((KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Key, (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Value))
		{
			if (item.Value.CustomizeObjectId == _1 && item.Value.CustomizeObjectType == _1)
			{
				oldPosType = item.Key;
			}
		}
		PutOnHomeSceneCustomizeObjectNetTask putOnHomeSceneCustomizeObjectNetTask = new PutOnHomeSceneCustomizeObjectNetTask(_1, _1, _1);
		putOnHomeSceneCustomizeObjectNetTask.EventOnStop += (Task task) =>
		{
			PutOnHomeSceneCustomizeObjectNetTask putOnHomeSceneCustomizeObjectNetTask2 = task as PutOnHomeSceneCustomizeObjectNetTask;
			if (putOnHomeSceneCustomizeObjectNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(putOnHomeSceneCustomizeObjectNetTask2.Result);
			}
			else
			{
				m_sceneCtrl.RemoveActor(_1);
				if (oldPosType.HasValue)
				{
					m_sceneCtrl.RemoveActor(oldPosType.Value);
					m_sceneCtrl.AddActor(oldPosType.Value);
				}
				m_sceneCtrl.AddActor(_1);
				m_decorateCtrl.UpdateView();
				m_charUICtrl.Init();
			}
		};
		putOnHomeSceneCustomizeObjectNetTask.Start();
	}

	private void StartPutOffSceneObjNetTask(HomeSceneCustsomizePosType _1)
	{
		PutOffHomeSceneCustomizeObjectNetTask putOffHomeSceneCustomizeObjectNetTask = new PutOffHomeSceneCustomizeObjectNetTask(_1);
		putOffHomeSceneCustomizeObjectNetTask.EventOnStop += (Task task) =>
		{
			PutOffHomeSceneCustomizeObjectNetTask putOffHomeSceneCustomizeObjectNetTask2 = task as PutOffHomeSceneCustomizeObjectNetTask;
			if (putOffHomeSceneCustomizeObjectNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(putOffHomeSceneCustomizeObjectNetTask2.Result);
			}
			else
			{
				m_sceneCtrl.RemoveActor(_1);
				m_charUICtrl.Init();
				m_decorateCtrl.UpdateView();
			}
		};
		putOffHomeSceneCustomizeObjectNetTask.Start();
	}

	private void StartGetHomeSceneObjectGiftNetTask(HomeSceneCustsomizePosType _1)
	{
		GetHomeSceneObjectGiftNetTask getHomeSceneObjectGiftNetTask = new GetHomeSceneObjectGiftNetTask(_1);
		getHomeSceneObjectGiftNetTask.EventOnStop += (Task task) =>
		{
			GetHomeSceneObjectGiftNetTask returnTask = task as GetHomeSceneObjectGiftNetTask;
			if (returnTask.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(returnTask.Result);
			}
			else
			{
				HomeSceneActorBase actorByPos = m_sceneCtrl.GetActorByPos(_1);
				int num = ConfigDataUtils._0024mGb(ConfigableConstId.ConfigableConstId_HomeGiftEffId);
				ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(num);
				float num2 = ((configDataCharacterEffectInfo.HoldTime > 0f) ? configDataCharacterEffectInfo.HoldTime : 1.3f);
				if (actorByPos != null)
				{
					Singleton<ParticleManager>.Instance._0024yob(new EfxOptions
					{
						EfxId = num,
						Offset = new Vector3(0f, 0f, 0f),
						Parent = actorByPos.transform.parent.transform,
						AutoRelease = true
					});
					LockUITask.ShowLockUI(LockUIType.GameLock);
				}
				Singleton<TimerManager>.Instance.Start(num2, () =>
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

	private void OnQuickCb(UIControllerBase _1)
	{
		if (!IsPlayTimeLine)
		{
			QuickEnterUITask.SetBelongUITask(this);
		}
	}

	private void OnWatchCb(UIControllerBase _1)
	{
		if (!IsPlayTimeLine)
		{
			m_curUIState = HomeMainUIState.SceneShow;
			SetMainUIShow(_1: false);
		}
	}

	private void OnReturnCb(UIControllerBase _1)
	{
		if (!IsPlayTimeLine)
		{
			m_curUIState = HomeMainUIState.Main;
			SetMainUIShow(_1: true);
		}
	}

	public void SetMainUIShow(bool _1)
	{
		PlayUIProcess(m_mainCtrl.CreateInOutProcess(_1));
		m_mainCtrl.m_signGroupDummy.SetActiveSafely(_1);
		m_bubbleCtrl.SetActiveSafely(_1);
		m_charUICtrl.SetActiveSafely(_1);
	}

	private void OnReputationCb(UIControllerBase _1)
	{
		if (!IsPlayTimeLine && !UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_HomeReputation))
		{
			HomeHeroReputationUITask.StartTask(m_currIntent);
		}
	}

	private void OnHomeXianLinCb(UIControllerBase _1)
	{
		if (HomeUtility.IsAutoOpen())
		{
			HomeXianLinMainUITask.StartUITask(m_currIntent);
		}
	}

	private void OnSceneSetCb(UIControllerBase _1)
	{
		m_curUIState = HomeMainUIState.Decorate;
		EnablePipelineStateMask(PipeLineStateMaskType.LayerChg);
		StartUpdatePipeLine();
	}

	private void OnBack(UIControllerBase _1)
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

	private void HomeDecorateUI_OnBack(UIControllerBase _1)
	{
		m_curUIState = HomeMainUIState.Main;
		EnablePipelineStateMask(PipeLineStateMaskType.LayerChg);
		StartUpdatePipeLine();
	}

	private void HomeDecorateUI_OnSetSaveCb(UIControllerBase _1)
	{
	}

	private void HomeDecorateUI_OnWatchCb(UIControllerBase _1)
	{
		m_decorateCtrl.UpdateCameraSetting();
	}

	public void SetCameraLookAtPos(HomeSceneCustsomizePosType _1, Action _1 = null)
	{
		m_sceneCtrl.SetCameraLookAtPos(_1);
	}
}
