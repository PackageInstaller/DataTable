using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSatietyItem : UIModule
{
	private const string ACTIVE_ITEM_ICON = "active_itemIcon";

	private const string ACTIVE_EMPTY = "active_empty";

	private const string IMG_ITEM_ICON = "itemIcon";

	private const string IMG_ICON_FILTER = "img_iconFilter";

	private const string TXT_SATIETY = "satiety";

	private const string TXT_ITEM_NUM = "itemNum";

	private const string COLOR_QULAITY = "qulaityColor";

	private const string BTN_CLICK_ITEM = "btn_click_item";

	private const string BTN_CLICK_REMOVE = "btn_click_remove";

	private GameObjectBinderWrapBool m_activeItemIcon;

	private GameObjectBinderWrapBool m_activeEmpty;

	private LImageBinderWrap<string> m_imgItemIcon;

	private LImageBinderWrap<string> m_imgIconFilter;

	private LTextMeshProUGUIBinderWrap<string> m_txtSatiety;

	private LTextMeshProUGUIBinderWrap<string> m_txtItemNum;

	private LImageBinderWrapColor m_imgQulaityColor;

	private LButtonBinderWrap<UnityAction> m_onBtnClickItem;

	private LButtonBinderWrap<UnityAction> m_onBtnClickRemove;

	private const string ANIM = "anim";

	private const string CELL_RECT = "cellRect";

	private Animation m_anim;

	private RectTransform m_cellRect;

	public Action<CellSatietyItemParams> OnClickCallback;

	public Action<CellSatietyItemParams> OnRemoveCallback;

	private CellSatietyItemParams m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeItemIcon = new GameObjectBinderWrapBool("active_itemIcon", bind);
		m_activeEmpty = new GameObjectBinderWrapBool("active_empty", bind);
		m_imgItemIcon = new LImageBinderWrap<string>("itemIcon", bind);
		m_imgIconFilter = new LImageBinderWrap<string>("img_iconFilter", bind);
		m_txtSatiety = new LTextMeshProUGUIBinderWrap<string>("satiety", bind);
		m_txtItemNum = new LTextMeshProUGUIBinderWrap<string>("itemNum", bind);
		m_imgQulaityColor = new LImageBinderWrapColor("qulaityColor", bind);
		m_onBtnClickItem = new LButtonBinderWrap<UnityAction>("btn_click_item", bind);
		m_onBtnClickRemove = new LButtonBinderWrap<UnityAction>("btn_click_remove", bind);
		m_anim = bind.GetComponent<Animation>("anim");
		m_cellRect = bind.GetComponent<RectTransform>("cellRect");
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_onBtnClickItem.Add = OnBtnItemClick;
		m_onBtnClickRemove.Add = OnBtnRemoveClick;
	}

	private void OnBtnItemClick()
	{
		if (m_data != null && OnClickCallback != null)
		{
			OnClickCallback(m_data);
		}
	}

	private void OnBtnRemoveClick()
	{
		if (m_data != null && OnRemoveCallback != null)
		{
			OnRemoveCallback(m_data);
		}
	}

	public void SetDataContent(CellSatietyItemParams data)
	{
		m_data = data;
		if (m_data == null || m_data.isEmpty)
		{
			RefreshEmpty();
		}
		else
		{
			RefreshContent();
		}
	}

	protected void RefreshEmpty()
	{
		m_activeEmpty.Value = true;
		m_activeItemIcon.Value = false;
	}

	protected void RefreshContent()
	{
		m_activeEmpty.Value = false;
		m_activeItemIcon.Value = true;
		int itemId = m_data.itemId;
		TDFood data = TDBaseTable<TDFoodTable, TDFood, int>.GetData(itemId);
		TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(itemId);
		string colorCircle = TDBaseTable<TDRarityTable, TDRarity, int>.GetData(data2.rarity).colorCircle;
		string value = string.Empty;
		if (data2.icon != null && data2.icon.Length != 0)
		{
			value = data2.icon[0];
		}
		string value2 = string.Empty;
		if (data2.filterIcon != null && data2.filterIcon.Length != 0)
		{
			value2 = data2.filterIcon[0];
		}
		m_txtItemNum.Value = m_data.itemNum.ToString();
		int satietyScore = data.satietyScore;
		int foodExtraValue = (int)StoreManager.GetStore<HomeStore>().satietyModule.GetFoodExtraValue(m_data.buildGuid, (uint)itemId);
		satietyScore += ((foodExtraValue > 0 && m_data.itemNum > 0) ? (foodExtraValue / m_data.itemNum) : 0);
		m_txtSatiety.Value = $"+{satietyScore}";
		m_imgIconFilter.Value = value2;
		m_imgItemIcon.Value = value;
		if (ColorUtility.TryParseHtmlString(colorCircle, out var color))
		{
			m_imgQulaityColor.Value = color;
		}
		if (m_data.isPlayAnim)
		{
			m_anim.Stop();
			m_anim.Play("anim_cellsatietyitem_open");
		}
	}

	public RectTransform GetCellRect()
	{
		return m_cellRect;
	}
}
