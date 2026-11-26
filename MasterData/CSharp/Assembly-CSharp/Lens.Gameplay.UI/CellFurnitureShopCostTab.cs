using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellFurnitureShopCostTab : UIModule
{
	private const string ACTIVE_SELECT = "active_select";

	private const string IMG_COST_ICON = "img_cost_icon";

	private const string TXT_COST = "txt_cost";

	private const string ACTIVE_COST_ICON = "active_cost_icon";

	private const string BTN_CLICK = "btn_click";

	private GameObjectBinderWrapBool m_activeSelect;

	private LImageBinderWrap<string> m_imgCostIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtCost;

	private GameObjectBinderWrapBool m_activeCostIcon;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private FurnitureShopCostData m_data;

	private bool m_isSelected;

	public Action<FurnitureShopCostData> OnTabCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_imgCostIcon = new LImageBinderWrap<string>("img_cost_icon", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_activeCostIcon = new GameObjectBinderWrapBool("active_cost_icon", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
		OnTabCallback = null;
		m_data = null;
	}

	private void OnBtnClick()
	{
		if (OnTabCallback != null && m_data != null)
		{
			OnTabCallback(m_data);
		}
	}

	public void SetSelected(bool isSelected)
	{
		m_isSelected = isSelected;
		RefreshSelected();
	}

	private void RefreshSelected()
	{
		if (bind != null)
		{
			m_activeSelect.Value = m_isSelected;
		}
	}

	public void SetCellData(FurnitureShopCostData data)
	{
		m_data = data;
		Refresh();
	}

	private void Refresh()
	{
		if (bind == null || m_data == null)
		{
			return;
		}
		if (m_data.type == DataConst.PurchaseType.money)
		{
			m_txtCost.Value = $"¥ {m_data.costNum:F2}";
			m_activeCostIcon.Value = false;
			return;
		}
		string value = string.Empty;
		if (m_data.costId > 0)
		{
			string[] icon = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(m_data.costId).icon;
			if (icon != null && icon.Length != 0)
			{
				value = icon[0];
			}
		}
		m_imgCostIcon.Value = value;
		m_txtCost.Value = m_data.costNum.ToString();
		m_activeCostIcon.Value = true;
	}

	public DataConst.PurchaseType GetPurchaseType()
	{
		if (m_data == null)
		{
			return DataConst.PurchaseType.money;
		}
		return m_data.type;
	}
}
