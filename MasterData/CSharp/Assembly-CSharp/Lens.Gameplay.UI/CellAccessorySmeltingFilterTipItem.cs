using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAccessorySmeltingFilterTipItem : UIModule
{
	protected const string TXT_NAME_OFF = "txt_nameOff";

	protected const string IMG_ICON_OFF = "img_iconOff";

	protected const string GO_IS_ON = "go_isOn";

	protected const string GO_IS_OFF = "go_isOff";

	protected const string IMG_ICON_ON = "img_icon_on";

	protected const string TXT_NAME_ON = "txt_nameOn";

	protected const string BTN_ON_CLICK = "btn_onClick";

	protected const string GO_ICON_ROOT_OFF = "go_IconRoot_off";

	protected const string GO_ITEM_ROOT_OFF = "go_ItemRoot_off";

	protected const string GO_ICON_ROOT_ON = "go_IconRoot_on";

	protected const string GO_ITEM_ROOT_ON = "go_ItemRoot_on";

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameOff;

	protected LImageBinderWrap<string> m_imgIconOff;

	protected GameObjectBinderWrapBool m_goIsOn;

	protected GameObjectBinderWrapBool m_goIsOff;

	protected LImageBinderWrap<string> m_imgIconOn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	protected LButtonBinderWrap<UnityAction> m_btnOnClick;

	protected GameObjectBinderWrapBool m_goIconRootOff;

	protected GameObjectBinderWrapBool m_goItemRootOff;

	protected GameObjectBinderWrapBool m_goIconRootOn;

	protected GameObjectBinderWrapBool m_goItemRootOn;

	private Action _onClick;

	private ModuleAccessorySmeltingSortFilter.FilterElementData _data;

	private bool _isOn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtNameOff = new LTextMeshProUGUIBinderWrap<string>("txt_nameOff", bind);
		m_imgIconOff = new LImageBinderWrap<string>("img_iconOff", bind);
		m_goIsOn = new GameObjectBinderWrapBool("go_isOn", bind);
		m_goIsOff = new GameObjectBinderWrapBool("go_isOff", bind);
		m_imgIconOn = new LImageBinderWrap<string>("img_icon_on", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txt_nameOn", bind);
		m_btnOnClick = new LButtonBinderWrap<UnityAction>("btn_onClick", bind);
		m_goIconRootOff = new GameObjectBinderWrapBool("go_IconRoot_off", bind);
		m_goItemRootOff = new GameObjectBinderWrapBool("go_ItemRoot_off", bind);
		m_goIconRootOn = new GameObjectBinderWrapBool("go_IconRoot_on", bind);
		m_goItemRootOn = new GameObjectBinderWrapBool("go_ItemRoot_on", bind);
	}

	public override void Created()
	{
		m_btnOnClick.Add = OnClick;
	}

	public void SetData(ModuleAccessorySmeltingSortFilter.FilterElementData data, Action onClick)
	{
		_onClick = onClick;
		_data = data;
		m_txtNameOff.Value = data.Name;
		m_txtNameOn.Value = data.Name;
		m_imgIconOff.Value = data.Icon;
		m_imgIconOn.Value = data.Icon;
		m_goIconRootOff.Value = !data.ShowIcon;
		m_goItemRootOff.Value = data.ShowIcon;
		m_goIconRootOn.Value = !data.ShowIcon;
		m_goItemRootOn.Value = data.ShowIcon;
		_isOn = data.IsOn;
		RefreshView();
	}

	private void RefreshView()
	{
		m_goIsOff.Value = !_isOn;
		m_goIsOn.Value = _isOn;
	}

	private void OnClick()
	{
		_isOn = !_isOn;
		_data.IsOn = _isOn;
		RefreshView();
		_onClick?.Invoke();
	}
}
