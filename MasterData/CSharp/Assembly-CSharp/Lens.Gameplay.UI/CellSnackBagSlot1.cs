using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSnackBagSlot1 : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_NUM = "txt_num";

	private const string TXT_SATIETY = "txt_satiety";

	private const string CONTENT_ANCHOR_POS = "contentAnchorPos";

	private const string COLOR_BG = "color_bg";

	private const string IMG_OUT_LINE_ICON = "img_outLineIcon";

	private const string IS_ON_ITEM = "isOn_item";

	private const string ON_CLICK = "onClick";

	private const string ON_POINTER_ENTER = "onPointerEnter";

	private const string ON_POINTER_EXIT = "onPointerExit";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtSatiety;

	private RectTransformBinderWrapVector2 m_contentAnchorPos;

	private LImageBinderWrapColor m_colorBg;

	private LImageBinderWrap<string> m_imgOutLineIcon;

	private LToggleBinderWrapBool m_isOnItem;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LButtonBinderWrap<UnityAction> m_onPointerEnter;

	private LButtonBinderWrap<UnityAction> m_onPointerExit;

	private const string ANI_CELL_MOUNT_SNACK_BAG_SLOT = "ani_cellMountSnackBagSlot";

	private const string BTN_CELL_SNACK_BAG_SLOT = "btn_CellSnackBagSlot1";

	private Animation m_aniCellMountSnackBagSlot;

	private LButton m_btnCellSnackBagSlot1;

	public bool m_parentDragging;

	public int m_bagType;

	public int m_slotId;

	public int m_roleType;

	public override void BindComponent()
	{
		m_aniCellMountSnackBagSlot = bind.GetComponent<Animation>("ani_cellMountSnackBagSlot");
		m_btnCellSnackBagSlot1 = bind.GetComponent<LButton>("btn_CellSnackBagSlot1");
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_txtSatiety = new LTextMeshProUGUIBinderWrap<string>("txt_satiety", bind);
		m_contentAnchorPos = new RectTransformBinderWrapVector2("contentAnchorPos", bind);
		m_colorBg = new LImageBinderWrapColor("color_bg", bind);
		m_imgOutLineIcon = new LImageBinderWrap<string>("img_outLineIcon", bind);
		m_isOnItem = new LToggleBinderWrapBool("isOn_item", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_onPointerEnter = new LButtonBinderWrap<UnityAction>("onPointerEnter", bind);
		m_onPointerExit = new LButtonBinderWrap<UnityAction>("onPointerExit", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnBtnClick;
		m_onPointerEnter.Add = OnPointerEnter;
		m_onPointerExit.Add = OnPointerExit;
	}

	public void initCell(CellSnackBagSlotParams data)
	{
		m_contentAnchorPos.Value = data.slotPosition;
		m_bagType = data.bagType;
		m_slotId = data.slotId;
		m_roleType = data.roleType;
		bool flag = !AzurWorld.BagMgr.GetIsSnackBagSlotEmpty(m_bagType, m_slotId);
		SnackSlot snackBagSlot = AzurWorld.BagMgr.GetSnackBagSlot(m_bagType, m_slotId);
		m_isOnItem.Value = flag;
		if (flag && snackBagSlot != null)
		{
			uint itemId = snackBagSlot.itemId;
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)itemId);
			string value = data2.icon[0];
			m_imgIcon.Value = value;
			m_imgOutLineIcon.Value = value;
			int itemNum = (int)snackBagSlot.itemNum;
			m_txtNum.Value = itemNum.ToString();
			TDFood data3 = TDBaseTable<TDFoodTable, TDFood, int>.GetData((int)itemId, showErrorTips: false);
			string colorCircle = TDBaseTable<TDRarityTable, TDRarity, int>.GetData(data2.rarity).colorCircle;
			int satietyScore = data3.satietyScore;
			string key = $"+{satietyScore}";
			m_txtSatiety.Value = GameUtil.FillColor(key, colorCircle);
		}
	}

	public void OnBtnClick()
	{
	}

	public void OnPointerEnter()
	{
		if (AppConfigManager.IsPcPlatformForUI && m_parentDragging)
		{
			setSelect(select: true);
		}
	}

	public void OnPointerExit()
	{
		if (AppConfigManager.IsPcPlatformForUI && m_parentDragging)
		{
			setSelect(select: false);
		}
	}

	public GameObject getRaycastGo()
	{
		return m_btnCellSnackBagSlot1.gameObject;
	}

	public void refreshCell(int itemId, int itemNum)
	{
		int num = itemNum;
		SnackSlot snackBagSlot = AzurWorld.BagMgr.GetSnackBagSlot(m_bagType, m_slotId);
		if (snackBagSlot != null && snackBagSlot.itemId == itemId)
		{
			num = (int)snackBagSlot.itemNum + itemNum;
		}
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		m_isOnItem.Value = true;
		string value = data.icon[0];
		m_imgIcon.Value = value;
		m_imgOutLineIcon.Value = value;
		m_txtNum.Value = num.ToString();
		TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId, showErrorTips: false);
		string colorCircle = TDBaseTable<TDRarityTable, TDRarity, int>.GetData(data.rarity).colorCircle;
		int satietyScore = data2.satietyScore;
		string key = $"+{satietyScore}";
		m_txtSatiety.Value = GameUtil.FillColor(key, colorCircle);
	}

	public void setSelect(bool select)
	{
		Color value = (select ? new Color(1f, 1f, 1f, 1f) : new Color(0.9333333f, 13f / 15f, 201f / 255f, 1f));
		m_colorBg.Value = value;
	}

	public void setParentDragging(bool dragging)
	{
		m_parentDragging = dragging;
	}

	public void playFX(string name)
	{
		if (m_aniCellMountSnackBagSlot != null)
		{
			m_aniCellMountSnackBagSlot.Stop();
			m_aniCellMountSnackBagSlot.Play(name);
		}
	}
}
