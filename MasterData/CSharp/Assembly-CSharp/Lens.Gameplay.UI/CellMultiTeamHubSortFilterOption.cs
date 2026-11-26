using System;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMultiTeamHubSortFilterOption : UIModule
{
	private const string COLOR_ICON = "color_icon";

	private const string TXT_NAME = "txt_name";

	private const string GO_ACTIVE = "go_active";

	private const string GO_SORT_INDEX = "go_sortIndex";

	private const string TXT_SORT_INDEX = "txt_sortIndex";

	private const string ON_CLICK_SELECT = "onClick_select";

	private const string GO_ICON_OFF = "go_icon_off";

	private const string GO_ICON_ON = "go_icon_on";

	private const string IMG_ITEM_OFF = "img_item_off";

	private const string GO_ITEM_OFF = "go_item_off";

	private const string IMG_ITEM_ON = "img_item_on";

	private const string GO_ITEM_ON = "go_item_on";

	private const string TXT_NAME_ON = "txt_name_on";

	private const string SINGLE_OFF = "singleOff";

	private const string SINGLE_ON = "singleOn";

	private const string MULTI_OFF = "multiOff";

	private const string MULTI_ON = "multiOn";

	private LImageBinderWrapColor m_colorIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private GameObjectBinderWrapBool m_goActive;

	private GameObjectBinderWrapBool m_goSortIndex;

	private LTextMeshProUGUIBinderWrap<string> m_txtSortIndex;

	private LButtonBinderWrap<UnityAction> m_onClickSelect;

	private GameObjectBinderWrapBool m_goIconOff;

	private GameObjectBinderWrapBool m_goIconOn;

	private LImageBinderWrap<string> m_imgItemOff;

	private GameObjectBinderWrapBool m_goItemOff;

	private LImageBinderWrap<string> m_imgItemOn;

	private GameObjectBinderWrapBool m_goItemOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private GameObjectBinderWrapBool m_singleOff;

	private GameObjectBinderWrapBool m_singleOn;

	private GameObjectBinderWrapBool m_multiOff;

	private GameObjectBinderWrapBool m_multiOn;

	private static Color ActiveColor = new Color(1f, 1f, 1f, 1f);

	private static Color NormalColor = new Color(0f, 0f, 0f, 0.3f);

	private Action<int, bool> m_clickHandler;

	private string m_name = "";

	private int m_id;

	private bool isSelected;

	public override void BindComponent()
	{
		base.BindComponent();
		m_colorIcon = new LImageBinderWrapColor("color_icon", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goActive = new GameObjectBinderWrapBool("go_active", bind);
		m_goSortIndex = new GameObjectBinderWrapBool("go_sortIndex", bind);
		m_txtSortIndex = new LTextMeshProUGUIBinderWrap<string>("txt_sortIndex", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_goIconOff = new GameObjectBinderWrapBool("go_icon_off", bind);
		m_goIconOn = new GameObjectBinderWrapBool("go_icon_on", bind);
		m_imgItemOff = new LImageBinderWrap<string>("img_item_off", bind);
		m_goItemOff = new GameObjectBinderWrapBool("go_item_off", bind);
		m_imgItemOn = new LImageBinderWrap<string>("img_item_on", bind);
		m_goItemOn = new GameObjectBinderWrapBool("go_item_on", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txt_name_on", bind);
		m_singleOff = new GameObjectBinderWrapBool("singleOff", bind);
		m_singleOn = new GameObjectBinderWrapBool("singleOn", bind);
		m_multiOff = new GameObjectBinderWrapBool("multiOff", bind);
		m_multiOn = new GameObjectBinderWrapBool("multiOn", bind);
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClick;
	}

	public void RefreshInfo(int id, string name, string imgPath = null, Action<int, bool> handler = null)
	{
		m_name = name;
		m_id = id;
		m_clickHandler = handler;
		bool flag = imgPath != null && imgPath.Length > 0;
		m_goItemOff.Value = flag;
		m_goItemOn.Value = flag;
		m_goIconOff.Value = !flag;
		m_goIconOn.Value = !flag;
		if (flag)
		{
			m_imgItemOff.Value = imgPath;
			m_imgItemOn.Value = imgPath;
		}
	}

	public void OnClick()
	{
		isSelected = !isSelected;
		SetActive(isSelected);
		m_clickHandler?.Invoke(m_id, isSelected);
	}

	public void SetActive(bool isActive)
	{
		isSelected = isActive;
		m_goActive.Value = isActive;
		string text = (isActive ? "#ffffff" : "#4f525d");
		m_txtName.Value = "<color=" + text + ">" + m_name + "</color>";
		m_txtNameOn.Value = "<color=" + text + ">" + m_name + "</color>";
		m_colorIcon.Value = (isActive ? ActiveColor : NormalColor);
	}

	public void SetSortIndex(bool isActive, int index)
	{
		m_goSortIndex.Value = isActive;
		m_txtSortIndex.Value = index.ToString();
	}

	public void SetActiveSingleOrMultiOn(bool isActive)
	{
		m_singleOff.Value = isActive;
		m_singleOn.Value = isActive;
		m_multiOff.Value = !isActive;
		m_multiOn.Value = !isActive;
	}
}
