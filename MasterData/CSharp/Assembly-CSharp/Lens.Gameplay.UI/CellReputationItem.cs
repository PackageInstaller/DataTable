using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellReputationItem : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string GO_SINGLE_ICON = "go_singleIcon";

	protected const string IMG_SINGLE_ICON = "img_singleIcon";

	protected const string GO_GROUP_ICON = "go_groupIcon";

	protected const string IMG_GROUP_BG = "img_groupBg";

	protected const string IMG_GROUP_ICON = "img_groupIcon";

	protected const string GO_ITEM_ICON = "go_itemIcon";

	protected const string IMG_ITEM_ICON = "img_itemIcon";

	protected const string IMG_PAGE_BG = "img_pageBg";

	protected const string LIST_RARITY_STAR = "list_rarityStar";

	protected const string COLOR_TYPE = "color_type";

	protected const string IMG_TYPE = "img_type";

	protected const string GO_SELECT = "go_select";

	protected const string GO_IMG_LOCK_ICON = "go_imgLockIcon";

	protected const string ON_CLICK_GAMEPAD = "onClick_gamepad";

	protected const string GO_BTN_GAMEPAD = "go_btnGamepad";

	protected const string ON_CLICK_SELECT = "onClick_select";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goSingleIcon;

	protected LImageBinderWrap<string> m_imgSingleIcon;

	protected GameObjectBinderWrapBool m_goGroupIcon;

	protected LImageBinderWrap<string> m_imgGroupBg;

	protected LImageBinderWrap<string> m_imgGroupIcon;

	protected GameObjectBinderWrapBool m_goItemIcon;

	protected LImageBinderWrap<string> m_imgItemIcon;

	protected LImageBinderWrap<string> m_imgPageBg;

	protected LListBinderModuleWrap<CellIconUnitStar> m_listRarityStar;

	protected LImageBinderWrapColor m_colorType;

	protected LImageBinderWrap<string> m_imgType;

	protected GameObjectBinderWrapBool m_goSelect;

	protected GameObjectBinderWrapBool m_goImgLockIcon;

	protected LButtonBinderWrap<UnityAction> m_onClickGamepad;

	protected GameObjectBinderWrapBool m_goBtnGamepad;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected const string ANI_CELL_HOME_LEVEL_INFO_ITEM = "ani_cellHomeLevelInfoItem";

	protected const string RECT_CELL_HOME_LEVEL_INFO_ITEM = "rect_cellHomeLevelInfoItem";

	protected const string CELL_HOME_LEVEL_INFO_ITEM = "cellHomeLevelInfoItem";

	protected const string RECT_CELL_REPUTATION_ITEM = "rect_cellReputationItem";

	protected Animation m_aniCellHomeLevelInfoItem;

	protected RectTransform m_rectCellHomeLevelInfoItem;

	protected RectTransform m_cellHomeLevelInfoItem;

	protected RectTransform m_rectCellReputationItem;

	private int m_id;

	private int m_type;

	private Action<int, int, Vector3> m_clickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_aniCellHomeLevelInfoItem = bind.GetComponent<Animation>("ani_cellHomeLevelInfoItem");
		m_rectCellHomeLevelInfoItem = bind.GetComponent<RectTransform>("rect_cellHomeLevelInfoItem");
		m_cellHomeLevelInfoItem = bind.GetComponent<RectTransform>("cellHomeLevelInfoItem");
		m_rectCellReputationItem = bind.GetComponent<RectTransform>("rect_cellReputationItem");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goSingleIcon = new GameObjectBinderWrapBool("go_singleIcon", bind);
		m_imgSingleIcon = new LImageBinderWrap<string>("img_singleIcon", bind);
		m_goGroupIcon = new GameObjectBinderWrapBool("go_groupIcon", bind);
		m_imgGroupBg = new LImageBinderWrap<string>("img_groupBg", bind);
		m_imgGroupIcon = new LImageBinderWrap<string>("img_groupIcon", bind);
		m_goItemIcon = new GameObjectBinderWrapBool("go_itemIcon", bind);
		m_imgItemIcon = new LImageBinderWrap<string>("img_itemIcon", bind);
		m_imgPageBg = new LImageBinderWrap<string>("img_pageBg", bind);
		m_listRarityStar = new LListBinderModuleWrap<CellIconUnitStar>("list_rarityStar", bind, this);
		m_colorType = new LImageBinderWrapColor("color_type", bind);
		m_imgType = new LImageBinderWrap<string>("img_type", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_goImgLockIcon = new GameObjectBinderWrapBool("go_imgLockIcon", bind);
		m_onClickGamepad = new LButtonBinderWrap<UnityAction>("onClick_gamepad", bind);
		m_goBtnGamepad = new GameObjectBinderWrapBool("go_btnGamepad", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClick_select", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listRarityStar.Dispose();
	}

	public int GetId()
	{
		return m_id;
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClickSelect;
		m_onClickGamepad.Add = OnClickGamepadBtn;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_clickCallback = null;
	}

	private void OnClickSelect()
	{
		m_goSelect.Value = true;
		if (m_clickCallback != null && m_id > 0)
		{
			m_clickCallback(m_id, m_type, m_rectCellReputationItem.position);
		}
	}

	public void SetData(int id, int type, Action<int, int, Vector3> callback = null)
	{
		m_id = id;
		m_type = type;
		m_clickCallback = callback;
		RefreshCell();
	}

	private void RefreshCell()
	{
		if (bind == null)
		{
			return;
		}
		string text = string.Empty;
		if (m_type == 2)
		{
			TDHomeBuilding data = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetData(m_id);
			m_txtName.Value = data.name.value;
			m_goSingleIcon.Value = true;
			m_goItemIcon.Value = false;
			m_imgSingleIcon.Value = data.GetBuildIcon();
			if (!string.IsNullOrEmpty(data.upgradeCondition))
			{
				text = data.upgradeCondition;
			}
			else
			{
				List<int> datasByReward = TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetDatasByReward(13, m_id);
				if (datasByReward != null && datasByReward.Count > 0)
				{
					text = TDProductsTable.GetUnlockCondition(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(datasByReward.get_Item(0)));
				}
			}
		}
		else if (m_type == 5)
		{
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_id);
			string value = string.Empty;
			if (data2.icon != null && data2.icon.Length != 0)
			{
				value = data2.icon[0];
			}
			int rarity = data2.rarity;
			m_txtName.Value = data2.name.value;
			m_goItemIcon.Value = true;
			m_goSingleIcon.Value = false;
			m_imgItemIcon.Value = value;
			m_imgPageBg.Value = HomeConst.CommonItemRarity2PageBg.get_Item(rarity);
			m_listRarityStar.Count = rarity;
			List<int> datasByReward2 = TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetDatasByReward(3, m_id);
			if (datasByReward2 != null && datasByReward2.Count > 0)
			{
				text = TDProductsTable.GetUnlockCondition(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(datasByReward2.get_Item(0)));
			}
		}
		bool flag = !string.IsNullOrEmpty(text) && WorldAdapter.CheckConditionIsComplete(text, isGroup: true);
		var (value2, _, value3, _) = HomeConst.HomeLevelUnlockModuleRes.get_Item((DataConst.HomeLevelUnlockModuleType)m_type);
		m_goImgLockIcon.Value = !flag;
		m_colorType.Value = value3;
		m_imgType.Value = value2;
	}

	public void SetSelected(bool isSelected)
	{
		if (bind != null)
		{
			m_goSelect.Value = isSelected;
		}
	}

	public void OnClickGamepadBtn()
	{
		if (InputManager.IsEnableGamePad)
		{
			OnClickSelect();
		}
	}

	public void SetGamepadBtnInteractable(bool interactable)
	{
		if (bind != null)
		{
			m_goBtnGamepad.Value = interactable;
		}
	}
}
