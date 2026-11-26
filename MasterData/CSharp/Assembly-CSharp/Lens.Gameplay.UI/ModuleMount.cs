using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using DG.Tweening;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMount : UIModule
{
	public enum DoTweenName
	{
		ImgChangeFill,
		ImgSatietyFill,
		LongPressFill,
		SpeedTxtChange
	}

	public enum SatietyStatus
	{
		LESS = 1,
		MIDDLE,
		FULL
	}

	private const string GO_ROOT = "go_root";

	private const string GO_RIDER = "go_rider";

	private const string GO_MOUNT_DOWN = "go_mountDown";

	private const string GO_MOUNT_UP = "go_mountUp";

	private const string GO_SPEED_BAR = "go_speedBar";

	private const string GO_SPEED_BAR_CONTENT = "go_speedBarContent";

	private const string FILL_AMOUNT_MASK = "fillAmount_mask";

	private const string FILL_AMOUNT_LONG_PRESS = "fillAmount_longPress";

	private const string FILL_AMOUNT_SATIETY = "fillAmount_satiety";

	private const string FILL_AMOUNT_CHANGE = "fillAmount_change";

	private const string TXT_SPEED = "txt_speed";

	private const string COLOR_SATIETY = "color_satiety";

	private const string TOGGLE_DISABLE_MOUNT = "toggle_disableMount";

	private GameObjectBinderWrapBool m_goRoot;

	private GameObjectBinderWrapBool m_goRider;

	private GameObjectBinderWrapBool m_goMountDown;

	private GameObjectBinderWrapBool m_goMountUp;

	private GameObjectBinderWrapBool m_goSpeedBar;

	private GameObjectBinderWrapBool m_goSpeedBarContent;

	private LImageBinderWrapFloat m_fillAmountMask;

	private LImageBinderWrapFloat m_fillAmountLongPress;

	private LImageBinderWrapFloat m_fillAmountSatiety;

	private LImageBinderWrapFloat m_fillAmountChange;

	private LTextBinderWrap<string> m_txtSpeed;

	private LImageBinderWrapColor m_colorSatiety;

	private LToggleBinderWrapBool m_toggleDisableMount;

	private const string RECT_RED_DOT_NORMAL = "rect_redotNormal";

	private const string ANIMATION_TEXT = "ani_txt";

	private const string ANIMATION_SATIETY = "ani_satiety";

	private const string ANIMATION_RIDER_BUTTON = "ani_btn_rider";

	private const string RIDER_TRANSFORM = "rTransRider";

	private RectTransform m_redDotNormalRect;

	private Animation m_textAnimation;

	private Animation m_satietyAnimation;

	private Animation m_riderButtonAnimation;

	private RectTransform m_riderTransform;

	private Dictionary<int, Color> dic_catietyStatusColor = new Dictionary<int, Color>
	{
		[3] = new Color(150f / 255f, 249f / 255f, 1f, 1f),
		[2] = new Color(1f, 0.8588235f, 0.2078431f, 1f),
		[1] = new Color(1f, 0.4941176f, 0.427451f, 1f)
	};

	private Dictionary<int, string> dic_satietyTextColor = new Dictionary<int, string>
	{
		[3] = "#ffffff",
		[2] = "#ffae3b",
		[1] = "#ff7e6d"
	};

	private TimerComponent m_timer;

	private bool? _lastIsMount;

	private int _lastSatietyStatus;

	private double showMaskTime;

	private Dictionary<DoTweenName, Tween> _doTweenMap = new Dictionary<DoTweenName, Tween>();

	private GameObject _btnGo;

	private bool needShowMount;

	private bool isHide;

	private bool isRegistered;

	private bool isPc => AppConfigManager.IsPcPlatformForUI;

	public override void BindComponent()
	{
		base.BindComponent();
		m_redDotNormalRect = bind.GetComponent<RectTransform>("rect_redotNormal");
		m_textAnimation = bind.GetComponent<Animation>("ani_txt");
		m_satietyAnimation = bind.GetComponent<Animation>("ani_satiety");
		m_riderButtonAnimation = bind.GetComponent<Animation>("ani_btn_rider");
		m_riderTransform = bind.GetComponent<RectTransform>("rTransRider");
		m_goRoot = new GameObjectBinderWrapBool("go_root", bind);
		m_goRider = new GameObjectBinderWrapBool("go_rider", bind);
		m_goMountDown = new GameObjectBinderWrapBool("go_mountDown", bind);
		m_goMountUp = new GameObjectBinderWrapBool("go_mountUp", bind);
		m_goSpeedBar = new GameObjectBinderWrapBool("go_speedBar", bind);
		m_goSpeedBarContent = new GameObjectBinderWrapBool("go_speedBarContent", bind);
		m_fillAmountMask = new LImageBinderWrapFloat("fillAmount_mask", bind);
		m_fillAmountLongPress = new LImageBinderWrapFloat("fillAmount_longPress", bind);
		m_fillAmountSatiety = new LImageBinderWrapFloat("fillAmount_satiety", bind);
		m_fillAmountChange = new LImageBinderWrapFloat("fillAmount_change", bind);
		m_txtSpeed = new LTextBinderWrap<string>("txt_speed", bind);
		m_colorSatiety = new LImageBinderWrapColor("color_satiety", bind);
		m_toggleDisableMount = new LToggleBinderWrapBool("toggle_disableMount", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		ConfigTouch(operatorStr: true);
		InfoRefresh();
		RefreshMountCd();
		_doTweenMap = new Dictionary<DoTweenName, Tween>();
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, 76, 8, m_riderTransform, new Vector3(0f, -10f), LuaCallMode.Self);
	}

	public override void OnOpen()
	{
	}

	private void OnESyncMountRouletteServerDataHandler(EMountEvent id, VarList args)
	{
		InfoRefresh();
	}

	private bool CheckUseable()
	{
		if (StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(10))
		{
			return !AzurWorld.FeatureControlMgr.CheckFunctionDisable(10);
		}
		return false;
	}

	public override void OnClose()
	{
		CloseDoTween();
		ConfigTouch(operatorStr: false);
		ShowShortCut(16, isAdd: false, isGray: false);
		ShowShortCut(17, isAdd: false, isGray: false);
		ShowShortCut(18, isAdd: false, isGray: false);
		_btnGo = null;
		if (!m_timer.FindTimer("cdCountDown"))
		{
			m_timer.RemoveTimer("cdCountDown");
		}
		_lastIsMount = null;
		_lastSatietyStatus = -1;
		m_timer.ClearTimer();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	public override void OnShow()
	{
		base.OnShow();
		if (isHide)
		{
			isHide = false;
		}
		RegisterEvents();
		SetShortcutActive(16, isShow: true);
		SetShortcutActive(17, isShow: true);
		SetShortcutActive(18, isShow: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		isHide = true;
		UnRegisterEvents();
		SetShortcutActive(16, isShow: false);
		SetShortcutActive(17, isShow: false);
		SetShortcutActive(18, isShow: false);
	}

	private void RegisterEvents()
	{
		if (!isRegistered)
		{
			LuaShitManager.ShortCutManager.DoMgrAddListenerFunc("ShortCutManager_Mount", OnEventShortCutPress);
			InputManager.AddLongPressedListener(EInputKeyType.EMainMountRoulette, null, 0.42f, ConditionLongPress, TickLongEffect, ResultLongCallBack, StopLongCallBack);
			AzurWorld.mountMgr.RegisterEvent(EMountEvent.ESyncMountRouletteServerData, OnESyncMountRouletteServerDataHandler);
			LuaShitManager.L_MountStore.DoAction<string, Action>("listenCallFunc", "mountStore_mountReq", RefreshMountCd);
			LuaShitManager.L_PlayerStore.DoAction<string, Action>("listenCallFunc", "playerStore_refreshPlayerStatus", InfoRefresh);
			EventAdapter<ESystemUnlockEvent>.instance?.Listen(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
			LuaShitManager.PlayerManager.DoMgrAddListenerFunc("setMainControl", InfoRefresh);
			LuaShitManager.L_BattleManager.DoMgrAddListenerFunc("exitBattle", InfoRefresh);
			LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("canMountStatusChange", InfoRefresh);
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("playerFightStateChange", InfoRefresh);
			LuaShitManager.ReddotManager.DoAction("registerReddot", m_redDotNormalRect, "Mount");
			isRegistered = true;
		}
	}

	private void UnRegisterEvents()
	{
		LuaShitManager.ShortCutManager.DoMgrRemoveListenerFunc("ShortCutManager_Mount", OnEventShortCutPress);
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.ESyncMountRouletteServerData, OnESyncMountRouletteServerDataHandler);
		LuaShitManager.L_MountStore.DoAction<string, Action>("unListenCallFunc", "mountStore_mountReq", RefreshMountCd);
		LuaShitManager.L_PlayerStore.DoAction<string, Action>("unListenCallFunc", "playerStore_refreshPlayerStatus", InfoRefresh);
		EventAdapter<ESystemUnlockEvent>.instance?.Cancel(ESystemUnlockEvent.UpdateSystem, RefreshSystemWrapper);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("setMainControl", InfoRefresh);
		InputManager.RemoveLongPressedListener(EInputKeyType.EMainMountRoulette);
		LuaShitManager.L_BattleManager.DoMgrRemoveListenerFunc("exitBattle", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("canMountStatusChange", InfoRefresh);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("playerFightStateChange", InfoRefresh);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		isRegistered = false;
	}

	public void RefreshMountCd()
	{
		if (!m_timer.FindTimer("cdCountDown"))
		{
			m_timer.RemoveTimer("cdCountDown");
		}
		if (AzurWorld.playerMgr.myPlayerData.CheckMyPlayerIsMountCD())
		{
			showMaskTime = AzurWorld.playerMgr.myPlayerData.GetMyPlayerMountCDTime();
			CdCountDown();
			m_timer.AddTimer("cdCountDown", (float _) =>
			{
				CdCountDown();
			}, 0.1f);
		}
		else
		{
			showMaskTime = 0.0;
			m_fillAmountMask.Value = 0f;
		}
	}

	public void CdCountDown()
	{
		if (showMaskTime != 0.0)
		{
			double num = showMaskTime - (double)TimeManager.globalTime;
			if (num < 0.0)
			{
				showMaskTime = 0.0;
				m_fillAmountMask.Value = 0f;
			}
			else
			{
				TDGame data = TDGameTable.GetData("SCAN_MOUNT_CD");
				int num2 = ((data == null) ? 50000 : TDGameExtend.intVal(data));
				m_fillAmountMask.Value = (float)(num / (double)((float)num2 * 0.0001f));
			}
		}
	}

	public void InfoRefresh()
	{
		bool systemIsOpen = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(10);
		bool systemIsOpen2 = StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(101);
		bool flag = LuaShitManager.L_BattleStore.DoFunc<bool>("getIsInBattle") && BattleManager.IsBossFight();
		needShowMount = MountManager.NeedShowMount();
		m_goRider.Value = systemIsOpen && !isPc;
		m_goSpeedBar.Value = needShowMount;
		m_toggleDisableMount.Value = !needShowMount;
		if (CommonUtil.SetObjActive(gameObject, systemIsOpen))
		{
			LuaTable luaTable = LuaShitManager.BattleDataManager.Get<LuaTable>("event");
			LuaShitManager.BattleDataManager.DoAction("sendEvent", luaTable.Get<string>("refreshPageMainLeftBottomLayout"));
		}
		m_goRoot.Value = !AppConfigManager.IsPcPlatformForUI;
		if (!needShowMount)
		{
			ShowShortCut(16, isAdd: false, isGray: false);
			ShowShortCut(17, isAdd: false, isGray: false);
			ShowShortCut(18, isAdd: false, isGray: false);
			return;
		}
		bool flag2 = LuaShitManager.L_PlayerStore.DoFunc<bool>("playerInMountStatus");
		m_goMountDown.Value = flag2;
		m_goMountUp.Value = !flag2;
		ShowShortCut(16, !flag2 && !flag, isGray: false);
		ShowShortCut(17, flag2, isGray: false);
		ShowShortCut(18, (!flag && !InputManager.IsEnableGamePad) & systemIsOpen2, isGray: false);
		if (_lastIsMount != flag2)
		{
			_lastIsMount = flag2;
			if (flag2)
			{
				AzurWorld.mountMgr.RecordMountSatietyPercent(1f);
				ShowSpeedBar();
			}
			else
			{
				CloseSpeedBar(isForce: true);
			}
		}
		else if (flag2)
		{
			RefreshSatiety();
		}
	}

	public void ShowSpeedBar()
	{
		m_timer.ClearTimer();
		CloseDoTween(DoTweenName.ImgChangeFill);
		CloseDoTween(DoTweenName.ImgSatietyFill);
		CloseDoTween(DoTweenName.SpeedTxtChange);
		m_goSpeedBarContent.Value = true;
		ulong mountId = AzurWorld.playerMgr.myPlayerData.mapData.GetMountId();
		if (AzurWorld.mountMgr.GetRideMountType() == EMountType.Vehicle)
		{
			return;
		}
		float oldSatietyPercent = AzurWorld.mountMgr.GetRecordMountSatietyPercent();
		SatietyStatus oldStatus = (SatietyStatus)LuaShitManager.L_SatietyStore.DoFunc<ulong, float, int>("getPetSatietyStatus", mountId, oldSatietyPercent);
		float oldSpeed = AzurWorld.mountMgr.GetMountSpeed(mountId, oldSatietyPercent);
		m_fillAmountSatiety.Value = oldSatietyPercent;
		m_fillAmountChange.Value = oldSatietyPercent;
		m_txtSpeed.Value = GameUtil.FillColor(oldSpeed.ToString(), dic_satietyTextColor.get_Item((int)oldStatus));
		m_colorSatiety.Value = dic_catietyStatusColor.get_Item((int)oldStatus);
		float curSatietyPercent = LuaShitManager.L_SatietyStore.DoFunc<ulong, float>("getPetSatietyPercent", mountId);
		SatietyStatus curStatus = (SatietyStatus)LuaShitManager.L_SatietyStore.DoFunc<ulong, float, int>("getPetSatietyStatus", mountId, -1f);
		float curSpeed = AzurWorld.mountMgr.GetMountSpeed(mountId, -1f);
		m_timer.AddTimerOnce("setSatietyColor", (float _) =>
		{
			ColorUtility.TryParseHtmlString(dic_satietyTextColor.get_Item((int)curStatus), out var color);
			m_colorSatiety.Value = color;
			m_txtSpeed.Value = GameUtil.FillColor(curSpeed.ToString(), dic_satietyTextColor.get_Item((int)curStatus));
		}, 0.632f);
		m_timer.AddTimerOnce("imgChangeDoTweenStart", (float _) =>
		{
			_doTweenMap.set_Item(DoTweenName.ImgChangeFill, (Tween)DOTween.To(getter, setter, curSatietyPercent, 0.799f));
			_doTweenMap.get_Item(DoTweenName.ImgChangeFill).SetEase(Ease.InOutQuart);
			if (oldStatus != curStatus)
			{
				m_textAnimation.Stop();
				m_textAnimation.Play("anim_speedBar_number");
			}
		}, 0.366f);
		m_timer.AddTimerOnce("imgSatietyDoTweenStart", (float _) =>
		{
			_doTweenMap.set_Item(DoTweenName.ImgSatietyFill, (Tween)DOTween.To(getter2, setter2, curSatietyPercent, 0.832f));
			_doTweenMap.get_Item(DoTweenName.ImgSatietyFill).SetEase(Ease.InOutQuart);
		}, 0.2f);
		m_timer.AddTimerOnce("txtSpeedChangeStart", (float _) =>
		{
			_doTweenMap.set_Item(DoTweenName.SpeedTxtChange, (Tween)DOTween.To(getter3, setter3, curSpeed, 0.6f));
			_doTweenMap.get_Item(DoTweenName.SpeedTxtChange).SetEase(Ease.Linear);
		}, 0.599f);
		CloseSpeedBar();
		AzurWorld.mountMgr.RecordMountSatietyPercent(curSatietyPercent);
		float getter()
		{
			return oldSatietyPercent;
		}
		float getter2()
		{
			return oldSatietyPercent;
		}
		float getter3()
		{
			return oldSpeed;
		}
		void setter(float r)
		{
			m_fillAmountChange.Value = r;
		}
		void setter2(float r)
		{
			m_fillAmountSatiety.Value = r;
			m_colorSatiety.Value = dic_catietyStatusColor.get_Item(LuaShitManager.L_SatietyStore.DoFunc<ulong, float, int>("getPetSatietyStatus", mountId, r));
		}
		void setter3(float r)
		{
			int statusBySpeed = AzurWorld.mountMgr.GetStatusBySpeed(mountId, Mathf.RoundToInt(r));
			statusBySpeed = Mathf.Clamp(statusBySpeed, 1, 3);
			m_txtSpeed.Value = GameUtil.FillColor(Mathf.RoundToInt(r).ToString(), dic_satietyTextColor.get_Item(statusBySpeed));
		}
	}

	public void CloseSpeedBar(bool isForce = false)
	{
		if (!m_goSpeedBarContent.Value)
		{
			return;
		}
		if (isForce)
		{
			m_timer.ClearTimer();
			CloseDoTween(DoTweenName.ImgChangeFill);
			CloseDoTween(DoTweenName.ImgSatietyFill);
			CloseDoTween(DoTweenName.SpeedTxtChange);
			hideFX();
		}
		else
		{
			m_timer.AddTimerOnce("showSpeedBar", (float _) =>
			{
				hideFX();
			}, 4f);
		}
		void hideFX()
		{
			m_satietyAnimation.Stop();
			m_satietyAnimation.Play("anim_speedBar_hide");
			m_timer.AddTimerOnce("playHideAni", (float _) =>
			{
				m_goSpeedBarContent.Value = false;
			}, 0.5f);
		}
	}

	public void RefreshSystem()
	{
		InfoRefresh();
	}

	private void RefreshSystemWrapper(ESystemUnlockEvent id, VarList args)
	{
		RefreshSystem();
	}

	public void PlayLongPressAni()
	{
		_doTweenMap.set_Item(DoTweenName.LongPressFill, (Tween)DOTween.To(getter, setter, 1f, 0.42f));
		_doTweenMap.get_Item(DoTweenName.LongPressFill).SetEase(Ease.Linear);
		static float getter()
		{
			return 0f;
		}
		void setter(float r)
		{
			m_fillAmountLongPress.Value = r;
		}
	}

	public void ClickMountBtn()
	{
		if (!CheckUseable())
		{
			return;
		}
		if (!needShowMount)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_mount_unable_scene"));
			return;
		}
		if (AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerState() == EPlayerStatus.Mount)
		{
			AzurWorld.mountMgr.ReqLeaveMount();
		}
		else
		{
			AzurWorld.mountMgr.ReqRideMountFromUI(StoreManager.GetStore<MountStore>().RealRideMountId);
		}
		m_riderButtonAnimation.Stop();
		m_riderButtonAnimation.Play("anim_mounticon_chick");
		AudioManager.Play("Play_SFX_System_UI_MountRoulette_Mount");
	}

	public bool ConditionLongPress()
	{
		if (AzurWorld.proxyCenter?.curProxy?.proxyType == EWorldType.Abyss || !needShowMount)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_mount_unable_scene"));
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData.CheckMyPlayerIsMountCD())
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_mount_touch_too_fast"));
			return false;
		}
		if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("ui_multimaincity_ridetip"));
			return false;
		}
		PlayLongPressAni();
		return true;
	}

	private void TickLongEffect(float r)
	{
	}

	private void ResultLongCallBack()
	{
		if (IsCanOpenRoulette())
		{
			UIManager.Open("pageMountRoulette");
		}
	}

	private void StopLongCallBack()
	{
		CloseDoTween(DoTweenName.LongPressFill);
	}

	public void CloseDoTween(DoTweenName? name = null)
	{
		_doTweenMap = _doTweenMap ?? new Dictionary<DoTweenName, Tween>();
		if (name.HasValue)
		{
			if (_doTweenMap.ContainsKey(name.Value) && _doTweenMap.get_Item(name.Value) != null)
			{
				_doTweenMap.get_Item(name.Value).Kill();
				_doTweenMap.Remove(name.Value);
			}
			if (name == DoTweenName.LongPressFill)
			{
				m_fillAmountLongPress.Value = 0f;
			}
			return;
		}
		foreach (KeyValuePair<DoTweenName, Tween> item in _doTweenMap)
		{
			if (item.Value != null)
			{
				item.Value.Kill();
			}
		}
		_doTweenMap.Clear();
	}

	public void OnEventShortCutPress()
	{
		ClickMountBtn();
	}

	public void RefreshSatiety()
	{
		int num = LuaShitManager.L_SatietyStore.DoFunc<ulong, int, int>("getPetSatietyStatus", AzurWorld.playerMgr.myPlayerData.mapData.GetMountId(), -1);
		if ((_lastSatietyStatus == 3 && num == 2) || (num == 1 && _lastSatietyStatus == 2))
		{
			ShowSpeedBar();
		}
		_lastSatietyStatus = num;
	}

	public void ConfigTouch(bool operatorStr)
	{
		if (operatorStr)
		{
			ScreenTouch.OnUI_Touch += OnUITouchHandle;
			ScreenTouch.OnUI_TouchEnd += OnUIClickHandle;
		}
		else
		{
			ScreenTouch.OnUI_Touch -= OnUITouchHandle;
			ScreenTouch.OnUI_TouchEnd -= OnUIClickHandle;
		}
	}

	private void OnUITouchHandle(Gesture gesture)
	{
		if (!uiBinding || !needShowMount || AzurWorld.playerMgr.myPlayerData.CheckMyPlayerIsMountCD())
		{
			return;
		}
		GameObject go = gesture.go;
		_btnGo = _btnGo ?? m_riderTransform.gameObject;
		if (go != _btnGo)
		{
			return;
		}
		if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			WorldAdapter.ShowFlyMsgChangeClear(TDWordsTable.GetValue("ui_multimaincity_ridetip"));
		}
		else if (IsCanOpenRoulette())
		{
			AzurWorld.FlymsgManager.StartLongPress(gesture, 0.5f, () =>
			{
				UIManager.Open("pageMountRoulette");
			});
		}
	}

	private bool IsCanOpenRoulette()
	{
		if (Macro.NotAllowMountRoulette)
		{
			return false;
		}
		if (!WorldHelper.IsInFlyForbidArea())
		{
			return true;
		}
		if (!(EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity) || aliveEntity.GetPlayer() == null)
		{
			return true;
		}
		if (aliveEntity.data.entityType == EEntityType.Mount)
		{
			if (!(aliveEntity is MountEntity mountEntity))
			{
				return true;
			}
			return mountEntity.data.mountStatus != WorldMapPlayerMountStatusType.WmpmstGlide;
		}
		return true;
	}

	private void OnUIClickHandle(Gesture gesture)
	{
		if ((bool)uiBinding)
		{
			GameObject go = gesture.go;
			_btnGo = _btnGo ?? m_riderTransform.gameObject;
			if (!(go != _btnGo) && !Macro.NotAllowMount)
			{
				ClickMountBtn();
			}
		}
	}

	public void Activate()
	{
		OnOpen();
		OnShow();
	}

	public void DeActivate()
	{
		OnHide();
		OnClose();
		LuaTable luaTable = LuaShitManager.BattleDataManager.Get<LuaTable>("event");
		LuaShitManager.BattleDataManager.DoAction("sendEvent", luaTable.Get<string>("refreshPageMainLeftBottomLayout"));
	}

	public void ShowShortCut(int id, bool isAdd, bool isGray)
	{
		if (isPc)
		{
			LuaShitManager.SystemConst.Get<LuaTable>("enum");
			if (StoreManager.GetStore<SystemUnlockStore>().GetSystemIsOpen(10) && !isHide)
			{
				ModuleShortcutGuideEventArgs arg = new ModuleShortcutGuideEventArgs
				{
					isLuaEvent = false,
					tdId = id,
					isAdd = isAdd,
					isGray = isGray
				};
				ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcChange, arg);
			}
		}
	}

	public void SetShortcutActive(int id, bool isShow)
	{
		if (isPc)
		{
			ModuleShortcutGuideActiveEventArgs arg = new ModuleShortcutGuideActiveEventArgs
			{
				isLuaEvent = false,
				tdId = id,
				isHide = !isShow
			};
			ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcActive, arg);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		InfoRefresh();
	}
}
