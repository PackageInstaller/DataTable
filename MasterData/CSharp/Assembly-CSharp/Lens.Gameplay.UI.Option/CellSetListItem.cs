using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Option;

public class CellSetListItem : UIModule
{
	protected const string ON_CLICK = "onClick";

	protected const string TEXT_W = "textW";

	protected const string TEXT_G = "textG";

	protected const string W_OBJ = "wObj";

	protected const string G_OBJ = "gObj";

	protected const string LINE = "line";

	protected const string ACTIVE_GAMEPAD_SELECTED_IMG = "active_gamepadSelectedImg";

	protected const string ON_SELECTED_CHOICE_BTN = "onSelected_choiceBtn";

	protected const string ON_DESELECTED_CHOICE_BTN = "onDeselected_choiceBtn";

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LTextMeshProUGUIBinderWrap<string> m_textW;

	protected LTextMeshProUGUIBinderWrap<string> m_textG;

	protected GameObjectBinderWrapBool m_wObj;

	protected GameObjectBinderWrapBool m_gObj;

	protected GameObjectBinderWrapBool m_line;

	protected GameObjectBinderWrapBool m_activeGamepadSelectedImg;

	protected LButtonBinderWrap<UnityAction> m_onSelectedChoiceBtn;

	protected LButtonBinderWrap<UnityAction> m_onDeselectedChoiceBtn;

	private SettingUIOption data;

	private Action<int> onClick;

	private bool m_isSelected;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_textW = new LTextMeshProUGUIBinderWrap<string>("textW", bind);
		m_textG = new LTextMeshProUGUIBinderWrap<string>("textG", bind);
		m_wObj = new GameObjectBinderWrapBool("wObj", bind);
		m_gObj = new GameObjectBinderWrapBool("gObj", bind);
		m_line = new GameObjectBinderWrapBool("line", bind);
		m_activeGamepadSelectedImg = new GameObjectBinderWrapBool("active_gamepadSelectedImg", bind);
		m_onSelectedChoiceBtn = new LButtonBinderWrap<UnityAction>("onSelected_choiceBtn", bind);
		m_onDeselectedChoiceBtn = new LButtonBinderWrap<UnityAction>("onDeselected_choiceBtn", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
		m_onSelectedChoiceBtn.Add = OnSelected;
		m_onDeselectedChoiceBtn.Add = OnDeselected;
		m_activeGamepadSelectedImg.Value = false;
	}

	public override void OnShow()
	{
		base.OnShow();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnHide()
	{
		base.OnHide();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public void InitData(SettingUIOption option, int curIndex, Action<int> clickCallback, bool isLast = false)
	{
		data = option;
		string value = ((option.lang != null) ? option.lang.value : option.name);
		m_textW.Value = value;
		m_textG.Value = value;
		onClick = clickCallback;
		m_line.Value = !isLast;
		SetSelect(curIndex);
	}

	public void SetSelect(int cur)
	{
		bool flag = cur == data.index;
		m_wObj.Value = flag;
		m_gObj.Value = !flag;
	}

	private void OnClick()
	{
		onClick?.Invoke(data.index);
	}

	private void OnSelected()
	{
		m_activeGamepadSelectedImg.Value = InputManager.IsEnableGamePad;
		m_isSelected = true;
	}

	private void OnDeselected()
	{
		m_activeGamepadSelectedImg.Value = false;
		m_isSelected = false;
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		m_activeGamepadSelectedImg.Value = InputManager.IsEnableGamePad && m_isSelected;
	}
}
