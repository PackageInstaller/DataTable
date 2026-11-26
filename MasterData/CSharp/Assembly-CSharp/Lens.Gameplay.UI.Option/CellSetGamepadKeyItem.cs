using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Option;

public class CellSetGamepadKeyItem : UIModule
{
	protected const string ACTIVE_KEY1 = "active_key1";

	protected const string IMG_KEY1 = "img_key1";

	protected const string TXT_KEY1 = "txt_key1";

	protected const string ACTIVE_KEY2 = "active_key2";

	protected const string IMG_KEY2 = "img_key2";

	protected const string TXT_KEY2 = "txt_key2";

	protected const string ACTIVE_GAMEPAD_SELECTED_IMG = "active_gamepadSelectedImg";

	protected const string ON_CLICK = "onClick";

	protected const string ON_SELECTED = "onSelected";

	protected const string ON_DESELECTED = "onDeselected";

	protected const string ACTIVE_LINE = "active_line";

	protected GameObjectBinderWrapBool m_activeKey1;

	protected LImageBinderWrap<string> m_imgKey1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtKey1;

	protected GameObjectBinderWrapBool m_activeKey2;

	protected LImageBinderWrap<string> m_imgKey2;

	protected LTextMeshProUGUIBinderWrap<string> m_txtKey2;

	protected GameObjectBinderWrapBool m_activeGamepadSelectedImg;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LButtonBinderWrap<UnityAction> m_onSelected;

	protected LButtonBinderWrap<UnityAction> m_onDeselected;

	protected GameObjectBinderWrapBool m_activeLine;

	private SettingUIOption m_option;

	private bool m_isSelected;

	private string m_keyName;

	private int m_curIndex;

	private Action<int> m_onClickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeKey1 = new GameObjectBinderWrapBool("active_key1", bind);
		m_imgKey1 = new LImageBinderWrap<string>("img_key1", bind);
		m_txtKey1 = new LTextMeshProUGUIBinderWrap<string>("txt_key1", bind);
		m_activeKey2 = new GameObjectBinderWrapBool("active_key2", bind);
		m_imgKey2 = new LImageBinderWrap<string>("img_key2", bind);
		m_txtKey2 = new LTextMeshProUGUIBinderWrap<string>("txt_key2", bind);
		m_activeGamepadSelectedImg = new GameObjectBinderWrapBool("active_gamepadSelectedImg", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_onSelected = new LButtonBinderWrap<UnityAction>("onSelected", bind);
		m_onDeselected = new LButtonBinderWrap<UnityAction>("onDeselected", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
		m_onSelected.Add = OnSelected;
		m_onDeselected.Add = OnDeselected;
		m_activeGamepadSelectedImg.Value = false;
		m_activeKey1.Value = false;
		m_activeKey2.Value = false;
		m_txtKey1.Value = null;
		m_txtKey2.Value = null;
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

	public void InitData(SettingUIOption option, int curIndex, Action<int> clickCallback, bool isLast = false, bool setImg = true)
	{
		m_option = option;
		m_onClickCallback = (Action<int>)Delegate.Remove(m_onClickCallback, clickCallback);
		m_onClickCallback = (Action<int>)Delegate.Combine(m_onClickCallback, clickCallback);
		m_activeLine.Value = !isLast;
		m_curIndex = curIndex;
		if (setImg)
		{
			string name = option.name;
			SetSingleKeyImg(name);
		}
	}

	public void ClearData(Action<int> clickCallback)
	{
		m_onClickCallback = (Action<int>)Delegate.Remove(m_onClickCallback, clickCallback);
	}

	public void SetSingleKeyImg(string keyName)
	{
		m_keyName = keyName;
		m_activeKey1.Value = true;
		m_imgKey1.Value = InputManager.GetKeyImagePath(keyName);
	}

	public void SetDoubleKeyImg(string keyName1, string text1, string keyName2, string text2)
	{
		m_activeKey1.Value = true;
		m_imgKey1.Value = InputManager.GetKeyImagePath(keyName1);
		m_txtKey1.Value = text1;
		m_activeKey2.Value = true;
		m_imgKey2.Value = InputManager.GetKeyImagePath(keyName2);
		m_txtKey2.Value = text2;
	}

	private void OnClick()
	{
		m_onClickCallback?.Invoke(m_option.index);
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
