using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleCostBtn : UIModule
{
	private const string TXT_NAME = "txt_name";

	private const string IMG_ICON = "img_icon";

	private const string TXT_COST = "txt_cost";

	private const string ACTIVE_COST = "active_cost";

	private const string BTN_CLICK = "btn_click";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtCost;

	private GameObjectBinderWrapBool m_activeCost;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private Action m_btnOnClick;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtCost = new LTextMeshProUGUIBinderWrap<string>("txt_cost", bind);
		m_activeCost = new GameObjectBinderWrapBool("active_cost", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = BtnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClick.Remove = BtnClick;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void BtnClick()
	{
		m_btnOnClick?.Invoke();
	}

	public void RefreshCostBtn(int id, int num, Action callBack = null, bool isInsufficient = false)
	{
		m_btnOnClick = callBack;
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(id);
		m_imgIcon.Value = data.icon[0];
		if (isInsufficient)
		{
			m_txtCost.Value = GameUtil.FillColor(num.ToString(), "#FFA6A6");
		}
		else
		{
			m_txtCost.Value = num.ToString();
		}
	}
}
