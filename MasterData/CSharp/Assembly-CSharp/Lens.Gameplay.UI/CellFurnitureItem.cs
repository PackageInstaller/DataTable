using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellFurnitureItem : UIModule
{
	private const string TXT_FAV_NUM = "txt_favNum";

	private const string GO_FAVOR = "go_favor";

	private const string TXT_NAME = "txt_name";

	private const string IMG_ICON = "img_icon";

	private const string IMG_INTERAT = "img_interat";

	private const string TXT_INTERACT = "txt_interact";

	private const string GO_HAS_GIVED = "go_hasGived";

	private const string GO_SEL = "go_sel";

	private const string GO_LOCK = "go_lock";

	private const string IMG_QUALITY = "img_quality";

	private const string CLICK_ITEM = "click_item";

	private const string LONG_PRESS_ITEM = "longPress_item";

	private LTextMeshProUGUIBinderWrap<string> m_txtFavNum;

	private GameObjectBinderWrapBool m_goFavor;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LImageBinderWrap<string> m_imgIcon;

	private LImageBinderWrap<string> m_imgInterat;

	private LTextMeshProUGUIBinderWrap<string> m_txtInteract;

	private GameObjectBinderWrapBool m_goHasGived;

	private GameObjectBinderWrapBool m_goSel;

	private GameObjectBinderWrapBool m_goLock;

	private LImageBinderWrap<string> m_imgQuality;

	private LButtonBinderWrap<UnityAction> m_clickItem;

	private LButtonBinderWrap<UnityAction> m_longPressItem;

	private const string REDDOT_NORMAL = "reddotNormal";

	private const string DARKEN_SAFE = "darkenSafe";

	private RectTransform m_reddotNormal;

	private UIDarkenSafeHelper m_darkenSafe;

	private int m_itemId;

	private int m_itemType;

	private int m_index;

	private Action<int> m_clickCallBack;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormal = bind.GetComponent<RectTransform>("reddotNormal");
		m_darkenSafe = bind.GetComponent<UIDarkenSafeHelper>("darkenSafe");
		m_txtFavNum = new LTextMeshProUGUIBinderWrap<string>("txt_favNum", bind);
		m_goFavor = new GameObjectBinderWrapBool("go_favor", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_imgInterat = new LImageBinderWrap<string>("img_interat", bind);
		m_txtInteract = new LTextMeshProUGUIBinderWrap<string>("txt_interact", bind);
		m_goHasGived = new GameObjectBinderWrapBool("go_hasGived", bind);
		m_goSel = new GameObjectBinderWrapBool("go_sel", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_imgQuality = new LImageBinderWrap<string>("img_quality", bind);
		m_clickItem = new LButtonBinderWrap<UnityAction>("click_item", bind);
		m_longPressItem = new LButtonBinderWrap<UnityAction>("longPress_item", bind);
	}

	public override void Created()
	{
		m_clickItem.Add = ClickItem;
		m_longPressItem.Add = LongPressItem;
	}

	public void Refresh(CellFurnitureItemParam data, int index)
	{
		if (data == null)
		{
			return;
		}
		m_itemId = data.itemId;
		m_itemType = data.itemType;
		m_index = index;
		m_clickCallBack = data.clickCallBack;
		m_goSel.Value = false;
		TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_itemId);
		string text = string.Empty;
		if (data2.id != 0)
		{
			_ = data2.rarity;
			if (data2.icon != null && data2.icon.Length != 0)
			{
				text = data2.icon[0];
			}
		}
		m_imgIcon.Value = text ?? string.Empty;
		m_imgQuality.Value = data.qualityIcon;
		m_txtName.Value = data.name ?? string.Empty;
		TDHomeDormFurniture data3 = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(m_itemId);
		int num = ((data3.id != 0) ? data3.value : 0);
		int interactUI = ((data3.id != 0) ? data3.type : 0);
		m_goFavor.Value = true;
		m_txtFavNum.Value = "+" + num;
		SetInteractUI(interactUI);
		switch (data.furnitureState)
		{
		case 2:
			m_darkenSafe.SetGray(0f);
			m_goLock.Value = false;
			m_goHasGived.Value = false;
			break;
		case 0:
			m_darkenSafe.SetGray(0f);
			m_goLock.Value = false;
			m_goHasGived.Value = true;
			break;
		default:
			m_darkenSafe.SetGray(0.33f);
			m_goLock.Value = true;
			m_goHasGived.Value = false;
			break;
		}
		AzurWorld.RedDotMgr.BindRedDotRenderer(data.reddotKey, m_reddotNormal.gameObject);
	}

	private void SetInteractUI(int interact)
	{
		switch (interact)
		{
		case 0:
			m_txtInteract.Value = TDWordsTable.GetValue("ui_homefurniture_shop_type_03");
			m_imgInterat.Value = "HomeFurnitureShop/tex_home_furniture_shop_icon_exchange_03.png";
			break;
		case 1:
			m_txtInteract.Value = TDWordsTable.GetValue("ui_homefurniture_shop_type_02");
			m_imgInterat.Value = "HomeFurnitureShop/tex_home_furniture_shop_icon_exchange_02.png";
			break;
		case 2:
			m_txtInteract.Value = TDWordsTable.GetValue("ui_homefurniture_shop_type_01");
			m_imgInterat.Value = "HomeFurnitureShop/tex_home_furniture_shop_icon_exchange_01.png";
			break;
		default:
			m_txtInteract.Value = string.Empty;
			m_imgInterat.Value = string.Empty;
			break;
		}
	}

	public void setSel(bool bSel)
	{
		m_goSel.Value = bSel;
	}

	public void ClickItem()
	{
		m_clickCallBack(m_index);
	}

	public void LongPressItem()
	{
		LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_itemType, m_itemId);
	}
}
