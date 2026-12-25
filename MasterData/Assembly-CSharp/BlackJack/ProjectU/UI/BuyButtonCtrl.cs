using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuyButtonCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buyBtnState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCurrency;

	[AutoBind("./VoucherImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goVoucher;

	[AutoBind("./SymbolText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goMoney;

	[AutoBind("./TextGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPriceGrey;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPrice;

	[AutoBind("./TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtVoucher;

	[AutoBind("./FreeGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_gofree;

	[AutoBind("./ExchangeText", AutoBindAttribute.InitState.Inactive, true)]
	public Text m_exchangeText;

	public void ShowVoucher(BagItem p1)
	{
		m_goVoucher.SetActiveSafely(p2: true);
		m_txtVoucher.SetActiveSafely(p2: true);
		m_goMoney.SetActiveSafely(p2: false);
		m_imgCurrency.SetActiveSafely(p2: false);
		m_txtPriceGrey.SetActiveSafely(p2: false);
		m_txtPrice.SetActiveSafely(p2: false);
		m_exchangeText.SetActiveSafely(p2: false);
		m_gofree.SetActiveSafely(p2: false);
	}

	public void CheckShowVoucher(ConfigDataGiftStoreItemInfo p1)
	{
		m_goVoucher.SetActiveSafely(p2: false);
		m_txtVoucher.SetActiveSafely(p2: false);
		GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == p1.GoodsRegisterId);
	}

	public void ShowBuyPrice(CurrencyType p1, double p2, string p3 = "NTD", bool p4 = false)
	{
		m_txtPrice.SetActiveSafely(p2: false);
		m_txtPriceGrey.SetActiveSafely(p2: false);
		m_gofree.SetActiveSafely(p2: false);
		if (p1 == CurrencyType.CurrencyType_Unknow)
		{
			m_buyBtnState.SetToUIStateExtra("Normal");
			m_txtPrice.SetActiveSafely(p2: true);
			m_goMoney.SetActiveSafely(p2: true);
			m_imgCurrency.SetActiveSafely(p2: false);
			if (p2 - (double)(int)p2 != 0.0)
			{
				Text txtPriceGrey = m_txtPriceGrey;
				string text = (m_txtPrice.text = p2.ToString("0.##"));
				txtPriceGrey.text = text;
			}
			else
			{
				Text txtPriceGrey2 = m_txtPriceGrey;
				string text = (m_txtPrice.text = ((int)p2).ToString());
				txtPriceGrey2.text = text;
				if (((p2 == 0.0) & p4) && m_gofree != null)
				{
					m_gofree.SetActiveSafely(p2: true);
					m_goMoney.SetActiveSafely(p2: false);
					m_txtPrice.SetActiveSafely(p2: false);
				}
			}
		}
		else
		{
			string text4 = BagItemHelper._0024SmB(ItemType.ItemType_Currency, (int)p1);
			if (!string.IsNullOrEmpty(text4))
			{
				m_imgCurrency.sprite = AssetUtility.GetSprite(text4);
			}
			if (p2 <= 0.0 && null != m_gofree)
			{
				m_buyBtnState.SetToUIStateExtra("Normal");
				m_gofree.SetActiveSafely(p2: true);
				m_goMoney.SetActiveSafely(p2: false);
				m_txtPrice.SetActiveSafely(p2: false);
			}
			else
			{
				if (UIUtility.GetCurrencyLeft(p1, (int)p2) < 0)
				{
					m_buyBtnState.SetToUIStateExtra("Grey");
					m_txtPriceGrey.SetActiveSafely(p2: true);
				}
				else
				{
					m_buyBtnState.SetToUIStateExtra("Normal");
					m_txtPrice.SetActiveSafely(p2: true);
				}
				Text txtPriceGrey3 = m_txtPriceGrey;
				string text = (m_txtPrice.text = ((int)p2).ToString());
				txtPriceGrey3.text = text;
				m_goMoney.SetActiveSafely(p2: false);
				m_imgCurrency.SetActiveSafely(p2: true);
			}
		}
		m_goVoucher.SetActiveSafely(p2: false);
		m_txtVoucher.SetActiveSafely(p2: false);
	}
}
