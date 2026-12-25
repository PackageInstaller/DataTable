using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RotaryTableTicketExchangeItemController : UIControllerBase
{
	public Action<ExchangeStoreItem> EventOnExchange;

	private ExchangeStoreItem m_data;

	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Money", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_exchangeBtn;

	[AutoBind("./Money/CoinIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moneyIcon;

	[AutoBind("./Money/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_costTxt;

	[AutoBind("./SurplusGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_remainObj;

	[AutoBind("./SurplusGroup/SurplusValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remainTxt;

	[AutoBind("./Mask", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_soldOutObj;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy;

	public ExchangeStoreItem Data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_exchangeBtn", OnExchangeBtnClick);
		m_itemCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy, p2: false, p3: false);
	}

	public void UpdateView(ExchangeStoreItem p1, int p2)
	{
		m_data = p1;
		if (p1 == null)
		{
			return;
		}
		ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = p1._0024NHb();
		if (configDataExchangeStoreItemInfo == null)
		{
			return;
		}
		m_nameTxt.text = configDataExchangeStoreItemInfo.Name;
		m_itemCtrl.SetItemInfo(configDataExchangeStoreItemInfo.ItemInfo);
		if (configDataExchangeStoreItemInfo.NeedItems.Count > 0)
		{
			m_costTxt.text = configDataExchangeStoreItemInfo.NeedItems.get_Item(0).Count.ToString();
			m_moneyIcon.sprite = AssetUtility.GetSprite(BagItemHelper._0024SmB(configDataExchangeStoreItemInfo.NeedItems.get_Item(0).ItemType, configDataExchangeStoreItemInfo.NeedItems.get_Item(0).ItemId));
		}
		else
		{
			m_costTxt.text = string.Empty;
			m_moneyIcon.sprite = null;
		}
		if (p1._0024PHb() > 0)
		{
			if (p1._0024pHb() >= p1._0024PHb())
			{
				m_remainObj.SetActiveSafely(p2: false);
				m_soldOutObj.SetActiveSafely(p2: true);
				return;
			}
			m_remainObj.SetActiveSafely(p2: true);
			m_soldOutObj.SetActiveSafely(p2: false);
			int num = p1._0024PHb() - p1._0024pHb();
			m_remainTxt.text = num.ToString();
		}
		else
		{
			m_remainObj.SetActiveSafely(p2: false);
			m_soldOutObj.SetActiveSafely(p2: false);
		}
	}

	private void OnExchangeBtnClick(UIControllerBase p1)
	{
		if (EventOnExchange != null)
		{
			EventOnExchange(m_data);
		}
	}
}
