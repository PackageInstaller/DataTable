using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellShortcutKey : UIModule, IShortcutKeyView
{
	protected const string ACTIVE_ICON = "active_icon";

	protected const string ACTIVE_KEYBG = "active_keybg";

	protected const string ACTIVE_KEYLONG = "active_keylong";

	protected const string ACTIVE_TIP = "active_tip";

	protected const string IMG_ICON = "img_icon";

	protected const string TXT_KEY = "txt_key";

	protected const string TXT_LONG_KEY = "txt_longKey";

	protected const string TXT_TIP = "txt_tip";

	protected const string TXT_KEY_DOUBLE = "txt_keyDouble";

	protected const string ACTIVE_KEY_DOUBLE = "active_keyDouble";

	protected const string IMG_DOUBLE_LENGTH = "imgDoubleLength";

	protected const string RECT_KEY_LAYOUT = "rect_keyLayout";

	protected const string RECT_LONG_LAYOUT = "rect_LongLayout";

	protected const string RECT_DOUBLE_LAYOUT = "rect_DoubleLayout";

	protected const string ANI_COMMON_KEY = "ani_CommonKey";

	protected const string ANI_DOUBLE_KEY = "ani_DoubleKey";

	protected const string ANI_COMMON_KEY_END = "ani_CommonKeyEnd";

	protected const string ANI_DOUBLE_KEY_END = "ani_DoubleKeyEnd";

	protected const string ANI_KEY_MOUSE = "ani_keyMouse";

	protected const string ANI_KEY_MOUSE_END = "ani_keyMouseEnd";

	protected const string ACTIVE_PANEL_PAD = "active_panel_pad";

	protected const string IMG_ICON_PAD = "img_icon_pad";

	protected const string ACTIVE_LONGPRESS_PAD = "active_longpress_pad";

	protected GameObjectBinderWrapBool m_activeIcon;

	protected GameObjectBinderWrapBool m_activeKeybg;

	protected GameObjectBinderWrapBool m_activeKeylong;

	protected GameObjectBinderWrapBool m_activeTip;

	protected LImageBinderWrap<string> m_imgIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtKey;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLongKey;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtKeyDouble;

	protected GameObjectBinderWrapBool m_activeKeyDouble;

	protected RectTransformBinderWrapVector2 m_imgDoubleLength;

	protected LAnimationBinderWrap<string> m_aniCommonKey;

	protected LAnimationBinderWrap<string> m_aniDoubleKey;

	protected LAnimationBinderWrap<UnityAction<string>> m_aniCommonKeyEnd;

	protected LAnimationBinderWrap<UnityAction<string>> m_aniDoubleKeyEnd;

	protected LAnimationBinderWrap<string> m_aniKeyMouse;

	protected LAnimationBinderWrap<UnityAction<string>> m_aniKeyMouseEnd;

	protected GameObjectBinderWrapBool m_activePanelPad;

	protected LImageBinderWrap<string> m_imgIconPad;

	protected GameObjectBinderWrapBool m_activeLongpressPad;

	protected const string PANEL_PAD_LAYOUT = "panel_pad_layout";

	protected const string ANI_COMMON_KEY_LONG_PRESS = "ani_CommonKeyLongPress";

	protected const string ANI_GAMEPAD_KEY_LONG_PRESS = "ani_GamepadKeyLongPress";

	protected LayoutElement m_panelPadLayout;

	protected Animator m_aniCommonKeyLongPress;

	protected Animator m_aniGamepadKeyLongPress;

	private HorizontalLayoutGroup m_keyLayout;

	private HorizontalLayoutGroup m_longLayout;

	private HorizontalLayoutGroup m_doubleLayout;

	private TimerComponent m_Timer;

	private const float m_doubleLength = 11.5f;

	private int m_inputOnClick;

	private string m_keyCode = "";

	private bool m_isPlay;

	private bool m_isMouse;

	private bool m_isGamepad;

	private EShortcutGuideType m_shortType;

	private InputAction m_cachedAction;

	private float m_holdDuration;

	private const string DURATION_PATTERN = "duration=([\\d\\.]+)";

	private const string INTERACTION_HOLD = "Hold";

	private const string PARAM_LONG_PRESS_SPEED = "anim_longpresskey_press_speed";

	private float m_overrideHoldDuration;

	private const float GUIDE_LAYOUT_WIDTH = 64f;

	private float holdDuration
	{
		get
		{
			if (!(m_overrideHoldDuration > 0f))
			{
				return m_holdDuration;
			}
			return m_overrideHoldDuration;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_panelPadLayout = bind.GetComponent<LayoutElement>("panel_pad_layout");
		m_aniCommonKeyLongPress = bind.GetComponent<Animator>("ani_CommonKeyLongPress");
		m_aniGamepadKeyLongPress = bind.GetComponent<Animator>("ani_GamepadKeyLongPress");
		m_activeIcon = new GameObjectBinderWrapBool("active_icon", bind);
		m_activeKeybg = new GameObjectBinderWrapBool("active_keybg", bind);
		m_activeKeylong = new GameObjectBinderWrapBool("active_keylong", bind);
		m_activeTip = new GameObjectBinderWrapBool("active_tip", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtKey = new LTextMeshProUGUIBinderWrap<string>("txt_key", bind);
		m_txtLongKey = new LTextMeshProUGUIBinderWrap<string>("txt_longKey", bind);
		m_txtTip = new LTextMeshProUGUIBinderWrap<string>("txt_tip", bind);
		m_txtKeyDouble = new LTextMeshProUGUIBinderWrap<string>("txt_keyDouble", bind);
		m_activeKeyDouble = new GameObjectBinderWrapBool("active_keyDouble", bind);
		m_imgDoubleLength = new RectTransformBinderWrapVector2("imgDoubleLength", bind);
		m_aniCommonKey = new LAnimationBinderWrap<string>("ani_CommonKey", bind);
		m_aniDoubleKey = new LAnimationBinderWrap<string>("ani_DoubleKey", bind);
		m_aniCommonKeyEnd = new LAnimationBinderWrap<UnityAction<string>>("ani_CommonKeyEnd", bind);
		m_aniDoubleKeyEnd = new LAnimationBinderWrap<UnityAction<string>>("ani_DoubleKeyEnd", bind);
		m_aniKeyMouse = new LAnimationBinderWrap<string>("ani_keyMouse", bind);
		m_aniKeyMouseEnd = new LAnimationBinderWrap<UnityAction<string>>("ani_keyMouseEnd", bind);
		m_activePanelPad = new GameObjectBinderWrapBool("active_panel_pad", bind);
		m_imgIconPad = new LImageBinderWrap<string>("img_icon_pad", bind);
		m_activeLongpressPad = new GameObjectBinderWrapBool("active_longpress_pad", bind);
	}

	public void SetHoldDuration(float duration)
	{
		m_overrideHoldDuration = duration;
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
		m_keyLayout = bind.Get<RectTransform>("rect_keyLayout").GetComponent<HorizontalLayoutGroup>();
		m_longLayout = bind.Get<RectTransform>("rect_LongLayout").GetComponent<HorizontalLayoutGroup>();
		m_doubleLayout = bind.Get<RectTransform>("rect_DoubleLayout").GetComponent<HorizontalLayoutGroup>();
		m_aniCommonKeyEnd.Add = OnAnimEnd;
		m_aniDoubleKeyEnd.Add = OnAnimEnd;
		m_aniKeyMouseEnd.Add = OnAnimEnd;
		HideAll();
	}

	public void Refresh(SingleShortcutParams singleShortcutParams, bool isPlay = false)
	{
		m_keyCode = singleShortcutParams.keyCode;
		m_shortType = EShortcutGuideType.none;
		m_isMouse = false;
		m_isGamepad = false;
		m_isPlay = isPlay;
		m_overrideHoldDuration = 0f;
		HideAll();
		switch (singleShortcutParams.guideViewType)
		{
		case EShortcutGuideType.keyBg:
		case EShortcutGuideType.keyLong:
		case EShortcutGuideType.keyDouble:
			DealWithShortcut(singleShortcutParams);
			break;
		case EShortcutGuideType.txtTip:
			m_activeTip.Value = true;
			m_txtTip.Value = singleShortcutParams.keyDesc;
			break;
		}
		RefreshInputActionListener();
	}

	public void DealWithShortcutAndTxtGamepad(SingleShortcutParams singleShortcutParams)
	{
		if (InputManager.TryGetKeyImagePath(singleShortcutParams.keyDesc, out var res))
		{
			m_isGamepad = true;
			m_activePanelPad.Value = true;
			m_imgIconPad.Value = res;
			if (singleShortcutParams.guideViewType == EShortcutGuideType.keyBg || singleShortcutParams.guideViewType == EShortcutGuideType.keyLong)
			{
				m_shortType = singleShortcutParams.guideViewType;
			}
			m_activeLongpressPad.Value = singleShortcutParams.guideViewType == EShortcutGuideType.keyLong;
			m_activeTip.Value = true;
			m_txtTip.Value = singleShortcutParams.keyCode;
		}
	}

	public void DealWithShortcutGamepad(SingleShortcutParams singleShortcutParams)
	{
		if (InputManager.GetCurrentDevice(includeVirtualMouse: false) == null)
		{
			return;
		}
		if (string.Equals(GetParentPageName(), "pageGuideCombinedTip"))
		{
			m_panelPadLayout.minWidth = 64f;
			m_panelPadLayout.preferredWidth = 64f;
		}
		if (InputManager.TryGetKeyImagePath(singleShortcutParams.keyDesc, out var res))
		{
			m_isGamepad = true;
			m_activePanelPad.Value = true;
			m_imgIconPad.Value = res;
			if (singleShortcutParams.guideViewType == EShortcutGuideType.keyBg || singleShortcutParams.guideViewType == EShortcutGuideType.keyLong)
			{
				m_shortType = singleShortcutParams.guideViewType;
			}
			m_activeLongpressPad.Value = singleShortcutParams.guideViewType == EShortcutGuideType.keyLong;
			return;
		}
		if (singleShortcutParams.keyDesc.Length > 1)
		{
			m_keyLayout.padding.left = 30;
			m_keyLayout.padding.right = 30;
		}
		else
		{
			m_keyLayout.padding.left = 24;
			m_keyLayout.padding.right = 24;
		}
		m_activeKeybg.Value = true;
		m_txtKey.Value = singleShortcutParams.keyDesc;
		m_shortType = singleShortcutParams.guideViewType;
	}

	public void DealWithShortcut(SingleShortcutParams singleShortcutParams)
	{
		if (InputManager.IsEnableGamePad)
		{
			DealWithShortcutGamepad(singleShortcutParams);
			return;
		}
		TDGuideIcon dataByKeyCode = TDBaseTable<TDGuideIconTable, TDGuideIcon, int>.GetInstance().GetDataByKeyCode(singleShortcutParams.keyDesc);
		string text2;
		if (dataByKeyCode == null)
		{
			string text = singleShortcutParams.keyDesc;
			if (singleShortcutParams.keyDesc.Length > 5)
			{
				text = text.Substring(0, 5);
			}
			text2 = text;
		}
		else
		{
			text2 = dataByKeyCode.disName.value;
		}
		if (singleShortcutParams.guideViewType == EShortcutGuideType.keyBg)
		{
			if (dataByKeyCode.icon != null && dataByKeyCode.icon.Length != 0)
			{
				m_activeIcon.Value = true;
				m_imgIcon.Value = dataByKeyCode.icon[0];
				m_isMouse = true;
			}
			else
			{
				if (text2.Length > 1)
				{
					m_keyLayout.padding.left = 30;
					m_keyLayout.padding.right = 30;
				}
				else
				{
					m_keyLayout.padding.left = 24;
					m_keyLayout.padding.right = 24;
				}
				m_activeKeybg.Value = true;
				m_txtKey.Value = text2;
				_ = "[CellShortcutKey][Diag] keyBg 走文字分支(无icon). keyDesc:" + singleShortcutParams.keyDesc + ", 显示文字:" + text2;
			}
			m_shortType = singleShortcutParams.guideViewType;
		}
		else if (singleShortcutParams.guideViewType == EShortcutGuideType.keyLong)
		{
			if (dataByKeyCode.icon != null && dataByKeyCode.icon.Length != 0)
			{
				m_activeIcon.Value = true;
				m_imgIcon.Value = dataByKeyCode.holdIcon[0];
				return;
			}
			if (text2.Length > 1)
			{
				m_longLayout.padding.left = 30;
				m_longLayout.padding.right = 30;
			}
			else
			{
				m_longLayout.padding.left = 24;
				m_longLayout.padding.right = 24;
			}
			m_activeKeylong.Value = true;
			m_txtLongKey.Value = text2;
			m_shortType = singleShortcutParams.guideViewType;
		}
		else
		{
			if (singleShortcutParams.guideViewType != EShortcutGuideType.keyDouble)
			{
				return;
			}
			if (m_isPlay)
			{
				m_aniDoubleKey.Value = "anim_double_init";
			}
			if (dataByKeyCode.icon != null && dataByKeyCode.icon.Length != 0)
			{
				m_activeIcon.Value = true;
				m_imgIcon.Value = dataByKeyCode.holdIcon[0];
				return;
			}
			m_activeKeyDouble.Value = true;
			m_txtKeyDouble.Value = text2;
			if (text2.Length > 1)
			{
				m_doubleLayout.padding.left = 30;
				m_doubleLayout.padding.right = 30;
			}
			else
			{
				m_doubleLayout.padding.left = 24;
				m_doubleLayout.padding.right = 24;
			}
			m_shortType = singleShortcutParams.guideViewType;
		}
	}

	public string GetByShortType()
	{
		return m_keyCode;
	}

	private void HideAll()
	{
		m_activeIcon.Value = false;
		m_activeKeybg.Value = false;
		m_activeKeylong.Value = false;
		m_activeTip.Value = false;
		m_activeKeyDouble.Value = false;
		m_activePanelPad.Value = false;
	}

	public void OnPlayAnimation(bool isPress)
	{
		switch (m_shortType)
		{
		case EShortcutGuideType.keyBg:
			if (isPress)
			{
				if (m_isMouse || m_isGamepad)
				{
					m_aniKeyMouse.Value = "anim_commonicon_click";
				}
				else
				{
					m_aniCommonKey.Value = "anim_key1_press";
				}
			}
			break;
		case EShortcutGuideType.keyLong:
			if (isPress)
			{
				ApplyLongPressAnimSpeed();
			}
			if (!m_isGamepad && m_aniCommonKeyLongPress != null)
			{
				m_aniCommonKeyLongPress.SetBool("Press", isPress);
			}
			if (m_isGamepad && m_aniGamepadKeyLongPress != null)
			{
				m_aniGamepadKeyLongPress.SetBool("Press", isPress);
			}
			break;
		case EShortcutGuideType.keyDouble:
			if (isPress)
			{
				if (m_inputOnClick == 0)
				{
					m_Timer.ClearTimer();
					m_aniDoubleKey.Value = "anim_double_click1";
					m_inputOnClick = 1;
				}
				else if (m_inputOnClick == 1)
				{
					m_Timer.ClearTimer();
					m_aniDoubleKey.Value = "anim_double_click2";
					m_inputOnClick = 0;
				}
			}
			break;
		}
	}

	private void OnAnimEnd(string animClipName)
	{
		switch (m_shortType)
		{
		case EShortcutGuideType.keyBg:
			if (m_isMouse || m_isGamepad)
			{
				m_aniKeyMouse.Value = "anim_commonicon_reset";
			}
			else
			{
				m_aniCommonKey.Value = "anim_key1_normal";
			}
			break;
		case EShortcutGuideType.keyDouble:
			if (!m_Timer.FindTimer("keyDouble") && animClipName.Equals("anim_double_click1"))
			{
				m_Timer.AddTimerOnce("keyDouble", (float deltaTime) =>
				{
					m_inputOnClick = 0;
					m_aniDoubleKey.Value = "anim_double_reset";
				}, 0.3f);
			}
			break;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_aniCommonKeyEnd.Remove = OnAnimEnd;
		m_aniDoubleKeyEnd.Remove = OnAnimEnd;
		m_aniKeyMouseEnd.Remove = OnAnimEnd;
		if (m_cachedAction != null)
		{
			m_cachedAction.started -= OnInputActionStateChange;
			m_cachedAction.canceled -= OnInputActionStateChange;
		}
	}

	private void RefreshInputActionListener()
	{
		if (m_cachedAction != null)
		{
			m_cachedAction.started -= OnInputActionStateChange;
			m_cachedAction.canceled -= OnInputActionStateChange;
		}
		m_holdDuration = 0f;
		if (m_shortType != EShortcutGuideType.keyLong)
		{
			return;
		}
		m_cachedAction = InputManager.GetAction(m_keyCode);
		if (m_cachedAction == null)
		{
			return;
		}
		List<InputBinding> bindingsForCurrentScheme = InputManager.GetBindingsForCurrentScheme(m_cachedAction);
		if (bindingsForCurrentScheme != null)
		{
			foreach (InputBinding item in bindingsForCurrentScheme)
			{
				if (!string.IsNullOrEmpty(item.interactions) && item.interactions.Contains("Hold"))
				{
					Match match = Regex.Match(item.interactions, "duration=([\\d\\.]+)");
					if (match.Success && float.TryParse(match.Groups.get_Item(1).Value, out var result))
					{
						m_holdDuration = result;
					}
					break;
				}
			}
		}
		m_cachedAction.started += OnInputActionStateChange;
		m_cachedAction.canceled += OnInputActionStateChange;
	}

	private void OnInputActionStateChange(InputAction.CallbackContext context)
	{
		if (InputManager.IsEnableGamePad)
		{
			if (context.started)
			{
				OnPlayAnimation(isPress: true);
			}
			else if (context.canceled)
			{
				OnPlayAnimation(isPress: false);
			}
		}
	}

	private void ApplyLongPressAnimSpeed()
	{
		float num = holdDuration;
		if (!(num <= 0f))
		{
			float multiplier = 1f / num;
			SetLongPressSpeedMultiplier(m_isGamepad ? m_aniGamepadKeyLongPress : m_aniCommonKeyLongPress, multiplier);
		}
	}

	private static void SetLongPressSpeedMultiplier(Animator animator, float multiplier)
	{
		if (animator == null)
		{
			return;
		}
		if (!HasParameter(animator, "anim_longpresskey_press_speed"))
		{
			RuntimeAnimatorController runtimeAnimatorController = animator.runtimeAnimatorController;
			string arg = ((runtimeAnimatorController != null) ? runtimeAnimatorController.name : "null");
			string arg2 = string.Join(", ", Array.ConvertAll(animator.parameters, (AnimatorControllerParameter p) => p.name));
			MJLog.LogError("[CellShortcutKey] {0} 缺少 float 参数 {1}，长按倍速无法生效。现有参数: [{2}]", arg, "anim_longpresskey_press_speed", arg2, ELogModule.UIMgr);
		}
		else
		{
			animator.SetFloat("anim_longpresskey_press_speed", multiplier);
		}
	}

	private static bool HasParameter(Animator animator, string paramName)
	{
		if (animator == null || animator.runtimeAnimatorController == null)
		{
			return false;
		}
		AnimatorControllerParameter[] parameters = animator.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].name == paramName)
			{
				return true;
			}
		}
		return false;
	}
}
