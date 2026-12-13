using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ExchangeBuyButtonCtrl : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buyBtnState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgCurrency;

	[AutoBind("./VoucherImage", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_goVoucher;

	[AutoBind("./SymbolText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goMoney;

	[AutoBind("./TextGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPriceGrey;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPrice;

	[AutoBind("./TextGroup", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_txtVoucher;

	[AutoBind("./ExchangeText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_exchangeText;

	public void ShowBuyState(bool _1)
	{
		m_buyBtnState.SetToUIStateExtra(_1 ? "Normal" : "Grey", true);
		m_goVoucher.SetActiveSafely(_1: false);
		m_txtVoucher.SetActiveSafely(_1: false);
		m_goMoney.SetActiveSafely(_1: false);
		m_imgCurrency.SetActiveSafely(_1: false);
		m_exchangeText.SetActiveSafely(_1: false);
		m_txtPriceGrey.SetActiveSafely(!_1);
		m_txtPrice.SetActiveSafely(_1);
		m_txtPrice.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ExchangeStoreTip2);
		m_txtPriceGrey.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_ExchangeStoreTip2);
	}

	public void ShowBuyState2(bool _1)
	{
		m_buyBtnState.SetToUIStateExtra(_1 ? "Normal" : "Grey", true);
		m_goVoucher.SetActiveSafely(_1: false);
		m_txtVoucher.SetActiveSafely(_1: false);
		m_goMoney.SetActiveSafely(_1: false);
		m_imgCurrency.SetActiveSafely(_1: false);
		m_txtPriceGrey.SetActiveSafely(_1: false);
		m_txtPrice.SetActiveSafely(_1: false);
		m_exchangeText.SetActiveSafely(_1: true);
		if (_1)
		{
			UIUtility.SetTextGray(m_exchangeText.gameObject);
		}
		else
		{
			UIUtility.SetTextDefault(m_exchangeText.gameObject);
		}
	}
}
