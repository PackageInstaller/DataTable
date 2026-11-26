using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageBattlePetCatch")]
public class PageBattlePetCatch : Page, IEscSystem, IUISystem, IUpdateSystem
{
	private const string ON_CLOSE = "onClose";

	private const string ON_PET_CATCH = "onPetCatch";

	private const string ON_PET_CATCH_LEFT = "onPetCatchLeft";

	private const string ON_PET_CATCH_RIGHT = "onPetCatchRight";

	private const string ON_BATTLE_PET_CATCH_BONUS_ACTIVATE = "onBattlePetCatchBonusActivate";

	private const string GO_PET_CATCH = "goPetCatch";

	private const string GO_MASK = "goMask";

	private const string ACTIVE_SHORT_KEY = "active_shortKey";

	private const string ACTIVE_BEGIN_CATCH_KEY = "active_beginCatchKey";

	private const string TOGGLE_BATTLE_PET_CATCH_BONUS = "toggleBattlePetCatchBonus";

	private const string LIST_CARD_ITEM = "list_cardItem";

	private const string MODULE_CAPTURE = "moduleCapture";

	private const string MODULE_SCAN_PET_TIP = "moduleScanPetTip";

	private const string MODULE_USE_SCAN_ITEM = "moduleUseScanItem";

	private const string MODULE_USE_PROBABILITY_BUFF_ITEM = "moduleUseProbabilityBuffItem";

	private const string MODULE_USE_LOCK_HP_BUFF_ITEM = "moduleUseLockHpBuffItem";

	private const string MODULES_BATTLE_PET_CATCH_BONUS = "modulesBattlePetCatchBonus";

	private const string CELL_PET_CARD_POINT1 = "cellPetCardPoint1";

	private const string CELL_PET_CARD_POINT2 = "cellPetCardPoint2";

	private const string RECOMMEND_R = "recommend_R";

	private const string RECOMMEND_L = "recommend_L";

	private const string RECT_HANDLE = "rect_Handle";

	private const string PET_CATCH_TIPS_ROOT = "PetCatchTipsRoot";

	private const string PET_CATCH_TIPS_ANIM = "PetCatchTipsAnim";

	private const string ROOT = "root";

	private const string LEFT_BTN_ANIMATION = "LeftBtnAnimation";

	private const string RIGHT_BTN_ANIMATION = "RightBtnAnimation";

	private const string ANIM = "anim";

	private const string PET_CATCH_ROOT = "PetCatchRoot";

	private const string ADDITION_MODULE = "AdditionModule";

	private const string QUICKITEMBAR_BTN = "quickItemBarBtn";

	private const string LOCK_TARGET_POINT = "HitPoint";

	private const uint MAX_CARD_COUNT_DISPLAY = 9999u;

	private const int SCAN_LENS_DEFAULT_ITEM_ID = 1800001;

	private const int RES_TYPE_COMMON_ITEM = 3;

	private const string TIMER_PLAYING_ANIM = "playingAnim";

	private const string TIMER_CLOSE_PAGE = "closePage";

	private const string TIMER_INIT_ANIM_PREFIX = "initAnim_";

	private static readonly float[] InitCardAnimDelays = new float[6] { 0.033f, 0.067f, 0.133f, 0.233f, 0.367f, 0.533f };

	private static readonly Dictionary<int, float> ScanScalePosMap = new Dictionary<int, float>
	{
		[0] = 180f,
		[1] = 100f,
		[2] = 18f
	};

	private Animation m_anim;

	private Animation m_petCatchTipsAnim;

	private RectTransform m_petCatchTipsRoot;

	private RectTransform m_root;

	private RectTransform m_rectHandle;

	private RectTransform m_petCatchRoot;

	private RectTransform m_additionModule;

	private LButton m_quickItemBarBtn;

	private Animator m_leftBtnAnimator;

	private Animator m_rightBtnAnimator;

	private LList m_listCard;

	private TableComponent<CellCaptureCardInfo> m_table;

	private TimerComponent m_timerComponent;

	private ModuleCapture m_moduleCapture;

	private ModuleScanPetTip m_moduleScanPetTip;

	private ModuleCatchUseBuffItemScan m_moduleUseScanItem;

	private ModuleCatchUseBuffItemProbability m_moduleUseProbabilityBuffItem;

	private ModuleCatchUseBuffItemLockHp m_moduleUseLockHpBuffItem;

	private ModuleBattlePetCatchBonus m_moduleBattlePetCatchBonus;

	private CellActivityPoint m_cellActivityPoint1;

	private CellActivityPoint m_cellActivityPoint2;

	private List<CellActivityPoint> m_cellActivityPointList = new List<CellActivityPoint>();

	private LDynamicModule m_bonusDynamicModule;

	private readonly List<CaptureBallData> m_sphereDatas = new List<CaptureBallData>();

	private readonly Dictionary<int, CellCaptureCardInfo> m_cardCellBySphereId = new Dictionary<int, CellCaptureCardInfo>();

	private CaptureBallData m_selectData;

	private GameObjectBinderWrapBool m_recommendR;

	private GameObjectBinderWrapBool m_recommendL;

	private IReadOnlyList<int> m_cardCostList = TDGameTable.QueryList(ConstType.STARLINK_CARD_COST);

	private int m_cardListNum = TDGameTable.QueryInt(ConstType.STARLINK_EVERY_PAGE_CARD_NUM);

	private readonly Dictionary<int, float> m_catchProbabilityBySphereId = new Dictionary<int, float>();

	private int m_tuijianSphereId;

	private bool m_registered;

	private bool m_frontSightAnimPlayed;

	private bool m_isMove;

	private bool m_inLockStayState;

	private bool m_isShowingTip = true;

	private bool m_catchBonusActivated;

	private int m_lockTargetId;

	private int m_frameStage;

	private int m_scanScale;

	private float m_selectChangeDuration = 0.5f;

	private Tween m_moveTween;

	private Action<int> m_scanFunc;

	private Vector3 m_firstLockPos;

	private bool m_compensateMove;

	private bool m_rootInited;

	private float m_startTime;

	private float m_startCompensateTime;

	private float m_moveDeltaTime;

	private int m_selectList;

	public bool isClose;

	public bool catchIsStart;

	public bool bBlockHand;

	public bool isPlayingAnim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listCard = bind.Get<LList>("list_cardItem");
		m_anim = bind.GetComponent<Animation>("anim");
		m_petCatchTipsAnim = bind.GetComponent<Animation>("PetCatchTipsAnim");
		m_petCatchTipsRoot = bind.GetComponent<RectTransform>("PetCatchTipsRoot");
		m_root = bind.GetComponent<RectTransform>("root");
		m_rectHandle = bind.GetComponent<RectTransform>("rect_Handle");
		m_petCatchRoot = bind.GetComponent<RectTransform>("PetCatchRoot");
		m_additionModule = bind.GetComponent<RectTransform>("AdditionModule");
		m_quickItemBarBtn = bind.GetComponent<LButton>("quickItemBarBtn");
		m_quickItemBarBtn.onClick.AddListener(OnClickQuickItemBarBtn);
		m_leftBtnAnimator = bind.GetComponent<Animator>("LeftBtnAnimation");
		m_rightBtnAnimator = bind.GetComponent<Animator>("RightBtnAnimation");
		m_recommendR = new GameObjectBinderWrapBool("recommend_R", bind);
		m_recommendL = new GameObjectBinderWrapBool("recommend_L", bind);
		bind.SetAction("onClose", OnClickClose);
		bind.SetAction("onPetCatch", OnPetCatch);
		bind.SetAction("onPetCatchLeft", OnPetCatchLeft);
		bind.SetAction("onPetCatchRight", OnPetCatchRight);
		bind.SetActionString("onBattlePetCatchBonusActivate", OnBattlePetCatchBonusActivate);
	}

	public override void Created()
	{
		m_timerComponent = AddComponent<TimerComponent>();
		m_table = AddComponent<TableComponent<CellCaptureCardInfo>>();
		if (m_listCard != null)
		{
			m_listCard.onAddHandler = OnListAddCell;
			m_listCard.onDeleteHandler = OnListDeleteCell;
		}
		UIBinding uIBinding = bind.Get<UIBinding>("moduleCapture");
		if (uIBinding != null)
		{
			m_moduleCapture = AddModule<ModuleCapture, GameObject>(this, uIBinding.gameObject);
		}
		UIBinding uIBinding2 = bind.Get<UIBinding>("moduleScanPetTip");
		if (uIBinding2 != null)
		{
			m_moduleScanPetTip = AddModule<ModuleScanPetTip, GameObject>(this, uIBinding2.gameObject);
		}
		UIBinding uIBinding3 = bind.Get<UIBinding>("moduleUseScanItem");
		if (uIBinding3 != null)
		{
			m_moduleUseScanItem = AddModule<ModuleCatchUseBuffItemScan, GameObject>(this, uIBinding3.gameObject);
			ModuleCatchUseBuffItemScan moduleUseScanItem = m_moduleUseScanItem;
			moduleUseScanItem.onModuleDataChanged = (Action)Delegate.Combine(moduleUseScanItem.onModuleDataChanged, new Action(OnCatchBuffModuleDataChanged));
			ModuleCatchUseBuffItemScan moduleUseScanItem2 = m_moduleUseScanItem;
			moduleUseScanItem2.onModuleUseScan = (Action)Delegate.Combine(moduleUseScanItem2.onModuleUseScan, new Action(OnCatchBuffScanUesing));
		}
		UIBinding uIBinding4 = bind.Get<UIBinding>("moduleUseProbabilityBuffItem");
		if (uIBinding4 != null)
		{
			m_moduleUseProbabilityBuffItem = AddModule<ModuleCatchUseBuffItemProbability, GameObject>(this, uIBinding4.gameObject);
			ModuleCatchUseBuffItemProbability moduleUseProbabilityBuffItem = m_moduleUseProbabilityBuffItem;
			moduleUseProbabilityBuffItem.onModuleDataChanged = (Action)Delegate.Combine(moduleUseProbabilityBuffItem.onModuleDataChanged, new Action(OnCatchBuffModuleDataChanged));
		}
		UIBinding uIBinding5 = bind.Get<UIBinding>("moduleUseLockHpBuffItem");
		if (uIBinding5 != null)
		{
			m_moduleUseLockHpBuffItem = AddModule<ModuleCatchUseBuffItemLockHp, GameObject>(this, uIBinding5.gameObject);
			ModuleCatchUseBuffItemLockHp moduleUseLockHpBuffItem = m_moduleUseLockHpBuffItem;
			moduleUseLockHpBuffItem.onModuleDataChanged = (Action)Delegate.Combine(moduleUseLockHpBuffItem.onModuleDataChanged, new Action(OnCatchBuffModuleDataChanged));
		}
		UIBinding uIBinding6 = bind.Get<UIBinding>("cellPetCardPoint1");
		if (uIBinding6 != null)
		{
			m_cellActivityPoint1 = AddModuleMulti<CellActivityPoint, GameObject>(this, uIBinding6.gameObject);
		}
		UIBinding uIBinding7 = bind.Get<UIBinding>("cellPetCardPoint2");
		if (uIBinding7 != null)
		{
			m_cellActivityPoint2 = AddModuleMulti<CellActivityPoint, GameObject>(this, uIBinding7.gameObject);
		}
		m_cellActivityPointList.Add(m_cellActivityPoint1);
		m_cellActivityPointList.Add(m_cellActivityPoint2);
		m_bonusDynamicModule = bind.Get<LDynamicModule>("modulesBattlePetCatchBonus");
		if (m_bonusDynamicModule != null)
		{
			m_bonusDynamicModule.AddToggleModuleDef("moduleBattlePetCatchBonus", "UI/Pages/PetBox/modulePetCatchBonus");
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterEvents();
		m_moduleCapture?.PreOpenCatch();
		bind.SetBool("active_shortKey", AppConfigManager.IsMobilePlatformForUI);
		bind.SetBool("active_beginCatchKey", !AppConfigManager.IsMobilePlatformForUI);
		UpdateScanTip();
		string text = "PageBattlePetCatch/MainQuickItemBar";
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, text ?? "", 5, m_quickItemBarBtn.gameObject.transform as RectTransform, new Vector2(-63f, 0f), LuaCallMode.Self);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		isClose = false;
		catchIsStart = false;
		bBlockHand = true;
		isPlayingAnim = false;
		m_frontSightAnimPlayed = false;
		m_isMove = false;
		m_inLockStayState = false;
		m_lockTargetId = 0;
		m_frameStage = 0;
		m_scanScale = 0;
		m_selectChangeDuration = 0.5f;
		m_firstLockPos = Vector3.zero;
		m_compensateMove = false;
		m_rootInited = false;
		m_startTime = 0f;
		m_startCompensateTime = 0f;
		m_moveDeltaTime = 0f;
		m_isShowingTip = true;
		bind.SetBool("goMask", val: false);
		bind.SetBool("goPetCatch", val: true);
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.PetCatch);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnReconnected);
	}

	public override void OnClose()
	{
		UnregisterEvents();
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnReconnected);
		AzurWorld.PetCatchManagerMgr?.ExitSinglePetCatch();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		ShowCoreShortcuts(show: false);
		bind.SetString("toggleBattlePetCatchBonus", string.Empty);
		ClearAllTimers();
		KillMoveTween();
		m_scanFunc = null;
		m_lockTargetId = 0;
		m_inLockStayState = false;
		m_isMove = false;
		m_firstLockPos = Vector3.zero;
		m_compensateMove = false;
		m_rootInited = false;
		m_startTime = 0f;
		m_startCompensateTime = 0f;
		m_moveDeltaTime = 0f;
		if (!UIManager.IsPageShowed("pageGetPet"))
		{
			AzurWorld.HUDMgr.SetAllVisible(visible: true);
		}
		UIManager.uiListenerMiddleware?.ControlTimeLock("pageBattlePetCatch", isLock: false);
		UIManager.CancelPreload("pageGetPet", 5f);
		base.OnClose();
	}

	public override void Destroy()
	{
		ClearAllTimers();
		KillMoveTween();
		m_cardCellBySphereId.Clear();
		m_sphereDatas.Clear();
		base.Destroy();
	}

	public void OnUpdate(float deltaTime)
	{
		switch (m_frameStage)
		{
		case 0:
			InitUseBuffItem();
			UpdateScanTip();
			InitCardData();
			m_frameStage = 1;
			break;
		case 1:
			InitCardInfo();
			m_frameStage = 2;
			break;
		case 2:
			PlayInitAnim();
			m_frameStage = 3;
			break;
		case 3:
			PlayFrontSightAnimNormal(forcedPlay: true);
			PlayFrontSightAnim(isActive: true);
			m_frameStage = 4;
			break;
		case 4:
			ShowCoreShortcuts(show: true);
			m_frameStage = 5;
			break;
		case 5:
			m_frameStage = 6;
			break;
		}
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			OnClickClose();
		}
	}

	public bool Check(UIOptions options)
	{
		if (CheckInitCardData() < 0)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_noPetcatchitem"));
			return false;
		}
		return true;
	}

	private void RegisterEvents()
	{
		if (!m_registered)
		{
			m_registered = true;
			AddBattleDataListener();
			EventAdapter<EWorldEvent>.instance?.Listen(EWorldEvent.PetCatchCameraLockTarget, OnEventCameraEnterTarget);
			EventAdapter<EWorldEvent>.instance?.Listen(EWorldEvent.PetCatchCameraLoseTarget, OnEventCameraExitTarget);
			InputManager.AddSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, OnListenMouseScrollWheel);
			InputManager.AddKeyListener(EInputKeyType.ECardsBar, OnClickCardsBar);
			InputManager.AddKeyListener(EInputKeyType.EMainQuickItemBar, OnClickMainQuickItemBar);
			InputManager.AddKeyListener(EInputKeyType.EPageBattlePetCatchLongPressQuit, OnLongPressQuit);
			InputManager.AddKeyListener(EInputKeyType.EPageBattlePetCatchPrevCard, OnPrevCard);
			InputManager.AddKeyListener(EInputKeyType.EPageBattlePetCatchNextCard, OnNextCard);
			InputManager.AddKeyListener(EInputKeyType.EPageBattlePetCatchPrevCardTab, OnPrevCardTab);
			InputManager.AddKeyListener(EInputKeyType.EPageBattlePetCatchNextCardTab, OnNextCardTab);
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			UIManager.RegisterEvent(EUIStatus.Showed, OnUIPageShowed);
			UIManager.RegisterEvent(EUIStatus.Closed, OnUIPageClosed);
			UpdateSource.AddLateUpdateEventHandler(OnLateUpdateDisplayFollow, "PageBattlePetCatch.OnLateUpdateDisplayFollow");
		}
	}

	private void UnregisterEvents()
	{
		if (m_registered)
		{
			m_registered = false;
			RemoveBattleDataListener();
			EventAdapter<EWorldEvent>.instance?.Cancel(EWorldEvent.PetCatchCameraLockTarget, OnEventCameraEnterTarget);
			EventAdapter<EWorldEvent>.instance?.Cancel(EWorldEvent.PetCatchCameraLoseTarget, OnEventCameraExitTarget);
			InputManager.RemoveSingleAxisListener(InputManager.EInputSingleAxisType.EMainMouseScroll, OnListenMouseScrollWheel);
			InputManager.RemoveKeyListener(EInputKeyType.ECardsBar, OnClickCardsBar);
			InputManager.RemoveKeyListener(EInputKeyType.EMainQuickItemBar, OnClickMainQuickItemBar);
			InputManager.RemoveKeyListener(EInputKeyType.EPageBattlePetCatchLongPressQuit, OnLongPressQuit);
			InputManager.RemoveKeyListener(EInputKeyType.EPageBattlePetCatchPrevCard, OnPrevCard);
			InputManager.RemoveKeyListener(EInputKeyType.EPageBattlePetCatchNextCard, OnNextCard);
			InputManager.RemoveKeyListener(EInputKeyType.EPageBattlePetCatchPrevCardTab, OnPrevCardTab);
			InputManager.RemoveKeyListener(EInputKeyType.EPageBattlePetCatchNextCardTab, OnNextCardTab);
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			UIManager.UnregisterEvent(EUIStatus.Showed, OnUIPageShowed);
			UIManager.UnregisterEvent(EUIStatus.Closed, OnUIPageClosed);
			UpdateSource.RemoveLateUpdateEventHandler(OnLateUpdateDisplayFollow);
		}
	}

	private void AddBattleDataListener()
	{
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.handler?.AddUIEventHandler(OnEventPetCatch);
	}

	private void RemoveBattleDataListener()
	{
		(EntityManager.MainPlayer?.GetEntity<PlayerEntity>())?.handler?.RemoveUIEventHandler(OnEventPetCatch);
	}

	private void OnPetCatch()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EMainPetStartCatch, isPress: true);
	}

	private void OnPetCatchLeft()
	{
		AzurWorld.PetCatchManagerMgr?.LeftSelect();
	}

	private void OnPetCatchRight()
	{
		AzurWorld.PetCatchManagerMgr?.RightSelect();
	}

	private void OnClickClose()
	{
		if (catchIsStart || isClose)
		{
			return;
		}
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		isClose = true;
		m_anim?.Play("anim_capture_hide");
		m_moduleScanPetTip?.PlayHide();
		m_timerComponent?.RemoveTimer("closePage");
		m_timerComponent?.AddTimerOnce("closePage", (float _) =>
		{
			UIManager.Close(name);
			if (UIManager.GetPage("PageQuickItemBar") != null)
			{
				UIManager.Close("PageQuickItemBar");
			}
		}, 0.167f);
	}

	private void OnClickMainQuickItemBar(bool isPress)
	{
		if (isPress && !catchIsStart)
		{
			AzurWorld.QuickItemMgr.isClickMainQuickItemBar = true;
		}
	}

	private void OnClickCardsBar(bool isPress)
	{
		if (isPress)
		{
			SwitchCardsBar();
		}
	}

	private void SwitchCardsBar(int delta = 1)
	{
		if (catchIsStart)
		{
			return;
		}
		m_selectList = (m_selectList + delta) % m_cellActivityPointList.Count;
		for (int i = 0; i < m_cellActivityPointList.Count; i++)
		{
			if (m_selectList == i)
			{
				m_cellActivityPointList.get_Item(i).SetOn(isOn: true);
			}
			else
			{
				m_cellActivityPointList.get_Item(i).SetOn(isOn: false);
			}
		}
		int num = m_selectList * m_cardListNum;
		int num2 = 0;
		if (m_selectData != null)
		{
			for (int j = 0; j < m_sphereDatas.Count; j++)
			{
				if (m_sphereDatas.get_Item(j)?.sphereId == m_selectData.sphereId)
				{
					num2 = j;
					break;
				}
			}
		}
		int num3 = num2 % m_cardListNum;
		if (num3 != 0)
		{
			int num4 = num + num3;
			CaptureBallData captureBallData = null;
			captureBallData = ((num4 >= m_sphereDatas.Count) ? new CaptureBallData
			{
				sphereId = num4,
				cnt = 0,
				quality = 0,
				type = 0
			} : m_sphereDatas.get_Item(num4));
			m_selectData = captureBallData;
		}
		UpdateAllCardRecommend();
		m_cardCellBySphereId.Clear();
		m_listCard.ReloadData();
		CaptureBallData captureBallData2 = null;
		captureBallData2 = m_sphereDatas.get_Item(num);
		if (captureBallData2 != null)
		{
			onClick_sphere(captureBallData2.sphereId, captureBallData2.cnt, captureBallData2.quality, captureBallData2.type);
		}
		UpdateRecommendDisplay();
		UpdateAllCardRecommend(isRecommended: true);
	}

	private void OnClickQuickItemBarBtn()
	{
		if (!catchIsStart && AzurWorld.QuickItemMgr.isQuickItemManagerSystemUnlock)
		{
			AzurWorld.QuickItemMgr.isClickMainQuickItemBar = true;
		}
	}

	private void OnListenMouseScrollWheel(float dv)
	{
		if (m_moduleUseScanItem != null && m_scanFunc != null && m_moduleUseScanItem.CheckOpenScanList())
		{
			int scanScale = m_scanScale;
			if (dv < 0f)
			{
				m_scanScale++;
			}
			else if (dv > 0f)
			{
				m_scanScale--;
			}
			m_scanScale = Mathf.Clamp(m_scanScale, 0, 2);
			if (scanScale != m_scanScale)
			{
				m_scanFunc(m_scanScale);
				AudioManager.Play("Play_SFX_System_UI_CatchLens_Switch");
				RefreshScanScalePos(m_scanScale);
			}
		}
	}

	public void set_select(bool select)
	{
		bind.SetBool("goPetCatch", !select);
	}

	public void onClick_sphere(int sphereId, int cnt, int quality, int selectType = 0)
	{
		if (m_selectData != null && m_selectData.sphereId == sphereId)
		{
			return;
		}
		isPlayingAnim = true;
		m_timerComponent?.RemoveTimer("playingAnim");
		m_timerComponent?.AddTimerOnce("playingAnim", (float _) =>
		{
			isPlayingAnim = false;
		}, 0.2f);
		int oldSphereId = m_selectData?.sphereId ?? 0;
		foreach (KeyValuePair<int, CellCaptureCardInfo> item in m_cardCellBySphereId)
		{
			item.Value?.PlaySelectAnim(oldSphereId, sphereId);
		}
		CaptureBallData captureBallData = FindBallData(sphereId) ?? new CaptureBallData
		{
			sphereId = sphereId,
			cnt = cnt,
			quality = quality,
			type = GetBallTypeByItemId((uint)sphereId)
		};
		captureBallData.cnt = cnt;
		captureBallData.quality = quality;
		captureBallData.type = ((captureBallData.type > 0) ? captureBallData.type : selectType);
		m_selectData = captureBallData;
		ApplySelectedBall(m_selectData, cacheToPrefs: true);
	}

	public void OnSetScanSelectState(Action<int> func)
	{
		m_scanFunc = func;
	}

	public void onSetScanScalePos(int keyId)
	{
		m_scanScale = keyId;
		RefreshScanScalePos(keyId);
	}

	public void onQuickItemBarUseScanItem(int itemId)
	{
		m_moduleUseScanItem?.SendScanPetInfo(itemId);
	}

	public void onQuickItemBarUseLuckyMealItem()
	{
		m_moduleUseProbabilityBuffItem?.OnKeyUseBuffItem();
	}

	public void onQuickItemBarUseMercyMealItem()
	{
		m_moduleUseLockHpBuffItem?.OnKeyUseBuffItem();
	}

	private void OnEventPetCatch(EUIEventType type, BaseEventArgs args)
	{
		if (type != EUIEventType.PetCatchNotice || args == null || !(args is PetCatchNoticeArgs petCatchNoticeArgs))
		{
			return;
		}
		switch (petCatchNoticeArgs.noticeType)
		{
		case "noticeExitCatch":
			UIManager.Close(name);
			break;
		case "noticeSelectStart":
			m_isShowingTip = false;
			TrySetCatchBonusTipVisible(visible: false);
			break;
		case "noticeSelectEnd":
			m_isShowingTip = true;
			TrySetCatchBonusTipVisible(visible: true);
			break;
		case "noticeCatchPress":
			m_selectChangeDuration = ((petCatchNoticeArgs.selectChangeDuration > 0f) ? petCatchNoticeArgs.selectChangeDuration : 0.5f);
			if (petCatchNoticeArgs.entityId == 0)
			{
				OnLeftBtnEff();
			}
			else
			{
				OnRightBtnEff();
			}
			break;
		case "noticeCatchStart":
			bind.SetBool("goMask", val: true);
			if (petCatchNoticeArgs.catchIsSucc)
			{
				TryPreloadGetPetPage();
			}
			RefreshCardNumFromBag();
			m_isShowingTip = false;
			TrySetCatchBonusTipVisible(visible: false);
			ShowCoreShortcuts(show: false);
			break;
		case "noticeSendStartCatch":
			if (m_selectData == null || m_selectData.cnt <= 0)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_pet_catchitem_not_enough"));
				break;
			}
			catchIsStart = true;
			if (UIManager.GetPage("PageQuickItemBar") != null)
			{
				UIManager.Close("PageQuickItemBar");
			}
			AzurWorld.PetCatchManagerMgr?.SingleSendPetCatch();
			PlayCardListUnSelectAnim();
			m_moduleUseScanItem?.OnLimitScanPet();
			m_anim?.Play("anim_capture_play");
			m_moduleUseProbabilityBuffItem?.OnStartCatch();
			m_moduleUseLockHpBuffItem?.OnStartCatch();
			break;
		case "noticeCatchEnterMsgReceive":
		{
			EnsureCatchBonusModuleLoaded();
			List<CatchPetInfo> petInfos = petCatchNoticeArgs.petInfos;
			if (petInfos != null && petInfos.Count > 0)
			{
				if (m_moduleBattlePetCatchBonus != null && m_catchBonusActivated)
				{
					SetPetCatchBonusData(petInfos);
				}
				AzurWorld.PetCatchManagerMgr?.SelectMonsterIdx(AzurWorld.PetCatchManagerMgr?.GetCatchCurSelectIndex() ?? (-1));
				if (m_selectData != null)
				{
					ApplySelectedBall(m_selectData, cacheToPrefs: false);
				}
			}
			break;
		}
		}
	}

	private void OnEventCameraEnterTarget(EWorldEvent id, VarList args)
	{
		EntityHandle selectedMonsterEntityHandle = GetSelectedMonsterEntityHandle();
		if (selectedMonsterEntityHandle?.entity != null && CanEntityBeChosen(selectedMonsterEntityHandle) && selectedMonsterEntityHandle.entity.data.entityId != m_lockTargetId)
		{
			m_isMove = true;
			UpdateCatchProbabilityDict();
		}
	}

	private void UpdateCatchProbabilityDict()
	{
		m_catchProbabilityBySphereId.Clear();
		EntityHandle selectedMonsterEntityHandle = GetSelectedMonsterEntityHandle();
		if (selectedMonsterEntityHandle?.entity == null)
		{
			return;
		}
		AliveData aliveData = null;
		int catchModulus = 0;
		int catchRadianModulus = 0;
		if (selectedMonsterEntityHandle.entity is MonsterEntity monsterEntity)
		{
			aliveData = monsterEntity.data;
			catchModulus = (monsterEntity.data?.catchProperty?.catchModulus).GetValueOrDefault();
			catchRadianModulus = (monsterEntity.data?.catchProperty?.catchRadianModulus).GetValueOrDefault();
		}
		else if (selectedMonsterEntityHandle.entity is KiBoBossEntity kiBoBossEntity)
		{
			aliveData = kiBoBossEntity.data;
			catchModulus = (kiBoBossEntity.data?.catchProperty?.catchModulus).GetValueOrDefault();
			catchRadianModulus = (kiBoBossEntity.data?.catchProperty?.catchRadianModulus).GetValueOrDefault();
		}
		if (aliveData == null)
		{
			return;
		}
		int foodBuffValue = GetFoodBuffValue();
		foreach (CaptureBallData sphereData in m_sphereDatas)
		{
			if (sphereData != null)
			{
				TDPetCatchitem petCatchitem = TDPetCatchitemTable.GetPetCatchitem(sphereData.type);
				if (petCatchitem == null)
				{
					m_catchProbabilityBySphereId.set_Item(sphereData.sphereId, 0f);
					continue;
				}
				float catchSucessPer = PetCatchUtility.GetCatchSucessPer(petCatchitem, catchModulus, catchRadianModulus, aliveData, foodBuffValue);
				m_catchProbabilityBySphereId.set_Item(sphereData.sphereId, catchSucessPer);
			}
		}
		UpdateRecommendedCard();
	}

	private void UpdateRecommendedCard()
	{
		List<(int, float, int, int)> list = new List<(int, float, int, int)>();
		foreach (CaptureBallData sphereData in m_sphereDatas)
		{
			if (sphereData == null || sphereData.type <= 0)
			{
				continue;
			}
			int num = GetBallRarityByItemId((uint)sphereData.sphereId) - 1;
			if (m_cardCostList != null && num >= 0 && num < m_cardCostList.Count)
			{
				int num2 = m_cardCostList.get_Item(num);
				if (num2 > 0 && m_catchProbabilityBySphereId.TryGetValue(sphereData.sphereId, out var value))
				{
					float item = value / (float)num2;
					list.Add((sphereData.sphereId, item, sphereData.cnt, sphereData.type));
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		list.Sort(((int sphereId, float ratio, int cnt, int type) a, (int sphereId, float ratio, int cnt, int type) b) => b.ratio.CompareTo(a.ratio));
		int num3 = -1;
		foreach (var item2 in list)
		{
			if (item2.Item3 > 0)
			{
				(num3, _, _, _) = item2;
				break;
			}
		}
		if (num3 < 0)
		{
			num3 = list.get_Item(0).Item1;
		}
		if (num3 != m_tuijianSphereId)
		{
			UpdateAllCardRecommend();
			m_tuijianSphereId = num3;
			UpdateAllCardRecommend(isRecommended: true);
			UpdateRecommendDisplay();
		}
	}

	private void UpdateRecommendDisplay()
	{
		if (m_tuijianSphereId != 0)
		{
			int num = (GetBallRarityByItemId((uint)m_tuijianSphereId) - 1) / m_cardListNum;
			m_recommendR.Value = num > m_selectList;
			m_recommendL.Value = num < m_selectList;
		}
	}

	private void UpdateAllCardRecommend(bool isRecommended = false)
	{
		if (m_cardCellBySphereId.TryGetValue(m_tuijianSphereId, out var value))
		{
			value.SetRecommend(isRecommended);
		}
	}

	private int GetFoodBuffValue()
	{
		return 0;
	}

	private void OnEventCameraExitTarget(EWorldEvent id, VarList args)
	{
		if (m_lockTargetId == 0)
		{
			return;
		}
		m_lockTargetId = 0;
		m_inLockStayState = false;
		m_firstLockPos = Vector3.zero;
		m_compensateMove = false;
		m_startTime = 0f;
		m_startCompensateTime = 0f;
		m_moveDeltaTime = 0f;
		KillMoveTween();
		m_catchProbabilityBySphereId.Clear();
		m_recommendR.Value = false;
		m_recommendL.Value = false;
		UpdateAllCardRecommend();
		m_tuijianSphereId = 0;
		if (GetSelectedMonsterId() != 0)
		{
			return;
		}
		if (m_root != null)
		{
			AnimationCurve moveCurve = GetMoveCurve(1);
			m_moveTween = m_root.DOLocalMove(Vector3.zero, 0.3f);
			if (moveCurve != null)
			{
				m_moveTween.SetEase(moveCurve);
			}
			else
			{
				m_moveTween.SetEase(Ease.InOutQuad);
			}
			m_moveTween.OnComplete(() =>
			{
				KillMoveTween();
			});
		}
		PlayFrontSightAnim(isActive: false);
	}

	private void OnUIPageShowed(EUIStatus id, VarList args)
	{
		if (id == EUIStatus.Showed && string.Equals(args.GetString(0), "PageQuickItemBar", StringComparison.Ordinal))
		{
			if (m_petCatchRoot != null)
			{
				m_petCatchRoot.localScale = Vector3.zero;
			}
			if (m_additionModule != null)
			{
				m_additionModule.localScale = Vector3.zero;
			}
		}
	}

	private void OnUIPageClosed(EUIStatus id, VarList args)
	{
		if (id == EUIStatus.Closed && string.Equals(args.GetString(0), "PageQuickItemBar", StringComparison.Ordinal))
		{
			if (m_petCatchRoot != null)
			{
				m_petCatchRoot.localScale = Vector3.one;
			}
			if (m_additionModule != null)
			{
				m_additionModule.localScale = Vector3.one;
			}
		}
	}

	private void OnReconnected(EGameConnectStatus id, VarList args)
	{
		catchIsStart = false;
		OnClickClose();
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnReconnected);
	}

	private void InitUseBuffItem()
	{
		if (m_moduleUseScanItem != null)
		{
			int num = AzurWorld.BagMgr.getScanUsingItemId();
			if (num > 0 && AzurWorld.BagMgr.getItemNumByItemId(num) <= 0)
			{
				num = 0;
			}
			int num2 = ((num == 0) ? AzurWorld.BagMgr.getCurScanDefultEquip() : num);
			if (num2 == 0)
			{
				num2 = 1800001;
			}
			if (num2 > 0)
			{
				AzurWorld.BagMgr.setScanUsingItemId(num2);
				m_moduleUseScanItem.SetBuffItemData(num2, 3, 0, isScan: true);
				m_moduleUseScanItem.EnsureScanItemEquipped(num2);
				m_moduleUseScanItem.BindShortCutData(EInputKeyType.EMainPetCatchUseBuffItem3, "T");
			}
		}
	}

	private void OnCatchBuffScanUesing()
	{
		m_moduleBattlePetCatchBonus?.OnPlayScanAnim();
	}

	private void OnCatchBuffModuleDataChanged()
	{
		m_moduleBattlePetCatchBonus?.OnFoodBuffChanged();
		UpdateScanTip();
		UpdateCatchProbabilityDict();
	}

	private void UpdateScanTip()
	{
		if (m_moduleScanPetTip != null)
		{
			int num = AzurWorld.BagMgr.getScanUsingItemId();
			if (num > 0 && AzurWorld.BagMgr.getItemNumByItemId(num) <= 0)
			{
				MJLog.LogError("透镜道具的id或者数目不对");
				num = 0;
			}
			if (num == 0)
			{
				num = AzurWorld.BagMgr.getCurScanDefultEquip();
			}
			int lensLevelByItemId = GetLensLevelByItemId(num);
			if (lensLevelByItemId > 0)
			{
				m_moduleScanPetTip.ShowTip(lensLevelByItemId);
			}
			else
			{
				m_moduleScanPetTip.HideTip();
			}
		}
	}

	private static int GetLensLevelByItemId(int itemId)
	{
		for (int i = 0; i < ModuleCatchUseBuffItem.LensItemIds.Length; i++)
		{
			if (ModuleCatchUseBuffItem.LensItemIds[i] == itemId)
			{
				return i + 1;
			}
		}
		return 0;
	}

	private void InitCardData()
	{
		EnsureCatchBonusModuleLoaded();
		m_sphereDatas.Clear();
		m_selectData = null;
		List<BagManager.CapturePetBallInfo> list = AzurWorld.BagMgr?.GetAllCapturePetBall();
		if (list == null || list.Count == 0)
		{
			return;
		}
		list.Sort((BagManager.CapturePetBallInfo a, BagManager.CapturePetBallInfo b) => GetBallRarityByItemId((uint)(a?.id ?? 0)).CompareTo(GetBallRarityByItemId((uint)(b?.id ?? 0))));
		int cachedSelectedBallType = GetCachedSelectedBallType();
		foreach (BagManager.CapturePetBallInfo item in list)
		{
			if (item != null)
			{
				int id = item.id;
				int num = item.num;
				int quality = item.quality;
				int ballTypeByItemId = GetBallTypeByItemId((uint)id);
				string ballBgByItemId = GetBallBgByItemId((uint)id);
				CaptureBallData captureBallData = new CaptureBallData
				{
					sphereId = id,
					cnt = num,
					quality = quality,
					icon = item.icon,
					type = ballTypeByItemId,
					bg = ballBgByItemId
				};
				m_sphereDatas.Add(captureBallData);
				if (m_selectData == null && captureBallData.cnt > 0)
				{
					m_selectData = CloneBallData(captureBallData);
				}
				if (cachedSelectedBallType >= 0 && captureBallData.type == cachedSelectedBallType && captureBallData.cnt > 0)
				{
					m_selectData = CloneBallData(captureBallData);
				}
			}
		}
	}

	private void InitCardInfo()
	{
		if (m_listCard == null)
		{
			return;
		}
		if (m_selectData != null)
		{
			ApplySelectedBall(m_selectData, cacheToPrefs: false);
			m_selectList = (GetBallRarityByItemId((uint)m_selectData.sphereId) - 1) / m_cardListNum;
			for (int i = 0; i < m_cellActivityPointList.Count; i++)
			{
				if (m_selectList == i)
				{
					m_cellActivityPointList.get_Item(i).SetOn(isOn: true);
				}
				else
				{
					m_cellActivityPointList.get_Item(i).SetOn(isOn: false);
				}
			}
		}
		m_cardCellBySphereId.Clear();
		m_listCard.ReloadData();
		m_rootInited = true;
	}

	private void EnsureCatchBonusModuleLoaded()
	{
		if (!(m_bonusDynamicModule == null) && m_moduleBattlePetCatchBonus == null)
		{
			m_bonusDynamicModule.SetCurrentModuleByKey(this, "moduleBattlePetCatchBonus", ELPrefabLoadType.ForceSync, (ModuleBattlePetCatchBonus module) =>
			{
				m_moduleBattlePetCatchBonus = module;
			});
		}
	}

	private void OnListAddCell(GameObject go, int index, bool isAnim)
	{
		int num = m_selectList * m_cardListNum + index;
		if (go == null || num < 0)
		{
			return;
		}
		CellCaptureCardInfo cellCaptureCardInfo = m_table.Spawn(go, num);
		if (cellCaptureCardInfo != null)
		{
			cellCaptureCardInfo.index = num;
			if (num >= m_sphereDatas.Count)
			{
				cellCaptureCardInfo.SetCardData(num);
				m_cardCellBySphereId.set_Item(num, cellCaptureCardInfo);
				return;
			}
			CaptureBallData captureBallData = m_sphereDatas.get_Item(num);
			cellCaptureCardInfo.SetCardData(new CaptureBallData
			{
				sphereId = captureBallData.sphereId,
				cnt = captureBallData.cnt,
				quality = captureBallData.quality,
				type = captureBallData.type,
				bg = captureBallData.bg
			});
			m_cardCellBySphereId.set_Item(captureBallData.sphereId, cellCaptureCardInfo);
		}
	}

	private void OnListDeleteCell(GameObject go, int index, bool isAnim)
	{
		if (index >= 0 && index < m_sphereDatas.Count)
		{
			CaptureBallData captureBallData = m_sphereDatas.get_Item(index);
			if (captureBallData != null)
			{
				m_cardCellBySphereId.Remove(captureBallData.sphereId);
			}
		}
		m_table.Despawn(index);
	}

	private void RefreshCardNumFromBag()
	{
		List<BagManager.CapturePetBallInfo> list = AzurWorld.BagMgr?.GetAllCapturePetBall();
		if (list == null || list.Count == 0 || m_sphereDatas.Count == 0)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>(list.Count);
		foreach (BagManager.CapturePetBallInfo item in list)
		{
			if (item != null)
			{
				int id = item.id;
				int num = item.num;
				dictionary.set_Item(id, num);
			}
		}
		for (int i = 0; i < m_sphereDatas.Count; i++)
		{
			CaptureBallData captureBallData = m_sphereDatas.get_Item(i);
			if (captureBallData != null)
			{
				if (dictionary.TryGetValue(captureBallData.sphereId, out var value))
				{
					captureBallData.cnt = value;
				}
				else
				{
					captureBallData.cnt = 0;
				}
				if (m_cardCellBySphereId.TryGetValue(captureBallData.sphereId, out var value2))
				{
					value2?.RefreshCardData(new CaptureBallData
					{
						sphereId = captureBallData.sphereId,
						cnt = (int)Math.Min(captureBallData.cnt, 9999L),
						quality = captureBallData.quality,
						type = captureBallData.type,
						icon = captureBallData.icon
					});
				}
			}
		}
		if (m_selectData != null)
		{
			CaptureBallData captureBallData2 = FindBallData(m_selectData.sphereId);
			if (captureBallData2 != null)
			{
				m_selectData.cnt = captureBallData2.cnt;
			}
		}
	}

	private CaptureBallData FindBallData(int sphereId)
	{
		for (int i = 0; i < m_sphereDatas.Count; i++)
		{
			CaptureBallData captureBallData = m_sphereDatas.get_Item(i);
			if (captureBallData != null && captureBallData.sphereId == sphereId)
			{
				return captureBallData;
			}
		}
		return null;
	}

	private CaptureBallData CloneBallData(CaptureBallData src)
	{
		if (src == null)
		{
			return null;
		}
		return new CaptureBallData
		{
			sphereId = src.sphereId,
			cnt = src.cnt,
			quality = src.quality,
			type = src.type,
			icon = src.icon
		};
	}

	private void ApplySelectedBall(CaptureBallData data, bool cacheToPrefs)
	{
		if (data != null && data.sphereId > 0)
		{
			m_selectData = CloneBallData(data);
			int num = GetBallTypeByItemId((uint)data.sphereId);
			if (num <= 0)
			{
				num = data.type;
			}
			m_selectData.type = num;
			AzurWorld.PetCatchManagerMgr?.SetBattleCatchBall(num, (uint)data.sphereId);
			if (cacheToPrefs && num >= 0)
			{
				CacheSelectedBallType(num);
			}
		}
	}

	private int GetBallTypeByItemId(uint itemId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)itemId);
		if (data == null)
		{
			return 0;
		}
		TDPetCatchitem data2 = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId);
		if (data2.type <= 0)
		{
			return data.subId;
		}
		return data2.type;
	}

	private string GetBallBgByItemId(uint itemId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)itemId);
		if (data == null)
		{
			return string.Empty;
		}
		TDPetCatchitem data2 = TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId);
		if (data2.cardBgImg == null || data2.cardBgImg.Length <= 1)
		{
			return string.Empty;
		}
		return data2.cardBgImg[1];
	}

	private int GetBallRarityByItemId(uint itemId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)itemId);
		if (data == null)
		{
			return 0;
		}
		return TDBaseTable<TDPetCatchitemTable, TDPetCatchitem, int>.GetData(data.subId).rarityOrder;
	}

	private int GetCachedSelectedBallType()
	{
		long num = AzurWorld.playerMgr.myPlayerId;
		return PlayerPrefsUtility.GetInt($"{num}_SelectedCapturePetBall", -1, forceNoEncrypt: true);
	}

	private void CacheSelectedBallType(int type)
	{
		long num = AzurWorld.playerMgr.myPlayerId;
		PlayerPrefsUtility.SetInt($"{num}_SelectedCapturePetBall", type, forceNoEncrypt: true);
	}

	private void SetPetCatchBonusData(List<CatchPetInfo> petInfos)
	{
		if (petInfos != null && petInfos.Count != 0)
		{
			m_moduleBattlePetCatchBonus?.SetPetData(petInfos);
		}
	}

	private void PlayInitAnim()
	{
		ClearInitAnimTimers();
		PlayCardListHideAnim();
		if (m_sphereDatas.Count <= 0)
		{
			bBlockHand = false;
			return;
		}
		int selectedId = m_selectData?.sphereId ?? 0;
		for (int i = 0; i < m_cardListNum; i++)
		{
			int orderIndex = i;
			int cellIndex = m_cardListNum - 1 - orderIndex;
			float interval = ((orderIndex < InitCardAnimDelays.Length) ? InitCardAnimDelays[orderIndex] : (0.6f + 0.1f * (float)orderIndex));
			string timerName = string.Format("{0}{1}", "initAnim_", orderIndex);
			m_timerComponent?.AddTimerOnce(timerName, (float _) =>
			{
				if (m_table != null && m_table.TryGetCell(cellIndex + m_selectList * m_cardListNum, out var cell))
				{
					cell?.PlayInitAnim(selectedId);
				}
				if (orderIndex == m_cardListNum - 1)
				{
					bBlockHand = false;
				}
			}, interval);
		}
	}

	private void PlayCardListHideAnim()
	{
		foreach (KeyValuePair<int, CellCaptureCardInfo> item in m_cardCellBySphereId)
		{
			item.Value?.PlayHideAnim();
		}
	}

	private void PlayCardListUnSelectAnim()
	{
		int sphereId = m_selectData?.sphereId ?? 0;
		foreach (KeyValuePair<int, CellCaptureCardInfo> item in m_cardCellBySphereId)
		{
			item.Value?.PlayUnSelectAnim(sphereId);
		}
	}

	private void OnLeftBtnEff()
	{
		m_leftBtnAnimator?.SetTrigger("Pressed");
		PlayFrontSightAnim(isActive: true);
	}

	private void OnRightBtnEff()
	{
		m_rightBtnAnimator?.SetTrigger("Pressed");
		PlayFrontSightAnim(isActive: true);
	}

	private void PlayFrontSightAnim(bool isActive)
	{
		EntityHandle selectedMonsterEntityHandle = GetSelectedMonsterEntityHandle();
		if (selectedMonsterEntityHandle?.entity == null)
		{
			PlayFrontSightAnimNormal(forcedPlay: false);
		}
		else if (isActive && CanEntityBeChosen(selectedMonsterEntityHandle))
		{
			PlayFrontSightAnimActive();
		}
		else
		{
			PlayFrontSightAnimNormal(forcedPlay: false);
		}
	}

	private void PlayFrontSightAnimNormal(bool forcedPlay)
	{
		if ((m_frontSightAnimPlayed || forcedPlay) && m_petCatchTipsAnim != null)
		{
			m_petCatchTipsAnim.Play("anim_battlecapture_frame_normal");
			m_frontSightAnimPlayed = false;
		}
	}

	private void PlayFrontSightAnimActive()
	{
		if (!m_frontSightAnimPlayed && m_petCatchTipsAnim != null)
		{
			m_petCatchTipsAnim.Play("anim_battlecapture_frame_active");
			m_frontSightAnimPlayed = true;
		}
	}

	private void RefreshScanScalePos(int keyId)
	{
		if (!(m_rectHandle == null) && ScanScalePosMap.TryGetValue(keyId, out var value))
		{
			m_rectHandle.anchoredPosition = new Vector2(0f, value);
		}
	}

	private void OnLateUpdateDisplayFollow()
	{
		if (m_rootInited)
		{
			if (m_isMove)
			{
				MoveEnterTarget();
				m_isMove = false;
			}
			SubLockTargetMove();
			if (m_inLockStayState && TryGetCurrentTargetLocalPos(out var localPos) && m_root != null)
			{
				m_root.localPosition = localPos;
			}
		}
	}

	private void SubLockTargetMove()
	{
		if (!m_compensateMove || m_lockTargetId == 0 || !TryGetCurrentTargetLocalPos(out var localPos))
		{
			return;
		}
		float num = Vector3.Distance(localPos, m_firstLockPos);
		float num2 = Mathf.Max(1f, Time.deltaTime * 60f);
		if (num <= num2)
		{
			return;
		}
		KillMoveTween();
		m_firstLockPos = localPos;
		if (m_startTime != 0f)
		{
			m_moveDeltaTime -= Time.time - m_startTime;
			m_startTime = 0f;
		}
		if (m_startCompensateTime != 0f)
		{
			m_moveDeltaTime -= Time.time - m_startCompensateTime;
			m_startCompensateTime = 0f;
		}
		if (m_moveDeltaTime < 0f)
		{
			m_moveDeltaTime = 0.01f;
		}
		m_startCompensateTime = Time.time;
		if (!(m_root == null))
		{
			AnimationCurve moveCurve = GetMoveCurve(0);
			m_moveTween = m_root.DOLocalMove(localPos, m_moveDeltaTime);
			if (moveCurve != null)
			{
				m_moveTween.SetEase(moveCurve);
			}
			else
			{
				m_moveTween.SetEase(Ease.InOutQuad);
			}
			m_moveTween.SetAutoKill(autoKillOnCompletion: false);
			m_moveTween.OnComplete(() =>
			{
				m_inLockStayState = true;
				KillMoveTween();
				m_compensateMove = false;
				m_startCompensateTime = 0f;
			});
		}
	}

	private void MoveEnterTarget()
	{
		if (m_root == null)
		{
			return;
		}
		EntityHandle selectedMonsterEntityHandle = GetSelectedMonsterEntityHandle();
		if (selectedMonsterEntityHandle?.entity == null || !CanEntityBeChosen(selectedMonsterEntityHandle))
		{
			return;
		}
		int entityId = selectedMonsterEntityHandle.entity.data.entityId;
		if (TryGetCurrentTargetLocalPos(out var localPos))
		{
			if (entityId != m_lockTargetId)
			{
				m_lockTargetId = entityId;
			}
			m_inLockStayState = false;
			KillMoveTween();
			m_firstLockPos = localPos;
			m_startTime = Time.time;
			m_startCompensateTime = 0f;
			m_compensateMove = true;
			m_moveDeltaTime = ((m_selectChangeDuration > 0f) ? m_selectChangeDuration : 0.5f);
			AnimationCurve moveCurve = GetMoveCurve(0);
			m_moveTween = m_root.DOLocalMove(localPos, m_moveDeltaTime);
			if (moveCurve != null)
			{
				m_moveTween.SetEase(moveCurve);
			}
			else
			{
				m_moveTween.SetEase(Ease.InOutQuad);
			}
			m_moveTween.SetAutoKill(autoKillOnCompletion: false);
			m_moveTween.OnComplete(() =>
			{
				m_inLockStayState = true;
				KillMoveTween();
				m_compensateMove = false;
			});
			PlayFrontSightAnim(isActive: true);
		}
	}

	private bool TryGetCurrentTargetLocalPos(out Vector3 localPos)
	{
		localPos = Vector3.zero;
		EntityHandle selectedMonsterEntityHandle = GetSelectedMonsterEntityHandle();
		if (selectedMonsterEntityHandle?.entity == null || m_petCatchTipsRoot == null || CameraManager.mainCamera == null)
		{
			return false;
		}
		Transform rawTransform = selectedMonsterEntityHandle.entity.transform.GetRawTransform();
		if (rawTransform == null)
		{
			return false;
		}
		Transform transform = ResolveLockTargetTransform(rawTransform);
		Vector3 position = ((transform != null) ? transform.position : rawTransform.position);
		Vector3 vector = CameraManager.mainCamera.WorldToScreenPoint(position);
		if (vector.z <= 0f)
		{
			return false;
		}
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(m_petCatchTipsRoot, vector, CameraManager.uiCamera, out var localPoint))
		{
			return false;
		}
		localPos = new Vector3(localPoint.x, localPoint.y, 0f);
		return true;
	}

	private Transform ResolveLockTargetTransform(Transform rawTransform)
	{
		if (rawTransform == null)
		{
			return null;
		}
		ModelControl component = rawTransform.GetComponent<ModelControl>();
		if (component != null)
		{
			Transform transByName = component.GetTransByName("HitPoint");
			if (transByName != null)
			{
				return transByName;
			}
		}
		Transform transform = rawTransform.Find("HitPoint");
		if (transform != null)
		{
			return transform;
		}
		return FindChildTransformRecursive(rawTransform, "HitPoint");
	}

	private Transform FindChildTransformRecursive(Transform parent, string targetName)
	{
		if (parent == null || string.IsNullOrEmpty(targetName))
		{
			return null;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i);
			if (!(child == null))
			{
				if (string.Equals(child.name, targetName, StringComparison.Ordinal))
				{
					return child;
				}
				Transform transform = FindChildTransformRecursive(child, targetName);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return null;
	}

	private EntityHandle GetSelectedMonsterEntityHandle()
	{
		PetCatchManager petCatchManagerMgr = AzurWorld.PetCatchManagerMgr;
		if (petCatchManagerMgr == null)
		{
			return null;
		}
		int catchCurSelectIndex = petCatchManagerMgr.GetCatchCurSelectIndex();
		List<EntityHandle> selectMonsterList = petCatchManagerMgr.GetSelectMonsterList();
		if (selectMonsterList == null || catchCurSelectIndex < 0 || catchCurSelectIndex >= selectMonsterList.Count)
		{
			return null;
		}
		return selectMonsterList.get_Item(catchCurSelectIndex);
	}

	private int GetSelectedMonsterId()
	{
		EntityHandle selectedMonsterEntityHandle = GetSelectedMonsterEntityHandle();
		if (selectedMonsterEntityHandle?.entity?.data == null)
		{
			return 0;
		}
		return selectedMonsterEntityHandle.entity.data.entityId;
	}

	private void KillMoveTween()
	{
		if (m_moveTween != null)
		{
			m_moveTween.Kill();
			m_moveTween = null;
		}
	}

	private bool CanEntityBeChosen(EntityHandle entityHandle)
	{
		if (entityHandle?.entity == null)
		{
			return false;
		}
		if (entityHandle.entity is MonsterEntity monsterEntity)
		{
			return monsterEntity.CanBeChosen();
		}
		if (entityHandle.entity is KiBoBossEntity kiBoBossEntity)
		{
			return kiBoBossEntity.CanBeChosen();
		}
		if (entityHandle.entity is KiBoMonsterEntity kiBoMonsterEntity)
		{
			return kiBoMonsterEntity.CanBeChosen();
		}
		return true;
	}

	private AnimationCurve GetMoveCurve(int index)
	{
		if (m_petCatchTipsRoot == null)
		{
			return null;
		}
		LAnimationCurveHolder component = m_petCatchTipsRoot.GetComponent<LAnimationCurveHolder>();
		if (component?.curves == null || index < 0 || index >= component.curves.Count)
		{
			return null;
		}
		return component.curves.get_Item(index);
	}

	private int CheckInitCardData()
	{
		List<BagManager.CapturePetBallInfo> list = AzurWorld.BagMgr?.GetAllCapturePetBall();
		if (list == null || list.Count == 0)
		{
			return -1;
		}
		foreach (BagManager.CapturePetBallInfo item in list)
		{
			if (item != null && item.num > 0)
			{
				return item.quality;
			}
		}
		return -1;
	}

	private void TryPreloadGetPetPage()
	{
		ulong num = AzurWorld.PetCatchManagerMgr?.GetCurCatchPetGuid() ?? 0;
		if (num == 0L)
		{
			MJLog.LogError("预加载判断失败：CurCatchPetGuid 为 0");
			return;
		}
		bool flag = LuaShitManager.PetManager != null && LuaShitManager.PetManager.ContainsKey("gmForceGetPetNew") && LuaShitManager.PetManager.Get<bool>("gmForceGetPetNew");
		if (WorldAdapter.IsFirstGetPet(num) || flag)
		{
			UIManager.PreloadPage("pageGetPet", 60f, (bool _) =>
			{
			});
			AssetPreloader preloader = UIManager.GetPreloader("pageGetPet");
			preloader?.PreloadGameObject("Program/UIScene/pre_petget_ui.prefab", (bool _) =>
			{
			});
			preloader?.PreloadGameObject("Program/UIScene/pre_KiboAddBlack.prefab", (bool _) =>
			{
			});
		}
	}

	private void OnBattlePetCatchBonusActivate(string moduleName)
	{
		if (!string.IsNullOrEmpty(moduleName))
		{
			EnsureCatchBonusModuleLoaded();
			m_catchBonusActivated = true;
			if (TrySetCatchBonusDataFromCache())
			{
				TrySetCatchBonusTipVisible(m_isShowingTip);
			}
		}
	}

	private bool TrySetCatchBonusDataFromCache()
	{
		List<CatchPetInfo> list = AzurWorld.UIBattleDataMgr?.noticeCatchEnterMsgReceiveData?.petInfo;
		if (list == null || list.Count <= 0)
		{
			return false;
		}
		SetPetCatchBonusData(list);
		return true;
	}

	private void TrySetCatchBonusTipVisible(bool visible)
	{
		if (m_catchBonusActivated && m_moduleBattlePetCatchBonus != null)
		{
			if (visible)
			{
				m_moduleBattlePetCatchBonus.ShowTip();
			}
			else
			{
				m_moduleBattlePetCatchBonus.HideTip();
			}
		}
	}

	private void ShowCoreShortcuts(bool show)
	{
		if (InputManager.IsEnableGamePad)
		{
			ShortcutGuidePcManager.ShowSingleShortcut(31, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(33, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(37, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(201, show, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(202, show, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(32, show, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(203, show, isGray: false);
		}
		else
		{
			ShortcutGuidePcManager.ShowSingleShortcut(201, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(202, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(203, isAdd: false, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(31, show, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(32, show, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(33, show, isGray: false);
			ShortcutGuidePcManager.ShowSingleShortcut(37, show, isGray: false);
		}
	}

	private void ClearInitAnimTimers()
	{
		for (int i = 0; i < InitCardAnimDelays.Length; i++)
		{
			m_timerComponent?.RemoveTimer(string.Format("{0}{1}", "initAnim_", i));
		}
	}

	private void ClearAllTimers()
	{
		ClearInitAnimTimers();
		m_timerComponent?.RemoveTimer("playingAnim");
		m_timerComponent?.RemoveTimer("closePage");
		m_timerComponent?.ClearTimer();
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		ShowCoreShortcuts(show: true);
	}

	private void OnLongPressQuit(bool isPress)
	{
		if (isPress)
		{
			OnClickClose();
		}
	}

	private void OnPrevCard(bool isPress)
	{
		OnSwitchCard(-1);
	}

	private void OnNextCard(bool isPress)
	{
		OnSwitchCard(1);
	}

	private void OnSwitchCard(int delta)
	{
		int num = 0;
		if (m_selectData != null)
		{
			for (int i = 0; i < m_sphereDatas.Count; i++)
			{
				if (m_sphereDatas.get_Item(i)?.sphereId == m_selectData.sphereId)
				{
					num = i;
					break;
				}
			}
		}
		int j;
		for (j = num % m_cardListNum + delta; j >= 0 && j < m_cardListNum; j += delta)
		{
			int num2 = m_selectList * m_cardListNum + j;
			if (num2 < m_sphereDatas.Count && m_sphereDatas.get_Item(num2).cnt > 0)
			{
				break;
			}
		}
		if (j >= 0 && j < m_cardListNum)
		{
			j++;
			if (Enum.TryParse<EInputKeyType>($"EMainPetCatchBall{j}", out var result))
			{
				InputManager.OnManualKeyEvent(result, isPress: true);
			}
		}
	}

	private void OnPrevCardTab(bool isPress)
	{
		OnSwitchCardTab(-1);
	}

	private void OnNextCardTab(bool isPress)
	{
		OnSwitchCardTab(1);
	}

	private void OnSwitchCardTab(int delta)
	{
		if (m_selectList + delta >= 0 && m_selectList + delta < m_cellActivityPointList.Count)
		{
			SwitchCardsBar(delta);
		}
	}
}
