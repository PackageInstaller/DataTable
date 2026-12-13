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

	public void ShowVoucher(BagItem _1)
	{
		m_goVoucher.SetActiveSafely(_1: true);
		m_txtVoucher.SetActiveSafely(_1: true);
		m_goMoney.SetActiveSafely(_1: false);
		m_imgCurrency.SetActiveSafely(_1: false);
		m_txtPriceGrey.SetActiveSafely(_1: false);
		m_txtPrice.SetActiveSafely(_1: false);
		m_exchangeText.SetActiveSafely(_1: false);
		m_gofree.SetActiveSafely(_1: false);
	}

	public void CheckShowVoucher(ConfigDataGiftStoreItemInfo _1)
	{
		m_goVoucher.SetActiveSafely(_1: false);
		m_txtVoucher.SetActiveSafely(_1: false);
		GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == _1.GoodsRegisterId);
	}

	public void ShowBuyPrice(CurrencyType _1, double _1, string _1 = "NTD", bool _1 = false)
	{
		m_txtPrice.SetActiveSafely(_1: false);
		m_txtPriceGrey.SetActiveSafely(_1: false);
		m_gofree.SetActiveSafely(_1: false);
		if (_1 == CurrencyType.CurrencyType_Unknow)
		{
			m_buyBtnState.SetToUIStateExtra("Normal");
			m_txtPrice.SetActiveSafely(_1: true);
			m_goMoney.SetActiveSafely(_1: true);
			m_imgCurrency.SetActiveSafely(_1: false);
			if (_1 - (double)(int)_1 != 0.0)
			{
				Text txtPriceGrey = m_txtPriceGrey;
				string text = (m_txtPrice.text = _1.ToString("0.##"));
				txtPriceGrey.text = text;
			}
			else
			{
				Text txtPriceGrey2 = m_txtPriceGrey;
				string text = (m_txtPrice.text = ((int)_1).ToString());
				txtPriceGrey2.text = text;
				if (((_1 == 0.0) & _1) && m_gofree != null)
				{
					m_gofree.SetActiveSafely(_1: true);
					m_goMoney.SetActiveSafely(_1: false);
					m_txtPrice.SetActiveSafely(_1: false);
				}
			}
		}
		else
		{
			string text4 = BagItemHelper._0024kLB(ItemType.ItemType_Currency, (int)_1);
			if (!string.IsNullOrEmpty(text4))
			{
				m_imgCurrency.sprite = AssetUtility.GetSprite(text4);
			}
			if (_1 <= 0.0 && null != m_gofree)
			{
				m_buyBtnState.SetToUIStateExtra("Normal");
				m_gofree.SetActiveSafely(_1: true);
				m_goMoney.SetActiveSafely(_1: false);
				m_txtPrice.SetActiveSafely(_1: false);
			}
			else
			{
				if (UIUtility.GetCurrencyLeft(_1, (int)_1) < 0)
				{
					m_buyBtnState.SetToUIStateExtra("Grey");
					m_txtPriceGrey.SetActiveSafely(_1: true);
				}
				else
				{
					m_buyBtnState.SetToUIStateExtra("Normal");
					m_txtPrice.SetActiveSafely(_1: true);
				}
				Text txtPriceGrey3 = m_txtPriceGrey;
				string text = (m_txtPrice.text = ((int)_1).ToString());
				txtPriceGrey3.text = text;
				m_goMoney.SetActiveSafely(_1: false);
				m_imgCurrency.SetActiveSafely(_1: true);
			}
		}
		m_goVoucher.SetActiveSafely(_1: false);
		m_txtVoucher.SetActiveSafely(_1: false);
	}
}
