using System;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua;

namespace Lens.Gameplay.UI;

public class CellInteractItem : UIModule
{
	protected const string COLOR_TXT = "color_txt";

	protected const string GO_MOUSE_ACTIVE = "go_mouse_active";

	protected const string ACTIVE_TOGGLE = "active_toggle";

	protected const string TXT_CONTENT_SEL = "txt_content_sel";

	protected const string TXT_CONTENT_UN_SEL = "txt_content_unSel";

	protected const string IMG_ICON_UNSEL = "img_icon_unsel";

	protected const string GO_PC_ACTIVE = "go_pc_active";

	protected const string GO_KEY_ACTIVE = "go_key_active";

	protected const string ON_POINT_ENTER = "on_point_enter";

	protected const string ON_POINT_LEAVE = "on_point_leave";

	protected const string ON_CLICK = "on_click";

	protected const string COLOR_TXT_UNSEL = "color_txt_unsel";

	protected const string COLOR_LINE_UNSEL = "color_line_unsel";

	protected const string ICON_ALPHA = "icon_alpha";

	protected const string ICON_UNSEL_ALPHA = "icon_unsel_alpha";

	protected const string IMG_ICON = "img_icon";

	protected const string MODULE_PRESS_KEY = "module_pressKey";

	protected const string ACTIVE_PRESS_TXT = "active_PressTxt";

	protected const string ACTIVE_PRESS_SEL = "active_PressSel";

	protected const string ALPHA_LONG_PRESS = "alpha_long_press";

	protected const string ON_BUTTON_UP = "On_ButtonUp";

	protected const string ON_BUTTON_DOWN = "On_ButtonDown";

	protected const string GO_DPAD_ACTIVE = "go_dpad_active";

	protected const string IMG_DPAD = "img_dpad";

	protected const string ON_LONG_PRESS = "on_LongPress";

	protected LTextMeshProUGUIBinderWrapColor m_colorTxt;

	protected GameObjectBinderWrapBool m_goMouseActive;

	protected LToggleBinderWrapBool m_activeToggle;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContentSel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtContentUnSel;

	protected LImageBinderWrap<string> m_imgIconUnsel;

	protected GameObjectBinderWrapBool m_goPcActive;

	protected GameObjectBinderWrapBool m_goKeyActive;

	protected LButtonBinderWrap<UnityAction> m_onPointEnter;

	protected LButtonBinderWrap<UnityAction> m_onPointLeave;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LTextMeshProUGUIBinderWrapColor m_colorTxtUnsel;

	protected LImageBinderWrapColor m_colorLineUnsel;

	protected CanvasGroupBinderWrapFloat m_iconAlpha;

	protected CanvasGroupBinderWrapFloat m_iconUnselAlpha;

	protected LImageBinderWrap<string> m_imgIcon;

	protected UIBindingBinderWrap<CellLongPressKey> m_modulePressKey;

	protected GameObjectBinderWrapBool m_activePressTxt;

	protected GameObjectBinderWrapBool m_activePressSel;

	protected CanvasGroupBinderWrapFloat m_alphaLongPress;

	protected LButtonBinderWrap<UnityAction> m_onButtonUp;

	protected LButtonBinderWrap<UnityAction> m_onButtonDown;

	protected GameObjectBinderWrapBool m_goDpadActive;

	protected LImageBinderWrap<string> m_imgDpad;

	protected LButtonBinderWrap<UnityAction> m_onLongPress;

	protected const string ANIMATOR = "animator";

	protected const string LINE_STATE_CTRL = "lineStateCtrl";

	protected const string KEY_ROOT = "KeyRoot";

	protected const string REDDOT_GIFT = "reddotGift";

	protected const string DARKEN = "darken";

	protected const string REDDOT_NORMAL = "reddotNormal";

	protected Animator m_animator;

	protected LStatusCtrl m_lineStateCtrl;

	protected RectTransform m_keyRoot;

	protected RectTransform m_reddotGift;

	protected UIDarkenSafeHelper m_darken;

	protected RectTransform m_reddotNormal;

	private const int SHORT_TEXT_MAX_LEN = 15;

	private const int LONG_TEXT_WRAP_LEN = 15;

	private const int LONG_TEXT_MAX_LEN = 30;

	private InteractItemData m_data;

	private LImage m_iconImage;

	private LImage m_iconUnselImage;

	private CanvasGroup m_cellCanvasGroup;

	private Action m_onIconLoaded;

	private string m_iconPath;

	private int m_pendingIconCount;

	private bool m_iconsReady;

	private bool m_cellHidden;

	private bool m_bShort;

	private int m_type;

	private int m_index;

	private int m_totalCount;

	private bool m_bSel;

	public string m_ReddotKey;

	private const string DIVIDER_NODE_NAME = "DividingLine";

	private RectTransform m_dividerLine;

	private LayoutElement m_cellLayout;

	private const string ANIM_BOOL_SELECTED = "Selected";

	private const string ANIM_TRIGGER_PRESSED = "Pressed";

	public bool IsIconReady
	{
		get
		{
			if (m_iconsReady && status != EUIStatus.Hide)
			{
				return status != EUIStatus.Closed;
			}
			return false;
		}
	}

	private bool HasAnimator
	{
		get
		{
			if (m_animator != null && m_animator.isActiveAndEnabled)
			{
				return m_animator.runtimeAnimatorController != null;
			}
			return false;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_animator = bind.GetComponent<Animator>("animator");
		m_lineStateCtrl = bind.GetComponent<LStatusCtrl>("lineStateCtrl");
		m_keyRoot = bind.GetComponent<RectTransform>("KeyRoot");
		m_reddotGift = bind.GetComponent<RectTransform>("reddotGift");
		m_darken = bind.GetComponent<UIDarkenSafeHelper>("darken");
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_colorTxt = new LTextMeshProUGUIBinderWrapColor("color_txt", bind);
		m_goMouseActive = new GameObjectBinderWrapBool("go_mouse_active", bind);
		m_activeToggle = new LToggleBinderWrapBool("active_toggle", bind);
		m_txtContentSel = new LTextMeshProUGUIBinderWrap<string>("txt_content_sel", bind);
		m_txtContentUnSel = new LTextMeshProUGUIBinderWrap<string>("txt_content_unSel", bind);
		m_imgIconUnsel = new LImageBinderWrap<string>("img_icon_unsel", bind);
		m_goPcActive = new GameObjectBinderWrapBool("go_pc_active", bind);
		m_goKeyActive = new GameObjectBinderWrapBool("go_key_active", bind);
		m_onPointEnter = new LButtonBinderWrap<UnityAction>("on_point_enter", bind);
		m_onPointLeave = new LButtonBinderWrap<UnityAction>("on_point_leave", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_colorTxtUnsel = new LTextMeshProUGUIBinderWrapColor("color_txt_unsel", bind);
		m_colorLineUnsel = new LImageBinderWrapColor("color_line_unsel", bind);
		m_iconAlpha = new CanvasGroupBinderWrapFloat("icon_alpha", bind);
		m_iconUnselAlpha = new CanvasGroupBinderWrapFloat("icon_unsel_alpha", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_modulePressKey = new UIBindingBinderWrap<CellLongPressKey>("module_pressKey", bind, this);
		m_activePressTxt = new GameObjectBinderWrapBool("active_PressTxt", bind);
		m_activePressSel = new GameObjectBinderWrapBool("active_PressSel", bind);
		m_alphaLongPress = new CanvasGroupBinderWrapFloat("alpha_long_press", bind);
		m_onButtonUp = new LButtonBinderWrap<UnityAction>("On_ButtonUp", bind);
		m_onButtonDown = new LButtonBinderWrap<UnityAction>("On_ButtonDown", bind);
		m_goDpadActive = new GameObjectBinderWrapBool("go_dpad_active", bind);
		m_imgDpad = new LImageBinderWrap<string>("img_dpad", bind);
		m_onLongPress = new LButtonBinderWrap<UnityAction>("on_LongPress", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_modulePressKey.Dispose();
	}

	private void InitializeIconLoading()
	{
		m_iconImage = (LImage)m_imgIcon.bindData.obj;
		m_iconUnselImage = (LImage)m_imgIconUnsel.bindData.obj;
		m_cellCanvasGroup = gameObject.GetComponent<CanvasGroup>();
		m_onIconLoaded = OnIconLoaded;
		SetCellVisible(visible: false);
	}

	private void RefreshIcons(string iconPath)
	{
		if (string.Equals(m_iconPath, iconPath, StringComparison.Ordinal) && (m_pendingIconCount > 0 || m_iconsReady))
		{
			return;
		}
		m_iconPath = iconPath;
		m_iconsReady = false;
		m_pendingIconCount = 0;
		SetCellVisible(visible: false);
		if (!string.IsNullOrEmpty(iconPath))
		{
			m_pendingIconCount = 2;
			if (m_iconImage.IsLoading || m_iconImage.sprite == null)
			{
				m_iconImage.ClearLoadSpriteData();
			}
			if (m_iconUnselImage.IsLoading || m_iconUnselImage.sprite == null)
			{
				m_iconUnselImage.ClearLoadSpriteData();
			}
			m_iconImage.LoadSprite(iconPath, isAtlas: true, ELImageLoadType.ForceAsync, m_onIconLoaded);
			m_iconUnselImage.LoadSprite(iconPath, isAtlas: true, ELImageLoadType.ForceAsync, m_onIconLoaded);
		}
	}

	private void OnIconLoaded()
	{
		if (m_pendingIconCount > 0 && --m_pendingIconCount <= 0)
		{
			m_iconsReady = m_iconImage.sprite != null && m_iconUnselImage.sprite != null;
			SetCellVisible(IsIconReady);
		}
	}

	private void SetCellVisible(bool visible)
	{
		if (!Application.isPlaying)
		{
			visible = true;
		}
		if (!(m_cellCanvasGroup == null) && m_cellHidden != !visible)
		{
			m_cellHidden = !visible;
			if (m_animator != null)
			{
				m_animator.enabled = visible;
			}
			m_cellCanvasGroup.alpha = (visible ? 1f : 0f);
			m_cellCanvasGroup.interactable = visible;
			m_cellCanvasGroup.blocksRaycasts = visible;
			if (visible && IsIconReady)
			{
				PlaySelAnim(m_bSel);
			}
		}
	}

	private static string ClampInteractText(string text, bool bShort)
	{
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		if (bShort)
		{
			if (text.Length <= 15)
			{
				return text;
			}
			return text.Substring(0, 15) + "...";
		}
		bool flag = text.Length > 30;
		if (flag)
		{
			text = text.Substring(0, 30);
		}
		if (text.Length > 15)
		{
			text = text.Substring(0, 15) + "\n" + text.Substring(15);
		}
		if (flag)
		{
			text += "...";
		}
		return text;
	}

	private static void FreeInteractArgs(InteractEventArgs param, int versionBefore)
	{
		if (param != null && param.version == versionBefore && param.objIndex != 0)
		{
			ClassManager.Free(param);
		}
	}

	private bool IsLongPressType()
	{
		if (m_data != null && m_data.bPress)
		{
			return m_data.CanClick;
		}
		return false;
	}

	private void RefreshDivider(bool show)
	{
		ApplyDividerSpacing(show);
		if (m_dividerLine == null)
		{
			Transform transform = gameObject.transform.Find("DividingLine");
			if (transform != null)
			{
				m_dividerLine = transform as RectTransform;
			}
		}
		if (m_dividerLine == null)
		{
			if (!show)
			{
				return;
			}
			m_dividerLine = CreateDividerLine();
		}
		m_dividerLine.anchorMin = new Vector2(0.15f, 0f);
		m_dividerLine.anchorMax = new Vector2(0.85f, 0f);
		m_dividerLine.pivot = new Vector2(0.5f, 0.5f);
		m_dividerLine.sizeDelta = new Vector2(0f, 2f);
		m_dividerLine.anchoredPosition = new Vector2(0f, 1f);
		m_dividerLine.gameObject.SetActive(show);
	}

	private void ApplyDividerSpacing(bool show)
	{
		if (m_cellLayout == null && !gameObject.TryGetComponent<LayoutElement>(out m_cellLayout))
		{
			m_cellLayout = gameObject.AddComponent<LayoutElement>();
		}
		float num = (show ? 86f : 54f);
		m_cellLayout.minHeight = num;
		m_cellLayout.preferredHeight = num;
	}

	private RectTransform CreateDividerLine()
	{
		GameObject gameObject = new GameObject("DividingLine", typeof(RectTransform), typeof(Image));
		gameObject.transform.SetParent(base.gameObject.transform, worldPositionStays: false);
		Image component = gameObject.GetComponent<Image>();
		component.color = InteractUIDataConst.dividerLineColor;
		component.raycastTarget = false;
		return gameObject.GetComponent<RectTransform>();
	}

	public override void Created()
	{
		m_onPointEnter.Add = OnButtonEnter;
		m_onPointLeave.Add = OnButtonLeave;
		m_goPcActive.Value = ShouldBeActive();
		m_activeToggle.Value = ShouldBeActive();
		InitializeIconLoading();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void Destroy()
	{
		m_pendingIconCount = 0;
		m_iconsReady = false;
		base.Destroy();
		m_iconImage = null;
		m_iconUnselImage = null;
	}

	public override void OnShow()
	{
		base.OnShow();
		SetCellVisible(IsIconReady);
	}

	public override void OnHide()
	{
		base.OnHide();
		SetCellVisible(visible: false);
	}

	public override void OnClose()
	{
		m_pendingIconCount = 0;
		m_iconsReady = false;
		SetCellVisible(visible: false);
		base.OnClose();
		StopLongPressVisual(completed: false);
		UnbindPressHandlers();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public void RefreshUI(bool bShort, int type, int index, int totalCount, InteractItemData data, bool bSel)
	{
		m_bShort = bShort;
		m_type = type;
		m_index = index;
		m_totalCount = totalCount;
		m_data = data;
		string text = ((data != null) ? data.txt_content : string.Empty);
		text = ClampInteractText(text, bShort);
		m_txtContentSel.Value = text;
		m_txtContentUnSel.Value = text;
		string iconPath;
		if (data.bLock)
		{
			iconPath = "Assets/Arts/UI/Icon/Interact/tex_common_icon_lock02.png";
			m_iconAlpha.Value = InteractUIDataConst.lockColor.a;
			m_iconUnselAlpha.Value = InteractUIDataConst.lockColor.a;
			m_colorTxt.Value = InteractUIDataConst.lockColor;
			m_lineStateCtrl.ChangeStatus(1);
			m_colorTxtUnsel.Value = InteractUIDataConst.lockColor;
			m_colorLineUnsel.Value = InteractUIDataConst.lockColor;
		}
		else if (data.bSpecial)
		{
			iconPath = "Assets/Arts/UI/Icon/Interact/tex_common_icon_key.png";
			m_iconAlpha.Value = InteractUIDataConst.normalColor.a;
			m_iconUnselAlpha.Value = InteractUIDataConst.normalColor.a;
			m_colorTxt.Value = InteractUIDataConst.specialColor;
			m_lineStateCtrl.ChangeStatus(2);
			m_colorTxtUnsel.Value = InteractUIDataConst.specialColor;
			m_colorLineUnsel.Value = InteractUIDataConst.specialColor;
		}
		else if (data.isGray)
		{
			iconPath = data.icon?.Replace(".png", "02.png");
			m_iconAlpha.Value = InteractUIDataConst.lockColor.a;
			m_iconUnselAlpha.Value = InteractUIDataConst.lockColor.a;
			m_colorTxt.Value = InteractUIDataConst.lockColor;
			m_lineStateCtrl.ChangeStatus(3);
			m_colorTxtUnsel.Value = InteractUIDataConst.lockColor;
			m_colorLineUnsel.Value = InteractUIDataConst.lockColor;
		}
		else
		{
			iconPath = data.icon;
			m_iconAlpha.Value = InteractUIDataConst.normalColor.a;
			m_iconUnselAlpha.Value = InteractUIDataConst.normalColor.a;
			m_colorTxt.Value = InteractUIDataConst.normalColor;
			m_lineStateCtrl.ChangeStatus(0);
			m_colorTxtUnsel.Value = InteractUIDataConst.normalColor;
			m_colorLineUnsel.Value = InteractUIDataConst.normalColor;
		}
		RefreshSelectState(bSel);
		refreshRedDot(data);
		m_activePressTxt.Value = data.bPress;
		m_modulePressKey.Value?.RefreshPlatform(ShouldBeActive());
		RefreshPressBinders();
		ResetLongPressVisual();
		RefreshDivider(data.showDividingLineAfter);
		if (Application.isPlaying)
		{
			RefreshShortcut();
		}
		RefreshIcons(iconPath);
	}

	public void SetDraken(float value)
	{
		m_darken.SetGray(value);
	}

	public void refreshRedDot(InteractItemData data)
	{
		if (data.noReddot)
		{
			m_reddotGift.gameObject.SetActive(value: false);
			m_reddotNormal.gameObject.SetActive(value: false);
		}
		else if (m_type != 5)
		{
			m_reddotGift.gameObject.SetActive(value: false);
		}
		else
		{
			m_reddotNormal.gameObject.SetActive(value: false);
			AzurWorld.RedDotMgr.BindRedDotRenderer(data.reddotKey, m_reddotGift.gameObject);
		}
	}

	public void setRedDot(bool bShow)
	{
		if (m_type == 5)
		{
			m_reddotGift.gameObject.SetActive(bShow);
		}
		else
		{
			m_reddotNormal.gameObject.SetActive(bShow);
		}
	}

	public bool CheckRedDotNew(RedDotNode node)
	{
		return false;
	}

	public void RefreshSelectState(bool bSelected)
	{
		m_bSel = bSelected;
		(m_onClick.bindData.obj as LButton)?.SetNavigateHighlighted(bSelected);
		if (ShouldBeActive())
		{
			m_activeToggle.Value = bSelected;
			m_alphaLongPress.Value = (bSelected ? 1f : 0.6f);
			switch (m_type)
			{
			case 1:
				m_goPcActive.Value = bSelected;
				m_goMouseActive.Value = bSelected && m_totalCount != 1;
				m_goKeyActive.Value = bSelected;
				break;
			case 2:
				m_goPcActive.Value = bSelected;
				m_goMouseActive.Value = bSelected && m_totalCount != 1;
				m_goKeyActive.Value = bSelected;
				break;
			case 3:
				m_goPcActive.Value = bSelected;
				m_goMouseActive.Value = bSelected && m_totalCount != 1;
				m_goKeyActive.Value = false;
				break;
			case 4:
				m_goPcActive.Value = bSelected;
				m_goMouseActive.Value = bSelected && m_totalCount != 1;
				m_goKeyActive.Value = bSelected;
				break;
			case 5:
				m_goPcActive.Value = bSelected;
				m_goMouseActive.Value = bSelected && m_totalCount != 1;
				m_goKeyActive.Value = bSelected;
				break;
			}
			if (InputManager.IsEnableGamePad)
			{
				string key;
				if (m_index != 0)
				{
					key = ((m_index != m_totalCount - 1) ? "D-Pad/UpDown" : "D-Pad/Up");
				}
				else
				{
					key = "D-Pad/Down";
				}
				m_imgDpad.Value = InputManager.GetKeyImagePath(key);
				m_goDpadActive.Value = m_goMouseActive.Value;
				m_goMouseActive.Value = false;
			}
			else
			{
				m_goDpadActive.Value = false;
			}
		}
		else
		{
			m_activeToggle.Value = true;
			ApplyMobileLongPressKeyVisible();
		}
	}

	private void ApplyMobileLongPressKeyVisible()
	{
		if (!ShouldBeActive())
		{
			bool value = IsLongPressType() && UsesInteractKey();
			m_goPcActive.Value = value;
			m_goKeyActive.Value = value;
			m_goMouseActive.Value = false;
			m_goDpadActive.Value = false;
		}
	}

	private bool UsesInteractKey()
	{
		int type = m_type;
		if ((uint)(type - 1) <= 1u || (uint)(type - 4) <= 1u)
		{
			return true;
		}
		return false;
	}

	public void RefreshShortcut()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_modulePressKey.Value?.ClearShortKey();
		if (!(m_keyRoot == null))
		{
			LuaTable shortCutManager = LuaShitManager.ShortCutManager;
			int type = m_type;
			shortCutManager.DoAction("addShortKeyFlag", (object)this, (type == 2 || type == 5) ? "Common_InteractConfirm" : "Interact", 5, m_keyRoot, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		if (ShouldBeActive())
		{
			m_goPcActive.Value = m_bSel;
			m_goMouseActive.Value = m_bSel && m_totalCount != 1 && !InputManager.IsEnableGamePad;
			m_goDpadActive.Value = m_bSel && m_totalCount != 1 && InputManager.IsEnableGamePad;
			if (UsesInteractKey())
			{
				m_goKeyActive.Value = m_bSel;
			}
		}
		else
		{
			ApplyMobileLongPressKeyVisible();
		}
		m_modulePressKey.Value?.RefreshPlatform(ShouldBeActive());
		if (Application.isPlaying)
		{
			RefreshShortcut();
		}
	}

	public void OnButtonEnter()
	{
		InteractEventArgs e = ClassManager.Get<InteractEventArgs>();
		e.index = m_index;
		int version = e.version;
		Emit(EInteractButtonEvent.PointEnter, (BaseModuleEventArgs)e);
		FreeInteractArgs(e, version);
	}

	public void OnButtonLeave()
	{
		InteractEventArgs e = ClassManager.Get<InteractEventArgs>();
		e.index = m_index;
		int version = e.version;
		Emit(EInteractButtonEvent.PointLeave, (BaseModuleEventArgs)e);
		FreeInteractArgs(e, version);
	}

	private LButton GetInteractButton()
	{
		return m_onClick.bindData.obj as LButton;
	}

	private void UnbindPressHandlers()
	{
		m_onClick.Remove = OnButtonClick;
		m_onButtonDown.Remove = OnButtonDown;
		m_onButtonUp.Remove = OnButtonUp;
	}

	private void RefreshPressBinders()
	{
		UnbindPressHandlers();
		if (IsLongPressType())
		{
			m_onButtonDown.Add = OnButtonDown;
			m_onButtonUp.Add = OnButtonUp;
		}
		else if (m_data != null)
		{
			m_onClick.Add = OnButtonClick;
		}
	}

	public void OnButtonClick()
	{
		if (m_data != null && !IsLongPressType())
		{
			InteractEventArgs e = ClassManager.Get<InteractEventArgs>();
			e.index = m_index;
			int version = e.version;
			Emit(EInteractButtonEvent.Click, (BaseModuleEventArgs)e);
			FreeInteractArgs(e, version);
		}
	}

	public void OnButtonDown()
	{
		if (IsLongPressType())
		{
			OnButtonLongPress();
		}
	}

	public void OnButtonUp()
	{
		if (IsLongPressType())
		{
			InteractEventArgs e = ClassManager.Get<InteractEventArgs>();
			e.index = m_index;
			int version = e.version;
			Emit(EInteractButtonEvent.ButtonUp, (BaseModuleEventArgs)e);
			FreeInteractArgs(e, version);
		}
	}

	public void OnButtonLongPress()
	{
		if (IsLongPressType())
		{
			InteractEventArgs e = ClassManager.Get<InteractEventArgs>();
			e.index = m_index;
			int version = e.version;
			Emit(EInteractButtonEvent.ButtonDown, (BaseModuleEventArgs)e);
			FreeInteractArgs(e, version);
		}
	}

	public void BeginLongPressVisual()
	{
		if (IsLongPressType())
		{
			m_activePressSel.Value = true;
			SetLongPressPercent(0f);
			if (HasAnimator)
			{
				m_animator.SetTrigger("Pressed");
			}
		}
	}

	public void StopLongPressVisual(bool completed)
	{
		if (completed)
		{
			SetLongPressPercent(1f);
		}
		else
		{
			ResetLongPressVisual();
		}
		if (HasAnimator)
		{
			m_animator.SetBool("Selected", m_bSel);
		}
	}

	public void SetLongPressPercent(float percent)
	{
		m_modulePressKey.Value?.SetPressPercent(Mathf.Clamp01(percent));
	}

	public void ResetLongPressVisual()
	{
		SetLongPressPercent(0f);
		m_activePressSel.Value = false;
	}

	public void PlaySelAnim(bool bSel)
	{
		if (HasAnimator)
		{
			m_animator.SetBool("Selected", bSel);
		}
	}

	private bool ShouldBeActive()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				return InputManager.IsEnableGamePad;
			}
			return false;
		}
		return true;
	}

	public void PlayOutAnim(bool bOut)
	{
		if (m_animator != null && !m_bShort)
		{
			m_animator.SetBool("Out", bOut);
		}
	}
}
