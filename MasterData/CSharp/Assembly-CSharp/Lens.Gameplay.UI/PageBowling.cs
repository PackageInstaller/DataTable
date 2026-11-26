using System;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageBowling")]
public class PageBowling : Page, IUpdateSystem, IEscSystem, IUISystem
{
	private enum ChargeState
	{
		None,
		Normal,
		Charging,
		Canceling,
		Canceled
	}

	protected const string IMG_BAR_FILL = "img_bar_fill";

	protected const string NODE_POWER_BAR = "node_power_bar";

	protected const string NODE_NORMAL_TIP = "node_normal_tip";

	protected const string NODE_CANCEL_KEY_TIP = "node_cancel_key_tip";

	protected const string ON_DOWN_CHARGE = "onDown_charge";

	protected const string ON_POINTER_ENTER_CANCEL = "onPointerEnter_cancel";

	protected const string ON_POINTER_EXIT_CANCEL = "onPointerExit_cancel";

	protected const string ON_DRAG_END_CHARGE = "onDragEnd_charge";

	protected const string ON_DROP_CANCEL = "onDrop_cancel";

	protected const string ON_UP_CHARGE = "onUp_charge";

	protected const string ON_DRAG_BEGIN_CHARGE = "onDragBegin_charge";

	protected const string CANCEL_NORMAL_BG = "cancelNormalBg";

	protected const string CANCEL_HOVER_BG = "cancelHoverBg";

	protected const string CHARGE_NORMAL = "chargeNormal";

	protected const string CHARGE_CHARGING = "chargeCharging";

	protected const string NODE_BOARD = "node_board";

	protected const string EXIT_BTN = "exit_btn";

	protected const string GO_EXIT_BTN = "go_exit_btn";

	protected const string MOUSE1 = "mouse1";

	protected const string MOUSE2 = "mouse2";

	protected const string MOUSE3 = "mouse3";

	protected const string CHARGE_GAMEPAD_KEY = "chargeGamepadKey";

	protected const string CANCEL_GAMEPAD_KEY = "cancelGamepadKey";

	protected const string EXIT_GAMEPAD_KEY = "exitGamepadKey";

	protected const string CLICKAREA = "clickarea";

	protected LImageBinderWrapFloat m_imgBarFill;

	protected GameObjectBinderWrapBool m_nodePowerBar;

	protected GameObjectBinderWrapBool m_nodeNormalTip;

	protected GameObjectBinderWrapBool m_nodeCancelKeyTip;

	protected LDragButtonBinderWrap<UnityAction> m_onDownCharge;

	protected LButtonBinderWrap<UnityAction> m_onPointerEnterCancel;

	protected LButtonBinderWrap<UnityAction> m_onPointerExitCancel;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragEndCharge;

	protected LDropZoneBinderWrap<UnityAction<int>> m_onDropCancel;

	protected LDragButtonBinderWrap<UnityAction> m_onUpCharge;

	protected LDragButtonBinderWrap<UnityAction<Vector2>> m_onDragBeginCharge;

	protected GameObjectBinderWrapBool m_cancelNormalBg;

	protected GameObjectBinderWrapBool m_cancelHoverBg;

	protected GameObjectBinderWrapBool m_chargeNormal;

	protected GameObjectBinderWrapBool m_chargeCharging;

	protected GameObjectBinderWrapBool m_nodeBoard;

	protected LButtonBinderWrap<UnityAction> m_exitBtn;

	protected GameObjectBinderWrapBool m_goExitBtn;

	protected GameObjectBinderWrapBool m_mouse1;

	protected GameObjectBinderWrapBool m_mouse2;

	protected GameObjectBinderWrapBool m_mouse3;

	protected GameObjectBinderWrapBool m_chargeGamepadKey;

	protected GameObjectBinderWrapBool m_cancelGamepadKey;

	protected GameObjectBinderWrapBool m_exitGamepadKey;

	protected GameObjectBinderWrapBool m_clickarea;

	protected const string RANK_POPUP_POS = "rank_popup_pos";

	protected const string SCORE_POPUP_POS = "score_popup_pos";

	protected const string NORMAL = "normal";

	protected const string ANIMATION_CANCEL_HOVER = "animationCancelHover";

	protected const string ANIMATOR_CHARGE_LOOP = "animatorChargeLoop";

	protected const string ANIMATION_POWER_BAR = "animationPowerBar";

	protected const string ANIMATION_CANCEL_TIP = "animationCancelTip";

	protected const string JOYSTICK = "joystick";

	protected RectTransform m_rankPopupPos;

	protected RectTransform m_scorePopupPos;

	protected Animator m_normal;

	protected Animation m_animationCancelHover;

	protected Animator m_animatorChargeLoop;

	protected Animation m_animationPowerBar;

	protected Animation m_animationCancelTip;

	protected LJoystick m_joystick;

	public const string Name = "PageBowling";

	private LJoystick m_oldJoystick;

	private const string SfxChargeStart = "Play_SFX_World_GPO_Puzzle_BSFJQ_Charge_Start";

	private const string SfxCancel = "Play_SFX_World_GPO_Puzzle_BSFJQ_Cancel";

	private const string SfxChargeUp = "Play_SFX_World_GPO_Puzzle_BSFJQ_Charge_Up";

	private const string SfxChargeUpStop = "Stop_SFX_World_GPO_Puzzle_BSFJQ_Charge_Up";

	private const int CHARGE_DROP_INDEX = 1;

	private const float POWER_BAR_OUT_DURATION = 0.2f;

	private const float CANCEL_TIP_OUT_DURATION = 0.167f;

	private const float CANCEL_HOVER_OUT_DURATION = 0.2f;

	private static readonly string ChargeStateSwitchingParameter = "statusswitching";

	private static readonly string ChargeStateSwitchingParameterNormal = "loop";

	private static readonly string AnimPowerBarIn = "anim_node_power_bar_in";

	private static readonly string AnimPowerBarOut = "anim_node_power_bar_out";

	private static readonly string AnimCancelTipIn = "anim_node_cancel_key_tip_in";

	private static readonly string AnimCancelTipOut = "anim_node_cancel_key_tip_out";

	private static readonly string AnimHoverBgOut = "anim_node_charge_key_tip_hoverBg1_out";

	private static readonly string AnimHoverBgIn = "anim_node_charge_key_tip_hoverBg1_in";

	private Func<int> m_getChargeState;

	private Func<float> m_getChargeValue;

	private Action m_onExit;

	private bool m_hideExit;

	private bool m_exitBtnPressed;

	private bool m_mobileAttackPressed;

	private bool m_mobileAttackReleasePending;

	private bool m_isChargeDragging;

	private bool m_isCancelHover;

	private bool m_mobileCancelSent;

	private bool m_isPowerBarVisible;

	private bool m_isCancelTipVisible;

	private bool m_isCancelHoverVisible;

	private float m_powerBarHideRemaining = -1f;

	private float m_cancelTipHideRemaining = -1f;

	private float m_cancelHoverHideRemaining = -1f;

	private int m_ignorePowerBarValueUntilFrame = -1;

	private ChargeState m_displayState;

	private bool m_isMobile
	{
		get
		{
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				return !InputManager.IsEnableGamePad;
			}
			return false;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_rankPopupPos = bind.GetComponent<RectTransform>("rank_popup_pos");
		m_scorePopupPos = bind.GetComponent<RectTransform>("score_popup_pos");
		m_normal = bind.GetComponent<Animator>("normal");
		m_animationCancelHover = bind.GetComponent<Animation>("animationCancelHover");
		m_animatorChargeLoop = bind.GetComponent<Animator>("animatorChargeLoop");
		m_animationPowerBar = bind.GetComponent<Animation>("animationPowerBar");
		m_animationCancelTip = bind.GetComponent<Animation>("animationCancelTip");
		m_joystick = bind.GetComponent<LJoystick>("joystick");
		m_imgBarFill = new LImageBinderWrapFloat("img_bar_fill", bind);
		m_nodePowerBar = new GameObjectBinderWrapBool("node_power_bar", bind);
		m_nodeNormalTip = new GameObjectBinderWrapBool("node_normal_tip", bind);
		m_nodeCancelKeyTip = new GameObjectBinderWrapBool("node_cancel_key_tip", bind);
		m_onDownCharge = new LDragButtonBinderWrap<UnityAction>("onDown_charge", bind);
		m_onPointerEnterCancel = new LButtonBinderWrap<UnityAction>("onPointerEnter_cancel", bind);
		m_onPointerExitCancel = new LButtonBinderWrap<UnityAction>("onPointerExit_cancel", bind);
		m_onDragEndCharge = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragEnd_charge", bind);
		m_onDropCancel = new LDropZoneBinderWrap<UnityAction<int>>("onDrop_cancel", bind);
		m_onUpCharge = new LDragButtonBinderWrap<UnityAction>("onUp_charge", bind);
		m_onDragBeginCharge = new LDragButtonBinderWrap<UnityAction<Vector2>>("onDragBegin_charge", bind);
		m_cancelNormalBg = new GameObjectBinderWrapBool("cancelNormalBg", bind);
		m_cancelHoverBg = new GameObjectBinderWrapBool("cancelHoverBg", bind);
		m_chargeNormal = new GameObjectBinderWrapBool("chargeNormal", bind);
		m_chargeCharging = new GameObjectBinderWrapBool("chargeCharging", bind);
		m_nodeBoard = new GameObjectBinderWrapBool("node_board", bind);
		m_exitBtn = new LButtonBinderWrap<UnityAction>("exit_btn", bind);
		m_goExitBtn = new GameObjectBinderWrapBool("go_exit_btn", bind);
		m_mouse1 = new GameObjectBinderWrapBool("mouse1", bind);
		m_mouse2 = new GameObjectBinderWrapBool("mouse2", bind);
		m_mouse3 = new GameObjectBinderWrapBool("mouse3", bind);
		m_chargeGamepadKey = new GameObjectBinderWrapBool("chargeGamepadKey", bind);
		m_cancelGamepadKey = new GameObjectBinderWrapBool("cancelGamepadKey", bind);
		m_exitGamepadKey = new GameObjectBinderWrapBool("exitGamepadKey", bind);
		m_clickarea = new GameObjectBinderWrapBool("clickarea", bind);
	}

	public override void Created()
	{
		ApplySkillState(ChargeState.None, force: true);
		m_exitBtn.Add = OnClickExit;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_onDownCharge.Add = OnChargeDown;
			m_onUpCharge.Add = OnChargeUp;
			m_onDragBeginCharge.Add = OnChargeDragBegin;
			m_onDragEndCharge.Add = OnChargeDragEnd;
			m_onPointerEnterCancel.Add = OnCancelPointerEnter;
			m_onPointerExitCancel.Add = OnCancelPointerExit;
			m_onDropCancel.Add = OnCancelDrop;
		}
	}

	public override void OnOpen()
	{
		RegisterListeners();
		base.OnOpen();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		Refresh();
	}

	private void Refresh()
	{
		ResetMobileInputState();
		ResetAnimatedNodeState();
		m_exitBtnPressed = false;
		if (options is PageBowlingOptions opts)
		{
			RefreshOptions(opts);
		}
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		m_chargeGamepadKey.Value = isEnableGamePad;
		m_cancelGamepadKey.Value = isEnableGamePad;
		m_mouse1.Value = !m_isMobile && !isEnableGamePad;
		m_mouse2.Value = !m_isMobile && !isEnableGamePad;
		m_mouse3.Value = !m_isMobile & !isEnableGamePad;
		InputManager.SetInputmap(EInputMapType.PageBowling, enableUI: true);
		RegisterBowlingJoystick();
		SyncSkillState(force: true);
	}

	public override void OnClose()
	{
		ResetMobileInputState();
		ResetAnimatedNodeState();
		m_exitBtnPressed = false;
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		moduleCtrl?.CloseAllSubModules();
		ApplySkillState(ChargeState.None, force: true);
		SetChallengeOffscreen(offscreen: false);
		UnregisterBowlingJoystick();
		m_getChargeState = null;
		m_getChargeValue = null;
		m_onExit = null;
		m_hideExit = false;
		RemoveListeners();
		base.OnClose();
	}

	public void OnUpdate(float time)
	{
		if (!bOpen)
		{
			return;
		}
		moduleCtrl?.Update();
		SyncSkillState(force: false);
		FlushPendingMobileAttackRelease();
		UpdateAnimatedNodeHide(time);
		if (IsChargingState(m_displayState))
		{
			if (Time.frameCount <= m_ignorePowerBarValueUntilFrame)
			{
				SetPowerBarValue(0f);
			}
			else
			{
				SetPowerBarValue(m_getChargeValue?.Invoke() ?? 0f);
			}
		}
	}

	public void RefreshOptions(PageBowlingOptions opts)
	{
		if (opts != null)
		{
			if (opts.getChargeState != null)
			{
				m_getChargeState = opts.getChargeState;
			}
			if (opts.getChargeValue != null)
			{
				m_getChargeValue = opts.getChargeValue;
			}
			if (opts.onExit != null)
			{
				m_onExit = opts.onExit;
			}
			m_hideExit = opts.hideExit;
			if (m_goExitBtn.bindData.obj != null)
			{
				m_goExitBtn.Value = !m_hideExit;
			}
			if (m_exitGamepadKey.bindData.obj != null)
			{
				m_exitGamepadKey.Value = InputManager.IsEnableGamePad && !m_hideExit;
			}
		}
	}

	private void OnClickExit()
	{
		if (!m_exitBtnPressed)
		{
			m_exitBtnPressed = true;
			ShowExitConfirmDialog();
		}
	}

	private void ShowExitConfirmDialog()
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtTitle = TDWordsTable.GetValue("ui_challenge_retry_title");
		pageCommonTipParams.txtContent = TDWordsTable.GetValue("ui_challenge_retry_defeat_des");
		pageCommonTipParams.hideCancel = false;
		pageCommonTipParams.txtCancel = TDWordsTable.GetValue("ui_worldgame_riderunner_retry_cancel");
		pageCommonTipParams.txtConfirm = TDWordsTable.GetValue("ui_worldgame_riderunner_retry_confirm");
		pageCommonTipParams.confirmCallback = OnExitConfirmed;
		pageCommonTipParams.pageClosedCallback = () =>
		{
			m_exitBtnPressed = false;
		};
		pageCommonTipParams.useStaticBackGround = false;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnExitConfirmed()
	{
		m_onExit?.Invoke();
	}

	private void OnChargeDown()
	{
		if (bOpen && !m_exitBtnPressed && m_isMobile && (m_displayState == ChargeState.Normal || m_displayState == ChargeState.Canceled))
		{
			m_mobileAttackPressed = true;
			m_mobileAttackReleasePending = false;
			m_isChargeDragging = false;
			m_isCancelHover = false;
			m_mobileCancelSent = false;
			RefreshPage();
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_BSFJQ_Charge_Start");
			InputManager.OnUITriggerKey(EInputKeyType.EMainAttack, isPress: true);
		}
	}

	private void OnChargeUp()
	{
		if (bOpen && !m_exitBtnPressed && m_isMobile && !m_isChargeDragging)
		{
			ReleaseMobileAttack();
		}
	}

	private void OnChargeDragBegin(Vector2 position)
	{
		if (bOpen && !m_exitBtnPressed && m_isMobile && m_mobileAttackPressed)
		{
			m_isChargeDragging = true;
		}
	}

	private void OnChargeDragEnd(Vector2 position)
	{
		if (bOpen && !m_exitBtnPressed && m_isMobile && m_mobileAttackPressed)
		{
			m_isChargeDragging = false;
			if (m_isCancelHover)
			{
				DispatchMobileCancel();
			}
			else
			{
				ReleaseMobileAttack();
			}
		}
	}

	private void OnCancelPointerEnter()
	{
		if (bOpen && !m_exitBtnPressed && m_isMobile && m_mobileAttackPressed)
		{
			m_isCancelHover = true;
			RefreshPage();
		}
	}

	private void OnCancelPointerExit()
	{
		if (bOpen && !m_exitBtnPressed && m_isMobile)
		{
			m_isCancelHover = false;
			RefreshPage();
		}
	}

	private void OnCancelDrop(int dropIndex)
	{
		if (bOpen && !m_exitBtnPressed && m_isMobile && dropIndex == 1)
		{
			DispatchMobileCancel();
		}
	}

	private void DispatchMobileCancel()
	{
		if (m_mobileAttackPressed && !m_mobileCancelSent)
		{
			m_mobileCancelSent = true;
			m_isCancelHover = false;
			RefreshPage();
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_BSFJQ_Cancel");
			InputManager.OnUITriggerKey(EInputKeyType.ESkillCancel, isPress: true);
			InputManager.OnUITriggerKey(EInputKeyType.ESkillCancel, isPress: false);
			ReleaseMobileAttack();
		}
	}

	private void ReleaseMobileAttack()
	{
		if (m_mobileAttackPressed)
		{
			m_mobileAttackPressed = false;
			m_isChargeDragging = false;
			m_isCancelHover = false;
			RefreshPage();
			if (IsChargingState(m_displayState))
			{
				InputManager.OnUITriggerKey(EInputKeyType.EMainAttack, isPress: false);
			}
			else
			{
				m_mobileAttackReleasePending = true;
			}
		}
	}

	private void FlushPendingMobileAttackRelease()
	{
		if (m_mobileAttackReleasePending && IsChargingState(m_displayState))
		{
			m_mobileAttackReleasePending = false;
			InputManager.OnUITriggerKey(EInputKeyType.EMainAttack, isPress: false);
		}
	}

	private void ResetMobileInputState()
	{
		m_mobileAttackPressed = false;
		m_mobileAttackReleasePending = false;
		m_isChargeDragging = false;
		m_isCancelHover = false;
		m_mobileCancelSent = false;
	}

	private void SyncSkillState(bool force)
	{
		ChargeState chargeState = ToChargeState(m_getChargeState?.Invoke() ?? 0);
		if (force || chargeState != m_displayState)
		{
			ApplySkillState(chargeState, force);
		}
	}

	private void ApplySkillState(ChargeState state, bool force)
	{
		if (!force && state == m_displayState)
		{
			return;
		}
		bool flag = IsChargingState(m_displayState);
		m_displayState = state;
		bool flag2 = IsChargingState(state);
		if (flag2 && !flag)
		{
			SetPowerBarValue(0f);
			m_ignorePowerBarValueUntilFrame = Time.frameCount + 1;
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_BSFJQ_Charge_Up");
		}
		if (flag && !flag2)
		{
			AudioManager.Play("Stop_SFX_World_GPO_Puzzle_BSFJQ_Charge_Up");
		}
		if (!flag2)
		{
			SetPowerBarValue(0f);
			m_ignorePowerBarValueUntilFrame = -1;
			if (state != ChargeState.Charging)
			{
				m_isCancelHover = false;
				m_mobileCancelSent = false;
			}
		}
		RefreshPage();
	}

	private static ChargeState ToChargeState(int state)
	{
		return state switch
		{
			1 => ChargeState.Normal, 
			2 => ChargeState.Charging, 
			3 => ChargeState.Canceling, 
			4 => ChargeState.Canceled, 
			_ => ChargeState.None, 
		};
	}

	private static bool IsChargingState(ChargeState state)
	{
		if (state != ChargeState.Charging)
		{
			return state == ChargeState.Canceling;
		}
		return true;
	}

	public bool TryGetScorePopupScreenPos(out Vector3 screenPos)
	{
		return TryGetPopupScreenPos(m_scorePopupPos, out screenPos);
	}

	public bool TryGetRankPopupScreenPos(out Vector3 screenPos)
	{
		return TryGetPopupScreenPos(m_rankPopupPos, out screenPos);
	}

	private bool TryGetPopupScreenPos(RectTransform popupPos, out Vector3 screenPos)
	{
		if (!popupPos || !CameraManager.uiCamera)
		{
			screenPos = Vector3.zero;
			return false;
		}
		screenPos = CameraManager.uiCamera.WorldToScreenPoint(popupPos.position);
		return true;
	}

	private void RefreshPage()
	{
		if (IsBindingReady())
		{
			bool flag = m_displayState != ChargeState.None;
			bool flag2 = IsChargingState(m_displayState);
			bool cancelHoverVisible = (m_isMobile & flag2) && m_isCancelHover;
			if (!flag)
			{
				ResetAnimatedNodeState();
			}
			m_nodeBoard.Value = flag;
			m_nodeNormalTip.Value = flag;
			SetChallengeOffscreen(!flag);
			RefreshJoystickVisible(flag);
			SetPowerBarVisible(flag & flag2);
			SetCancelTipVisible(flag & flag2);
			m_animatorChargeLoop.SetBool(ChargeStateSwitchingParameter, flag & flag2);
			m_normal.SetBool(ChargeStateSwitchingParameterNormal, flag & flag2);
			SetCancelHoverVisible(cancelHoverVisible);
		}
	}

	private bool IsBindingReady()
	{
		if (!(m_imgBarFill.bindData.obj != null) || !(m_nodePowerBar.bindData.obj != null) || !(m_nodeNormalTip.bindData.obj != null) || !(m_nodeCancelKeyTip.bindData.obj != null) || !(m_nodeBoard.bindData.obj != null) || !(m_animationCancelTip != null) || !(m_animatorChargeLoop != null) || !(m_normal != null))
		{
			return false;
		}
		if (!m_isMobile)
		{
			return true;
		}
		if (m_cancelHoverBg.bindData.obj != null && m_onDownCharge.bindData.obj != null && m_onUpCharge.bindData.obj != null && m_onDragBeginCharge.bindData.obj != null && m_onDragEndCharge.bindData.obj != null && m_onPointerEnterCancel.bindData.obj != null && m_onPointerExitCancel.bindData.obj != null && m_onDropCancel.bindData.obj != null)
		{
			return m_animationCancelHover != null;
		}
		return false;
	}

	private void SetPowerBarValue(float value)
	{
		if (m_imgBarFill.bindData.obj != null)
		{
			m_imgBarFill.Value = Mathf.Clamp01(value);
		}
	}

	private void SetPowerBarVisible(bool visible)
	{
		if (visible)
		{
			m_powerBarHideRemaining = -1f;
			m_nodePowerBar.Value = true;
			if (!m_isPowerBarVisible)
			{
				PlayAnimation(m_animationPowerBar, AnimPowerBarIn);
			}
			m_isPowerBarVisible = true;
		}
		else if (!m_isPowerBarVisible)
		{
			if (m_powerBarHideRemaining < 0f)
			{
				m_nodePowerBar.Value = false;
			}
		}
		else
		{
			m_isPowerBarVisible = false;
			if (PlayAnimation(m_animationPowerBar, AnimPowerBarOut))
			{
				m_powerBarHideRemaining = 0.2f;
			}
			else
			{
				m_nodePowerBar.Value = false;
			}
		}
	}

	private void SetCancelTipVisible(bool visible)
	{
		if (visible)
		{
			m_cancelTipHideRemaining = -1f;
			m_nodeCancelKeyTip.Value = true;
			if (!m_isCancelTipVisible)
			{
				PlayAnimation(m_animationCancelTip, AnimCancelTipIn);
			}
			m_isCancelTipVisible = true;
		}
		else if (!m_isCancelTipVisible)
		{
			if (m_cancelTipHideRemaining < 0f)
			{
				m_nodeCancelKeyTip.Value = false;
			}
		}
		else
		{
			m_isCancelTipVisible = false;
			if (PlayAnimation(m_animationCancelTip, AnimCancelTipOut))
			{
				m_cancelTipHideRemaining = 0.167f;
			}
			else
			{
				m_nodeCancelKeyTip.Value = false;
			}
		}
	}

	private void SetCancelHoverVisible(bool visible)
	{
		if (visible)
		{
			m_cancelHoverHideRemaining = -1f;
			m_cancelHoverBg.Value = true;
			if (!m_isCancelHoverVisible)
			{
				PlayAnimation(m_animationCancelHover, AnimHoverBgIn);
			}
			m_isCancelHoverVisible = true;
		}
		else if (!m_isCancelHoverVisible)
		{
			if (m_cancelHoverHideRemaining < 0f)
			{
				m_cancelHoverBg.Value = false;
			}
		}
		else
		{
			m_isCancelHoverVisible = false;
			if (PlayAnimation(m_animationCancelHover, AnimHoverBgOut))
			{
				m_cancelHoverHideRemaining = 0.2f;
			}
			else
			{
				m_cancelHoverBg.Value = false;
			}
		}
	}

	private void UpdateAnimatedNodeHide(float deltaTime)
	{
		if (m_powerBarHideRemaining >= 0f)
		{
			m_powerBarHideRemaining -= deltaTime;
			if (m_powerBarHideRemaining <= 0f)
			{
				m_powerBarHideRemaining = -1f;
				if (!m_isPowerBarVisible)
				{
					m_nodePowerBar.Value = false;
				}
			}
		}
		if (m_cancelTipHideRemaining >= 0f)
		{
			m_cancelTipHideRemaining -= deltaTime;
			if (m_cancelTipHideRemaining <= 0f)
			{
				m_cancelTipHideRemaining = -1f;
				if (!m_isCancelTipVisible)
				{
					m_nodeCancelKeyTip.Value = false;
				}
			}
		}
		if (!(m_cancelHoverHideRemaining >= 0f))
		{
			return;
		}
		m_cancelHoverHideRemaining -= deltaTime;
		if (m_cancelHoverHideRemaining <= 0f)
		{
			m_cancelHoverHideRemaining = -1f;
			if (!m_isCancelHoverVisible)
			{
				m_cancelHoverBg.Value = false;
			}
		}
	}

	private void ResetAnimatedNodeState()
	{
		m_isPowerBarVisible = false;
		m_isCancelTipVisible = false;
		m_isCancelHoverVisible = false;
		m_powerBarHideRemaining = -1f;
		m_cancelTipHideRemaining = -1f;
		m_cancelHoverHideRemaining = -1f;
		if (m_nodePowerBar.bindData.obj != null)
		{
			m_nodePowerBar.Value = false;
		}
		if (m_nodeCancelKeyTip.bindData.obj != null)
		{
			m_nodeCancelKeyTip.Value = false;
		}
		if (m_cancelHoverBg.bindData.obj != null)
		{
			m_cancelHoverBg.Value = false;
		}
		if (m_animatorChargeLoop != null)
		{
			m_animatorChargeLoop.SetBool(ChargeStateSwitchingParameter, value: false);
		}
		if (m_normal != null)
		{
			m_normal.SetBool(ChargeStateSwitchingParameterNormal, value: false);
		}
	}

	private static bool PlayAnimation(Animation animation, string animationName)
	{
		if (animation == null || animation.GetClip(animationName) == null)
		{
			return false;
		}
		animation.get_Item(animationName).time = 0f;
		animation.Play(animationName);
		animation.Sample();
		return true;
	}

	private void SetChallengeOffscreen(bool offscreen)
	{
		if (UIManager.GetPage(UIPageName.pageChallengeMain) is PageChallengeMain pageChallengeMain)
		{
			pageChallengeMain.SetBowlingPageOffscreen(offscreen);
		}
	}

	private void RegisterBowlingJoystick()
	{
		if (m_isMobile && !(m_joystick == null))
		{
			LJoystick playerJoystick = JoystickManager.GetPlayerJoystick();
			if (!(playerJoystick == m_joystick))
			{
				m_oldJoystick = playerJoystick;
				JoystickManager.SetPlayerJoystick(m_joystick);
			}
		}
	}

	private void UnregisterBowlingJoystick()
	{
		if (!m_isMobile || m_joystick == null)
		{
			return;
		}
		m_joystick.ResetState();
		if (JoystickManager.GetPlayerJoystick() == m_joystick)
		{
			if (m_oldJoystick != null)
			{
				JoystickManager.SetPlayerJoystick(m_oldJoystick);
			}
			else
			{
				m_joystick.IsValid = false;
			}
		}
		m_oldJoystick = null;
	}

	private void RefreshJoystickVisible(bool visible)
	{
		if (m_isMobile && !(m_joystick == null))
		{
			if (!visible && m_joystick != null && JoystickManager.GetPlayerJoystick() == m_joystick)
			{
				JoystickManager.ResetJoyState();
			}
			m_clickarea.Value = visible;
			m_joystick.gameObject.SetActive(visible);
		}
	}

	public override bool GamepadEsc()
	{
		if (m_hideExit)
		{
			return true;
		}
		if (InputManager.IsEnableGamePad)
		{
			return true;
		}
		OnExitConfirmed();
		return true;
	}

	public void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_Option, OnOptionKey);
		InputManager.AddKeyListener(EInputKeyType.EMainAttack, OnChargeKey);
		InputManager.AddKeyListener(EInputKeyType.ESkillCancel, OnCancelKey);
	}

	public void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_Option, OnOptionKey);
		InputManager.RemoveKeyListener(EInputKeyType.EMainAttack, OnChargeKey);
		InputManager.RemoveKeyListener(EInputKeyType.ESkillCancel, OnCancelKey);
	}

	private void OnChargeKey(bool isPressed)
	{
		if (isPressed && bOpen && !m_exitBtnPressed && !m_isMobile && (m_displayState == ChargeState.Normal || m_displayState == ChargeState.Canceled))
		{
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_BSFJQ_Charge_Start");
		}
	}

	private void OnCancelKey(bool isPressed)
	{
		if (isPressed && bOpen && !m_exitBtnPressed && !m_isMobile && IsChargingState(m_displayState))
		{
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_BSFJQ_Cancel");
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		Refresh();
	}

	private void OnOptionKey(bool isPressed)
	{
		if (!isPressed && isShowed && !m_hideExit)
		{
			Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
			if (topPage == this || topPage is PagePlayableMain)
			{
				OnClickExit();
			}
		}
	}

	public void OnEsc()
	{
		if (!InputManager.IsEnableGamePad)
		{
			OnClickExit();
		}
	}
}
