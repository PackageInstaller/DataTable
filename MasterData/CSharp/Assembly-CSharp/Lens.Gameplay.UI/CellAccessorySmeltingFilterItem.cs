using System;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellAccessorySmeltingFilterItem : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string IMG_ICON_ElEMENT = "img_icon_element";

	protected const string TXT_NAME = "txt_name";

	protected const string COLOR_NAME = "color_name";

	protected const string GO_ON_SELECT = "go_onSelect";

	protected const string GO_ICON1 = "go_icon1";

	protected const string GO_NAME = "go_name";

	protected const string BTN_CLICK = "btn_click";

	protected const string GO_ICON2 = "go_icon2";

	protected LImageBinderWrap<string> m_imgIcon;

	protected LImageBinderWrap<string> m_imgIconElement;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrapColor m_txtColor;

	protected GameObjectBinderWrapBool m_goOnSelect;

	protected GameObjectBinderWrapBool m_goIcon1;

	protected GameObjectBinderWrapBool m_goName;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected GameObjectBinderWrapBool m_goIcon2;

	private ModuleAccessorySmeltingSortFilter.FilterElementData _data;

	private Action _onClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgIconElement = new LImageBinderWrap<string>("img_icon_element", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtColor = new LTextMeshProUGUIBinderWrapColor("color_name", bind);
		m_goOnSelect = new GameObjectBinderWrapBool("go_onSelect", bind);
		m_goIcon1 = new GameObjectBinderWrapBool("go_icon1", bind);
		m_goName = new GameObjectBinderWrapBool("go_name", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_goIcon2 = new GameObjectBinderWrapBool("go_icon2", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnClick;
	}

	public void SetData(ModuleAccessorySmeltingSortFilter.FilterElementData data, Action onClick)
	{
		_data = data;
		_onClick = onClick;
		RefreshView();
	}

	public void RefreshView()
	{
		if (_data.isElementType)
		{
			m_txtName.Value = _data.Name;
			m_imgIconElement.Value = _data.Icon;
			m_goIcon1.Value = false;
			m_goIcon2.Value = true;
		}
		else if (_data.isProfession)
		{
			m_imgIcon.Value = _data.Icon;
			m_txtName.Value = _data.Name;
			m_goIcon1.Value = true;
			m_goIcon2.Value = false;
		}
		else
		{
			m_txtName.Value = _data.Name;
			m_goIcon1.Value = false;
			m_goIcon2.Value = false;
		}
		ColorUtility.TryParseHtmlString(_data.IsOn ? "#4F525D" : "#FFFFFF", out var color);
		m_txtColor.Value = color;
		m_goOnSelect.Value = _data.IsOn;
		m_goName.Value = _data.ShowName;
	}

	private void OnClick()
	{
		_data.IsOn = !_data.IsOn;
		m_goOnSelect.Value = _data.IsOn;
		ColorUtility.TryParseHtmlString("#4F525D", out var color);
		ColorUtility.TryParseHtmlString("#FFFFFF", out var color2);
		m_txtColor.Value = (_data.IsOn ? color : color2);
		_onClick?.Invoke();
	}
}
