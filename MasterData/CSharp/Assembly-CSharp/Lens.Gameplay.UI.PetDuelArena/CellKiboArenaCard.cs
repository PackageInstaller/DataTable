using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.PetDuelArena;

public class CellKiboArenaCard : UIModule
{
	protected const string KEY_TEXT = "keyText";

	protected const string KEY_ACTIVE = "keyActive";

	protected const string SELECT_ACTIVE = "selectActive";

	protected const string FX_BACK_ACTIVE = "fxBackActive";

	protected const string ON_DRAG = "onDrag";

	protected const string ON_DRAG_END = "onDragEnd";

	protected const string ON_DOWN = "onDown";

	protected const string ON_UP = "onUp";

	protected const string ON_DRAG_BEGIN = "onDragBegin";

	protected const string FILL_HP = "fill_hp";

	protected const string FILL_MP = "fill_mp";

	protected const string ON_CLICK = "onClick";

	protected const string ACTIVE_BAN = "activeBan";

	protected const string TXT_BAN_TIME = "txt_banTime";

	protected const string ON_POINTER_ENTER = "onPointerEnter";

	protected const string ON_POINTER_EXIT = "onPointerExit";

	protected const string MODULE_KIBO_CARD_DISPLAY = "ModuleKiboCardDisplay";

	protected const string ACTIVE_ADD_BLOOD = "activeAddBlood";

	protected const string ACTIVE_SUB_BLOOD = "activeSubBlood";

	protected const string ACTIVE_ADD_ENERGY = "activeAddEnergy";

	protected const string ACTIVE_SUB_ENERGY = "activeSubEnergy";

	protected const string ACTIVE_RECOVER = "activeRecover";

	protected const string ACTIVE_LOOP_SUB_ENERGY = "activeLoopSubEnergy";

	protected const string ACTIVE_LOOP_ADD_ENERGY = "activeLoopAddEnergy";

	protected const string ACTIVE_LOOP_RECOVER = "activeLoopRecover";

	protected const string IMG_MP = "img_Mp";

	protected const string IMG_MP_FULL = "img_mpFull";

	protected LTextMeshProUGUIBinderWrap<string> m_keyText;

	protected GameObjectBinderWrapBool m_keyActive;

	protected GameObjectBinderWrapBool m_selectActive;

	protected GameObjectBinderWrapBool m_fxBackActive;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDrag;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragEnd;

	protected LDragButtonBinderWrap<UnityAction> m_onDown;

	protected LDragButtonBinderWrap<UnityAction> m_onUp;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragBegin;

	protected LImageBinderWrapFloat m_fillHp;

	protected LImageBinderWrapFloat m_fillMp;

	protected LDragButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_activeBan;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBanTime;

	protected LDragButtonBinderWrap<UnityAction> m_onPointerEnter;

	protected LDragButtonBinderWrap<UnityAction> m_onPointerExit;

	protected UIBindingBinderWrap<ModuleKiboCardDisplay> m_moduleKiboCardDisplay;

	protected GameObjectBinderWrapBool m_activeAddBlood;

	protected GameObjectBinderWrapBool m_activeSubBlood;

	protected GameObjectBinderWrapBool m_activeAddEnergy;

	protected GameObjectBinderWrapBool m_activeSubEnergy;

	protected GameObjectBinderWrapBool m_activeRecover;

	protected GameObjectBinderWrapBool m_activeLoopSubEnergy;

	protected GameObjectBinderWrapBool m_activeLoopAddEnergy;

	protected GameObjectBinderWrapBool m_activeLoopRecover;

	protected GameObjectBinderWrapBool m_imgMp;

	protected GameObjectBinderWrapBool m_imgMpFull;

	protected const string ANI_LOOP_SUBENERGY = "ani_loopSubenergy";

	protected const string ANI_LOOP_ADDENERGY = "ani_loopAddenergy";

	protected const string ROOT = "Root";

	protected const string EFFECT_ROOT = "EffectRoot";

	protected const string CARD_ANIMATOR = "cardAnimator";

	protected const string RECT = "rect";

	protected const string RECT_BTN_SELECT = "rect_btnSelect";

	protected Animation m_aniLoopSubenergy;

	protected Animation m_aniLoopAddenergy;

	protected RectTransform m_root;

	protected RectTransform m_effectRoot;

	protected Animator m_cardAnimator;

	protected RectTransform m_rect;

	protected RectTransform m_rectBtnSelect;

	private KiboDuelFormationPetInfo petInfo;

	public List<int> tagIDs = new List<int>();

	public int index;

	public ulong guid;

	private bool isSelect;

	private GameObject m_recommendEffectObj;

	private int fingerId;

	private const int INVALID_FINGER_ID = -1;

	private const float SELECT_AUDIO_GCD = 0.05f;

	private static int s_longPressOwnerFingerId = -1;

	private static CellKiboArenaCard s_longPressOwner;

	private static float s_lastSelectAudioTime = float.NegativeInfinity;

	private int m_longPressFingerId = -1;

	private TimerComponent m_timer;

	private static readonly string effectPath_recommend = "UI/Pages/PetDuel/Arena/Effect/cellArenaBattleRecommmend.prefab";

	private float banEndTime;

	private bool inLongPress;

	private bool m_isDragging;

	private bool m_effectDelayActive;

	private bool needRefreshHpSp;

	private bool m_isPlayingCastAnim;

	private const float EFFECT_OBJ_DURATION = 1.5f;

	private const string TIMER_MAIN_UI_SHOW_DELAY = "mainUIShowDelay";

	private const string TIMER_EFFECT_ADD_BLOOD = "effectObj_addBlood";

	private const string TIMER_EFFECT_SUB_BLOOD = "effectObj_subBlood";

	private const string TIMER_EFFECT_ADD_ENERGY = "effectObj_addEnergy";

	private const string TIMER_EFFECT_SUB_ENERGY = "effectObj_subEnergy";

	private const string TIMER_EFFECT_RECOVER = "effectObj_recover";

	private Dictionary<string, GameObject> effectDict = new Dictionary<string, GameObject>();

	private Tween tempShake;

	public bool IsSelect => isSelect;

	public bool IsPlayingCastAnim => m_isPlayingCastAnim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_aniLoopSubenergy = bind.GetComponent<Animation>("ani_loopSubenergy");
		m_aniLoopAddenergy = bind.GetComponent<Animation>("ani_loopAddenergy");
		m_root = bind.GetComponent<RectTransform>("Root");
		m_effectRoot = bind.GetComponent<RectTransform>("EffectRoot");
		m_cardAnimator = bind.GetComponent<Animator>("cardAnimator");
		m_rect = bind.GetComponent<RectTransform>("rect");
		m_rectBtnSelect = bind.GetComponent<RectTransform>("rect_btnSelect");
		m_keyText = new LTextMeshProUGUIBinderWrap<string>("keyText", bind);
		m_keyActive = new GameObjectBinderWrapBool("keyActive", bind);
		m_selectActive = new GameObjectBinderWrapBool("selectActive", bind);
		m_fxBackActive = new GameObjectBinderWrapBool("fxBackActive", bind);
		m_onDrag = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDrag", bind);
		m_onDragEnd = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragEnd", bind);
		m_onDown = new LDragButtonBinderWrap<UnityAction>("onDown", bind);
		m_onUp = new LDragButtonBinderWrap<UnityAction>("onUp", bind);
		m_onDragBegin = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragBegin", bind);
		m_fillHp = new LImageBinderWrapFloat("fill_hp", bind);
		m_fillMp = new LImageBinderWrapFloat("fill_mp", bind);
		m_onClick = new LDragButtonBinderWrap<UnityAction>("onClick", bind);
		m_activeBan = new GameObjectBinderWrapBool("activeBan", bind);
		m_txtBanTime = new LTextMeshProUGUIBinderWrap<string>("txt_banTime", bind);
		m_onPointerEnter = new LDragButtonBinderWrap<UnityAction>("onPointerEnter", bind);
		m_onPointerExit = new LDragButtonBinderWrap<UnityAction>("onPointerExit", bind);
		m_moduleKiboCardDisplay = new UIBindingBinderWrap<ModuleKiboCardDisplay>("ModuleKiboCardDisplay", bind, this);
		m_activeAddBlood = new GameObjectBinderWrapBool("activeAddBlood", bind);
		m_activeSubBlood = new GameObjectBinderWrapBool("activeSubBlood", bind);
		m_activeAddEnergy = new GameObjectBinderWrapBool("activeAddEnergy", bind);
		m_activeSubEnergy = new GameObjectBinderWrapBool("activeSubEnergy", bind);
		m_activeRecover = new GameObjectBinderWrapBool("activeRecover", bind);
		m_activeLoopSubEnergy = new GameObjectBinderWrapBool("activeLoopSubEnergy", bind);
		m_activeLoopAddEnergy = new GameObjectBinderWrapBool("activeLoopAddEnergy", bind);
		m_activeLoopRecover = new GameObjectBinderWrapBool("activeLoopRecover", bind);
		m_imgMp = new GameObjectBinderWrapBool("img_Mp", bind);
		m_imgMpFull = new GameObjectBinderWrapBool("img_mpFull", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleKiboCardDisplay.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_onDrag.Add = OnDrag;
		m_onDragEnd.Add = OnDragEnd;
		m_onDragBegin.Add = OnDragBegin;
		m_onClick.Add = OnClick;
		m_onPointerEnter.Add = OnPointerEnter;
		m_onPointerExit.Add = OnPointerExit;
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			ScreenTouch.OnUI_Touch += OnUI_TouchHandle;
		}
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.RefreshDiableSummonState, OnRefreshDisableSummonState);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.RefreshRecommendCard, OnRefreshRecommendCard);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SummonCheckFail, OnTrySummonFail);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RefreshKiBoDuelCost, OnCostChanged);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.CardEffect, OnEffectNotify);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		m_keyActive.Value = false;
		if (StoreManager.GetStore<KiboArenaStore>().currentCost >= 1f)
		{
			m_fxBackActive.Value = true;
		}
		m_timer.AddTimer("update", OnUpdate, 0.1f);
	}

	private void OnEffectNotify(EKiboArenaSystemEvent id, VarList args)
	{
		KiboArenaSystemManager.ECardEffectType type = (KiboArenaSystemManager.ECardEffectType)args.GetObject(0);
		ulong num = args.GetUlong(1);
		if (guid == num)
		{
			bool isSustained = args.GetBool(2);
			bool isActive = args.GetBool(3);
			PlayCardEffect(type, isSustained, isActive);
		}
	}

	private void OnMainUIShow(EKiboArenaSystemEvent e, VarList v)
	{
		m_effectDelayActive = true;
		RecycleAllEffect();
		m_timer.AddTimerOnce("mainUIShowDelay", (float f) =>
		{
			m_effectDelayActive = false;
			InitCardEffect();
			RefreshRecommendState();
			needRefreshHpSp = true;
		}, 1.25f);
	}

	public override void OnShow()
	{
		base.OnShow();
		ConfigTouch(isAdd: true);
	}

	public override void OnHide()
	{
		base.OnHide();
		ConfigTouch(isAdd: false);
		ClearLongPressState();
		m_timer.RemoveTimer("banCountDown");
	}

	public override void OnClose()
	{
		base.OnClose();
		m_isPlayingCastAnim = false;
		m_timer.RemoveTimer("castComplete");
		RecycleAllEffect();
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			ScreenTouch.OnUI_Touch -= OnUI_TouchHandle;
		}
		EntityManager.UnRegisterKiBoSpHpChangeEvent(guid, OnRefreshHpSp);
		EntityManager.entityBirthHandler.Remove(OnEntityBirth);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.RefreshDiableSummonState, OnRefreshDisableSummonState);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.RefreshRecommendCard, OnRefreshRecommendCard);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SummonCheckFail, OnTrySummonFail);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RefreshKiBoDuelCost, OnCostChanged);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.CardEffect, OnEffectNotify);
		ClearLongPressState();
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		m_timer.RemoveTimer("mainUIShowDelay");
		ScreenTouch.OnUI_TouchEnd -= OnUI_TouchEnd;
		guid = 0uL;
	}

	public void SetData(KiboDuelFormationPetInfo petInfo, ulong guid, int index)
	{
		m_timer.RemoveTimer("banCountDown");
		ulong lastGuid = this.guid;
		this.index = index;
		this.petInfo = petInfo;
		if (this.guid != guid)
		{
			RecycleAllEffect();
		}
		this.guid = guid;
		InitCardEffect();
		RegisterHpSpChangeEvent(lastGuid, guid);
		m_moduleKiboCardDisplay.Value.SetData(petInfo);
		OnRefreshDisableSummonState();
		RefreshRecommendState();
		float currentCost = StoreManager.GetStore<KiboArenaStore>().currentCost;
		RefreshCostState(currentCost);
	}

	public void RefreshSelectByGuid(ulong guid)
	{
		if (petInfo == null)
		{
			return;
		}
		isSelect = guid == petInfo.guid;
		m_selectActive.Value = isSelect;
		if (isSelect)
		{
			if (m_cardAnimator != null)
			{
				m_cardAnimator?.SetBool("Selected", value: true);
			}
		}
		else if (m_cardAnimator != null)
		{
			m_cardAnimator?.SetBool("Selected", value: false);
		}
		RefreshRecommendEffectShow();
	}

	private void PlayCellAnimation(string animName)
	{
		if (!string.IsNullOrEmpty(animName) && !(m_cardAnimator == null))
		{
			m_cardAnimator?.Play(animName);
		}
	}

	private void ConfigTouch(bool isAdd)
	{
		if (isAdd)
		{
			ScreenTouch.OnUI_DragStart += OnUIDragStart;
		}
		else
		{
			ScreenTouch.OnUI_DragStart -= OnUIDragStart;
		}
	}

	private void OnUIDragStart(Gesture gesture)
	{
		if (m_rectBtnSelect != null && gesture.go == m_rectBtnSelect.gameObject)
		{
			fingerId = gesture.GetFingerId();
			if (fingerId < 0)
			{
				fingerId = 0;
			}
		}
	}

	private void OnClick()
	{
		if (!inLongPress && !m_isDragging)
		{
			ModuleKiboArenaCardList.ArenaUIClickEventArgs e = ClassManager.Get<ModuleKiboArenaCardList.ArenaUIClickEventArgs>();
			e.index = index;
			Emit(ModuleKiboArenaCardList.EUIClickType.Click, (BaseModuleEventArgs)e);
		}
	}

	private void OnDragBegin(Vector2 p)
	{
		m_isDragging = true;
		ModuleKiboArenaCardList.ArenaUIClickEventArgs e = ClassManager.Get<ModuleKiboArenaCardList.ArenaUIClickEventArgs>();
		e.index = index;
		e.pos = p;
		Emit(ModuleKiboArenaCardList.EUIClickType.OnDragStart, (BaseModuleEventArgs)e);
	}

	private void OnDrag(Vector2 p)
	{
		ModuleKiboArenaCardList.ArenaUIClickEventArgs e = ClassManager.Get<ModuleKiboArenaCardList.ArenaUIClickEventArgs>();
		e.index = index;
		e.pos = p;
		e.fingerId = fingerId;
		Emit(ModuleKiboArenaCardList.EUIClickType.OnDrag, (BaseModuleEventArgs)e);
	}

	private void OnDragEnd(Vector2 p)
	{
		ModuleKiboArenaCardList.ArenaUIClickEventArgs e = ClassManager.Get<ModuleKiboArenaCardList.ArenaUIClickEventArgs>();
		e.index = index;
		e.pos = p;
		Emit(ModuleKiboArenaCardList.EUIClickType.OnDragEnd, (BaseModuleEventArgs)e);
		if (AzurWorld.KiboArenaSystemMgr.CurStateType != EKiboArenaSystemUIState.Summon && !RectTransformUtility.RectangleContainsScreenPoint(m_rectBtnSelect, p, CameraManager.uiCamera))
		{
			SetSelected(selected: false);
		}
		m_timer?.AddTimerOnce((float f) =>
		{
			m_isDragging = false;
		}, 0f);
	}

	public void SetSelected(bool selected)
	{
		isSelect = selected;
		if (m_cardAnimator != null)
		{
			m_cardAnimator?.SetBool("Selected", selected);
		}
		RefreshRecommendEffectShow();
	}

	public void OnPointerEnter()
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle && (AppConfigManager.IsPcPlatformForUI || (AppConfigManager.IsMobilePlatformForUI && InputManager.IsEnableGamePad)) && AzurWorld.KiboArenaSystemMgr.CurStateType != EKiboArenaSystemUIState.Summon)
		{
			ModuleKiboArenaCardList.ArenaUIClickEventArgs e = ClassManager.Get<ModuleKiboArenaCardList.ArenaUIClickEventArgs>();
			e.index = index;
			e.worldPos = gameObject.transform.position;
			Emit(ModuleKiboArenaCardList.EUIClickType.OnPointerEnter, (BaseModuleEventArgs)e);
			SetSelected(selected: true);
			float unscaledTime = Time.unscaledTime;
			if (unscaledTime - s_lastSelectAudioTime >= 0.05f)
			{
				s_lastSelectAudioTime = unscaledTime;
				AudioManager.Play("Play_SFX_System_QiboBattle_Card_Select");
			}
		}
	}

	public void OnPointerExit()
	{
		if ((AppConfigManager.IsPcPlatformForUI || (AppConfigManager.IsMobilePlatformForUI && InputManager.IsEnableGamePad)) && AzurWorld.KiboArenaSystemMgr.CurStateType != EKiboArenaSystemUIState.Summon)
		{
			ModuleKiboArenaCardList.ArenaUIClickEventArgs e = ClassManager.Get<ModuleKiboArenaCardList.ArenaUIClickEventArgs>();
			e.index = index;
			e.worldPos = gameObject.transform.position;
			Emit(ModuleKiboArenaCardList.EUIClickType.OnPointerExit, (BaseModuleEventArgs)e);
			if (!m_isDragging)
			{
				SetSelected(selected: false);
			}
		}
	}

	private void OnUI_TouchHandle(Gesture gesture)
	{
		if (!AzurWorld.KiboArenaSystemMgr.isInAutoBattle && !(gameObject == null) && gameObject.activeInHierarchy && AzurWorld.KiboArenaSystemMgr.CurStateType != EKiboArenaSystemUIState.Summon && gesture.go == m_rectBtnSelect.gameObject && ScreenTouch.instance.center.GetFingerCount() <= 1 && s_longPressOwner == null)
		{
			int num = gesture.GetFingerId();
			if (num < 0)
			{
				num = 0;
			}
			if (s_longPressOwner == null)
			{
				m_longPressFingerId = num;
				s_longPressOwner = this;
				s_longPressOwnerFingerId = num;
				ScreenTouch.OnUI_TouchEnd -= OnUI_TouchEnd;
				ScreenTouch.OnUI_TouchEnd += OnUI_TouchEnd;
				ScreenTouch.On_TouchEnd -= OnUI_TouchEnd;
				ScreenTouch.On_TouchEnd += OnUI_TouchEnd;
				AzurWorld.FlymsgManager.StartLongPress(gesture, 0.5f, OnLongPressCallback);
			}
		}
	}

	private void OnUI_TouchEnd(Gesture gesture)
	{
		int num = gesture.GetFingerId();
		if (num < 0)
		{
			num = 0;
		}
		if (s_longPressOwner == this && s_longPressOwnerFingerId == num && m_longPressFingerId == num)
		{
			AzurWorld.KiboArenaSystemMgr.Dispatch(EKiboArenaSystemEvent.ShowKiboDescription, VarList.Get() < -1);
			m_timer?.AddTimerOnce((float f) =>
			{
				inLongPress = false;
			}, 0f);
			ClearLongPressOwner();
			SetSelected(selected: false);
		}
	}

	private void OnLongPressCallback()
	{
		if (s_longPressOwner == this && s_longPressOwnerFingerId == m_longPressFingerId)
		{
			inLongPress = true;
			ModuleKiboArenaCardList.ArenaUIClickEventArgs e = ClassManager.Get<ModuleKiboArenaCardList.ArenaUIClickEventArgs>();
			e.index = index;
			e.worldPos = gameObject.transform.position;
			Emit(ModuleKiboArenaCardList.EUIClickType.OnPointerEnter, (BaseModuleEventArgs)e);
			SetSelected(selected: true);
		}
	}

	private void ClearLongPressState()
	{
		ClearLongPressOwner();
		inLongPress = false;
	}

	private void ClearLongPressOwner()
	{
		if (s_longPressOwner == this)
		{
			s_longPressOwner = null;
			s_longPressOwnerFingerId = -1;
		}
		m_longPressFingerId = -1;
		ScreenTouch.OnUI_TouchEnd -= OnUI_TouchEnd;
		ScreenTouch.On_TouchEnd -= OnUI_TouchEnd;
	}

	private void OnCostChanged(EKiboDuelEvent e, VarList v)
	{
		float c = v.GetFloat(0);
		RefreshCostState(c);
	}

	private void RefreshCostState(float c)
	{
		if (c >= 1f)
		{
			m_fxBackActive.Value = true;
		}
		else
		{
			m_fxBackActive.Value = false;
		}
	}

	private void RegisterHpSpChangeEvent(ulong lastGuid, ulong curGuid)
	{
		if (lastGuid != curGuid)
		{
			if (lastGuid != 0)
			{
				EntityManager.UnRegisterKiBoSpHpChangeEvent(lastGuid, OnRefreshHpSp);
			}
			if (EntityManager.GetKiBoBySourcePetUid(curGuid) == null)
			{
				EntityManager.entityBirthHandler.Remove(OnEntityBirth);
				EntityManager.entityBirthHandler.Add(OnEntityBirth);
			}
			else
			{
				EntityManager.RegisterKiBoSpHpChangeEvent(curGuid, OnRefreshHpSp);
				RefreshHpSp(EAliveSpHpChangeType.InitSp, 0, isInit: true);
			}
		}
	}

	private void OnEntityBirth(EntityHandle obj)
	{
		if (obj != null && obj.IsValid() && obj.GetData<AliveData>().source_pet_guid == guid)
		{
			EntityManager.RegisterKiBoSpHpChangeEvent(guid, OnRefreshHpSp);
			RefreshHpSp(EAliveSpHpChangeType.InitSp, 0, isInit: true);
		}
	}

	private void RefreshHpSp(EAliveSpHpChangeType type = EAliveSpHpChangeType.InitSp, int v = 0, bool isInit = false)
	{
		EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(guid);
		if (kiBoBySourcePetUid != null && kiBoBySourcePetUid.IsValid())
		{
			if (kiBoBySourcePetUid.GetData<KiBoData>() != null)
			{
			}
			EntityManager.KiBoSpHpInfo kiBoSpHpInfo = EntityManager.GetKiBoSpHpInfo(guid);
			int num = (int)kiBoSpHpInfo.maxHp;
			int num2 = (int)kiBoSpHpInfo.curHp;
			m_fillHp.Value = ((num > 0) ? ((float)num2 / (float)num) : 0f);
			int num3 = (int)kiBoSpHpInfo.maxSp;
			int num4 = (int)kiBoSpHpInfo.curSp;
			float num5 = ((num3 > 0) ? ((float)num4 / (float)num3) : 0f);
			num5 *= 0.83f;
			m_fillMp.Value = num5;
			m_imgMpFull.Value = num3 == num4;
			m_imgMp.Value = num3 > num4;
			if (m_activeLoopAddEnergy.Value)
			{
				AnimationState animationState = m_aniLoopAddenergy.get_Item("anim_KiboArenaCad_skilladdenergyloop");
				animationState.normalizedTime = m_fillMp.Value / 0.83f;
				animationState.enabled = true;
				animationState.weight = 1f;
				m_aniLoopAddenergy.Sample();
				animationState.enabled = false;
			}
			if (m_activeLoopSubEnergy.Value)
			{
				AnimationState animationState2 = m_aniLoopSubenergy.get_Item("anim_KiboArenaCad_skillsubenergyloop");
				animationState2.time = 1f - m_fillMp.Value / 0.83f;
				animationState2.enabled = true;
				animationState2.weight = 1f;
				m_aniLoopSubenergy.Sample();
				animationState2.enabled = false;
			}
		}
	}

	private void OnRefreshHpSp(EAliveSpHpChangeType type, int v)
	{
		RefreshHpSp(type, v);
	}

	private void PlayCardEffect(KiboArenaSystemManager.ECardEffectType type, bool isSustained, bool isActive)
	{
		if (m_effectDelayActive || EntityManager.GetKiBoSpHpInfo(guid).maxHp == 0f)
		{
			return;
		}
		switch (type)
		{
		case KiboArenaSystemManager.ECardEffectType.AddBlood:
			if (!isActive)
			{
				break;
			}
			if (!m_activeAddBlood.Value)
			{
				m_timer.AddTimerOnce("effectObj_addBlood", (float f) =>
				{
					m_activeAddBlood.Value = false;
				}, 1.5f);
			}
			m_activeAddBlood.Value = true;
			break;
		case KiboArenaSystemManager.ECardEffectType.SubBlood:
			if (!isActive)
			{
				break;
			}
			if (!m_activeSubBlood.Value)
			{
				m_timer.AddTimerOnce("effectObj_subBlood", (float f) =>
				{
					m_activeSubBlood.Value = false;
				}, 1.5f);
			}
			m_activeSubBlood.Value = true;
			break;
		case KiboArenaSystemManager.ECardEffectType.Recover:
			if (isActive)
			{
				if (isSustained)
				{
					m_activeLoopRecover.Value = true;
					break;
				}
				if (!m_activeRecover.Value)
				{
					m_timer.AddTimerOnce("effectObj_recover", (float f) =>
					{
						m_activeRecover.Value = false;
					}, 1.5f);
				}
				m_activeRecover.Value = true;
			}
			else
			{
				m_activeLoopRecover.Value = false;
			}
			break;
		case KiboArenaSystemManager.ECardEffectType.AddEnergy:
			if (isActive)
			{
				if (isSustained)
				{
					m_activeLoopAddEnergy.Value = true;
					m_activeLoopSubEnergy.Value = false;
					break;
				}
				if (!m_activeAddEnergy.Value)
				{
					m_timer.AddTimerOnce("effectObj_addEnergy", (float f) =>
					{
						m_activeAddEnergy.Value = false;
					}, 1.5f);
				}
				m_activeAddEnergy.Value = true;
			}
			else
			{
				m_activeLoopAddEnergy.Value = false;
			}
			break;
		case KiboArenaSystemManager.ECardEffectType.SubEnergy:
			if (isActive)
			{
				if (isSustained)
				{
					m_activeLoopSubEnergy.Value = true;
					m_activeLoopAddEnergy.Value = false;
					break;
				}
				if (!m_activeSubEnergy.Value)
				{
					m_timer.AddTimerOnce("effectObj_subEnergy", (float f) =>
					{
						m_activeSubEnergy.Value = false;
					}, 1.5f);
				}
				m_activeSubEnergy.Value = true;
			}
			else
			{
				m_activeLoopSubEnergy.Value = false;
			}
			break;
		}
		needRefreshHpSp = true;
	}

	private void InitCardEffect()
	{
		if (!m_effectDelayActive)
		{
			bool value = AzurWorld.KiboArenaSystemMgr.IsEffectSustained(guid, KiboArenaSystemManager.ECardEffectType.Recover);
			bool value2 = AzurWorld.KiboArenaSystemMgr.IsEffectSustained(guid, KiboArenaSystemManager.ECardEffectType.AddEnergy);
			bool value3 = AzurWorld.KiboArenaSystemMgr.IsEffectSustained(guid, KiboArenaSystemManager.ECardEffectType.SubEnergy);
			m_activeLoopRecover.Value = value;
			m_activeLoopAddEnergy.Value = value2;
			m_activeLoopSubEnergy.Value = value3;
		}
	}

	private void OnUpdate(float f)
	{
		if (needRefreshHpSp)
		{
			needRefreshHpSp = false;
			RefreshHpSp();
		}
	}

	private void HideAllEffectObjs()
	{
		m_timer.RemoveTimer("effectObj_addBlood");
		m_timer.RemoveTimer("effectObj_subBlood");
		m_timer.RemoveTimer("effectObj_addEnergy");
		m_timer.RemoveTimer("effectObj_subEnergy");
		m_timer.RemoveTimer("effectObj_recover");
		m_activeAddBlood.Value = false;
		m_activeSubBlood.Value = false;
		m_activeAddEnergy.Value = false;
		m_activeSubEnergy.Value = false;
		m_activeRecover.Value = false;
		m_activeLoopRecover.Value = false;
		m_activeLoopAddEnergy.Value = false;
		m_activeLoopSubEnergy.Value = false;
	}

	private void LoadEffect(string path)
	{
		if (effectDict.ContainsKey(path))
		{
			GameObject gameObject = effectDict.get_Item(path);
			if (gameObject != null)
			{
				gameObject.GetComponent<LAutoDestroyer>().SetLastTime(2f);
				return;
			}
		}
		GameObject gameObject2 = UIManager.uiLoader.Spawn(path, m_effectRoot);
		gameObject2?.SetActive(value: true);
		effectDict.set_Item(path, gameObject2);
		LAutoDestroyer lAutoDestroyer = gameObject2?.GetComponent<LAutoDestroyer>();
		if ((bool)lAutoDestroyer)
		{
			lAutoDestroyer.customDestoryFunc = (GameObject go) =>
			{
				UIManager.uiLoader.Recycle(go);
				effectDict.TryRemove(path);
			};
		}
	}

	private void RecycleAllEffect()
	{
		foreach (KeyValuePair<string, GameObject> item in effectDict)
		{
			GameObject value = item.Value;
			if (value != null)
			{
				value.SetActive(value: false);
				LAutoDestroyer component = value.GetComponent<LAutoDestroyer>();
				if ((bool)component)
				{
					component.customDestoryFunc = null;
				}
				UIManager.uiLoader.Recycle(value);
			}
		}
		effectDict.Clear();
		m_recommendEffectObj = null;
		HideAllEffectObjs();
	}

	private void OnRefreshRecommendCard(EKiboArenaSystemEvent e, VarList v)
	{
		RefreshRecommendState();
	}

	private void RefreshRecommendState()
	{
		if (m_effectDelayActive || !CheckRecommendCanUse() || guid == 0L)
		{
			return;
		}
		if (guid == AzurWorld.KiboArenaSystemMgr.GetRecommendCardGuid())
		{
			if (!effectDict.ContainsKey(effectPath_recommend))
			{
				LoadEffect(effectPath_recommend);
			}
			if (effectDict.TryGetValue(effectPath_recommend, out var value))
			{
				m_recommendEffectObj = value;
			}
			RefreshRecommendEffectShow();
		}
		else
		{
			RecycleEffect(effectPath_recommend);
		}
	}

	private void RefreshRecommendEffectShow()
	{
		if (!(m_recommendEffectObj == null))
		{
			m_recommendEffectObj.SetActive(!isSelect);
		}
	}

	private bool CheckRecommendCanUse()
	{
		bool flag = TDGameTable.GetData(AzurWorld.KiboArenaSystemMgr.isPVE ? "KIBO_DUEL_ARENA_MODE_RECOMMEND_CARD_PVE_SWITCH" : "KIBO_DUEL_ARENA_MODE_RECOMMEND_CARD_PVP_SWITCH").intVal == 1;
		TDKiboDuel data = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId());
		if (flag)
		{
			return data.recommendshow;
		}
		return false;
	}

	private void RecycleEffect(string path)
	{
		if (effectDict.TryGetValue(path, out var value) && value != null)
		{
			value.SetActive(value: false);
			LAutoDestroyer component = value.GetComponent<LAutoDestroyer>();
			if ((bool)component)
			{
				component.customDestoryFunc = null;
			}
			UIManager.uiLoader.Recycle(value);
		}
		effectDict.Remove(path);
		if (path == effectPath_recommend)
		{
			m_recommendEffectObj = null;
		}
	}

	private void OnRefreshDisableSummonState(EKiboArenaSystemEvent e = EKiboArenaSystemEvent.None, VarList v = null)
	{
		if (guid == 0L || (v != null && v.GetUlong(0) != guid))
		{
			return;
		}
		bool flag = AzurWorld.KiboArenaSystemMgr.CheckCanSummon(guid, out var endTime);
		m_activeBan.Value = !flag;
		banEndTime = endTime;
		if (!flag)
		{
			double num = Math.Max(0.0, Math.Floor(banEndTime - TimeManager.localTime));
			m_txtBanTime.Value = $"{num}";
			m_timer.AddTimer("banCountDown", (float f) =>
			{
				double num2 = Math.Max(0.0, Math.Floor(banEndTime - TimeManager.localTime));
				m_txtBanTime.Value = $"{num2}";
			}, 0.5f);
		}
		else
		{
			m_timer.RemoveTimer("banCountDown");
		}
	}

	private void OnTrySummonFail(EKiboArenaSystemEvent e = EKiboArenaSystemEvent.None, VarList v = null)
	{
		if (guid != 0L)
		{
			v.GetUlong(0);
			_ = guid;
		}
	}

	public void PlayCastAnim(Action onComplete)
	{
		m_isPlayingCastAnim = true;
		PlayCellAnimation("Cast");
		m_timer.AddTimerOnce("castComplete", (float f) =>
		{
			m_isPlayingCastAnim = false;
			onComplete?.Invoke();
		}, 0.8f);
	}

	public void PlayInitShow()
	{
		PlayCellAnimation("InitShow");
	}

	public void PlayDrawAnim()
	{
		PlayCellAnimation("InitHide");
		PlayCellAnimation("Draw");
	}

	public void PlayShow()
	{
		PlayCellAnimation("Show");
	}

	public void PlayInitHide()
	{
		PlayCellAnimation("InitHide");
	}
}
