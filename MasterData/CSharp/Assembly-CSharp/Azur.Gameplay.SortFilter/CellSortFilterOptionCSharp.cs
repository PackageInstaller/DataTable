using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.SortFilter;

public class CellSortFilterOptionCSharp : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string GO_ACTIVE = "go_active";

	protected const string GO_SORT_INDEX = "go_sortIndex";

	protected const string TXT_SORT_INDEX = "txt_sortIndex";

	protected const string GO_ICON_OFF = "go_icon_off";

	protected const string GO_ICON_ON = "go_icon_on";

	protected const string IMG_ITEM_OFF = "img_item_off";

	protected const string GO_ITEM_OFF = "go_item_off";

	protected const string IMG_ITEM_ON = "img_item_on";

	protected const string GO_ITEM_ON = "go_item_on";

	protected const string TXT_NAME_ON = "txt_name_on";

	protected const string SINGLE_OFF = "singleOff";

	protected const string SINGLE_ON = "singleOn";

	protected const string MULTI_OFF = "multiOff";

	protected const string MULTI_ON = "multiOn";

	protected const string IMG_SORT_ON = "img_sort_on";

	protected const string IMG_SORT_OFF = "img_sort_off";

	protected const string ON_CLICK_SELECT = "onClick_select";

	protected const string COLOR_ICON = "color_icon";

	protected const string COLOR_ITEM_OFF = "color_item_off";

	protected const string COLOR_SORT_OFF = "color_sort_off";

	protected const string ACTIVE_ITEM_IMG_ON = "active_item_img_on";

	protected const string ACTIVE_ITEM_IMG_OFF = "active_item_img_off";

	protected const string ACTIVE_SORT_IMG_ON = "active_sort_img_on";

	protected const string ACTIVE_SORT_IMG_OFF = "active_sort_img_off";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goActive;

	protected GameObjectBinderWrapBool m_goSortIndex;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSortIndex;

	protected GameObjectBinderWrapBool m_goIconOff;

	protected GameObjectBinderWrapBool m_goIconOn;

	protected LImageBinderWrap<string> m_imgItemOff;

	protected GameObjectBinderWrapBool m_goItemOff;

	protected LImageBinderWrap<string> m_imgItemOn;

	protected GameObjectBinderWrapBool m_goItemOn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	protected GameObjectBinderWrapBool m_singleOff;

	protected GameObjectBinderWrapBool m_singleOn;

	protected GameObjectBinderWrapBool m_multiOff;

	protected GameObjectBinderWrapBool m_multiOn;

	protected LImageBinderWrap<string> m_imgSortOn;

	protected LImageBinderWrap<string> m_imgSortOff;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected LImageBinderWrapColor m_colorIcon;

	protected LImageBinderWrapColor m_colorItemOff;

	protected LImageBinderWrapColor m_colorSortOff;

	protected GameObjectBinderWrapBool m_activeItemImgOn;

	protected GameObjectBinderWrapBool m_activeItemImgOff;

	protected GameObjectBinderWrapBool m_activeSortImgOn;

	protected GameObjectBinderWrapBool m_activeSortImgOff;

	private int m_OptionId;

	private bool m_IsActive;

	private bool m_IsSort;

	private bool m_HasIcon;

	private Action<int> m_ClickCallback;

	private static readonly Color ActiveColor = new Color(1f, 1f, 1f, 1f);

	private static readonly Color NormalColor = new Color(0f, 0f, 0f, 0.3f);

	private static readonly Color[] UnSelectColorEnum = new Color[2]
	{
		new Color(1f, 1f, 1f, 1f),
		new Color(0.3f, 0.3f, 0.32f, 1f)
	};

	private string m_Name;

	private int m_MaskType;

	private bool m_UseSortImg;

	private bool m_IsIndependent;

	private int m_GroupId;

	private Action m_IndependentCallback;

	public int OptionId => m_OptionId;

	public bool IsActive => m_IsActive;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goActive = new GameObjectBinderWrapBool("go_active", bind);
		m_goSortIndex = new GameObjectBinderWrapBool("go_sortIndex", bind);
		m_txtSortIndex = new LTextMeshProUGUIBinderWrap<string>("txt_sortIndex", bind);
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
		m_imgSortOn = new LImageBinderWrap<string>("img_sort_on", bind);
		m_imgSortOff = new LImageBinderWrap<string>("img_sort_off", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
		m_colorIcon = new LImageBinderWrapColor("color_icon", bind);
		m_colorItemOff = new LImageBinderWrapColor("color_item_off", bind);
		m_colorSortOff = new LImageBinderWrapColor("color_sort_off", bind);
		m_activeItemImgOn = new GameObjectBinderWrapBool("active_item_img_on", bind);
		m_activeItemImgOff = new GameObjectBinderWrapBool("active_item_img_off", bind);
		m_activeSortImgOn = new GameObjectBinderWrapBool("active_sort_img_on", bind);
		m_activeSortImgOff = new GameObjectBinderWrapBool("active_sort_img_off", bind);
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClick;
	}

	public void SetData(int optionId, string name, bool isSort, string iconPath, Action<int> clickCallback, int maskType = 0)
	{
		m_OptionId = optionId;
		m_IsSort = isSort;
		m_ClickCallback = clickCallback;
		m_HasIcon = !string.IsNullOrEmpty(iconPath);
		m_Name = name;
		m_MaskType = maskType;
		m_UseSortImg = isSort;
		m_txtName.Value = name;
		m_txtNameOn.Value = name;
		int num = ((maskType >= 0 && maskType < UnSelectColorEnum.Length) ? maskType : 0);
		m_colorItemOff.Value = UnSelectColorEnum[num];
		m_colorSortOff.Value = UnSelectColorEnum[num];
		UpdateIcon(iconPath);
	}

	public void SetOptionActive(bool active)
	{
		m_IsActive = active;
		m_goActive.Value = active;
		string colorKey = (active ? "#ffffff" : "#4f525d");
		m_txtName.Value = GameUtil.FillColor(m_Name, colorKey);
		m_txtNameOn.Value = GameUtil.FillColor(m_Name, colorKey);
		m_colorIcon.Value = (active ? ActiveColor : NormalColor);
	}

	public void ResetSortDefault()
	{
		m_singleOff.Value = false;
		m_singleOn.Value = false;
		m_multiOff.Value = true;
		m_multiOn.Value = false;
		m_goSortIndex.Value = false;
	}

	public void SetSortIndex(bool active, int index)
	{
		m_goSortIndex.Value = active;
		if (active)
		{
			m_txtSortIndex.Value = index.ToString();
		}
	}

	public void SetActiveSingleOrMultiOn(bool bIsSingle)
	{
		m_singleOff.Value = bIsSingle;
		m_singleOn.Value = bIsSingle;
		m_multiOff.Value = !bIsSingle;
		m_multiOn.Value = !bIsSingle;
	}

	private void UpdateIcon(string iconPath)
	{
		bool flag = !string.IsNullOrEmpty(iconPath);
		m_goIconOn.Value = !flag;
		m_goIconOff.Value = !flag;
		m_goItemOff.Value = flag;
		m_goItemOn.Value = flag;
		if (flag)
		{
			m_activeItemImgOn.Value = !m_UseSortImg;
			m_activeItemImgOff.Value = !m_UseSortImg;
			m_activeSortImgOn.Value = m_UseSortImg;
			m_activeSortImgOff.Value = m_UseSortImg;
			if (m_UseSortImg)
			{
				m_imgSortOn.Value = iconPath;
				m_imgSortOff.Value = iconPath;
			}
			else
			{
				m_imgItemOff.Value = iconPath;
				m_imgItemOn.Value = iconPath;
			}
		}
	}

	private void OnClick()
	{
		m_ClickCallback?.Invoke(m_OptionId);
		if (!m_IsIndependent)
		{
			return;
		}
		if (m_GroupId != 0)
		{
			m_IndependentCallback?.Invoke();
			if (!m_IsActive)
			{
				SetOptionActive(active: true);
			}
		}
		else
		{
			SetOptionActive(!m_IsActive);
		}
	}

	public void SetSettingMode(string name, Action callback, int groupId)
	{
		m_Name = name;
		m_IndependentCallback = callback;
		m_GroupId = groupId;
		m_IsIndependent = true;
		SetActiveSingleOrMultiOn(bIsSingle: true);
		SetSortIndex(active: false, 0);
	}

	public bool GetIsOn()
	{
		return m_IsActive;
	}
}
