using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CusGiftBuyButtonCtrl : UIControllerBase
{
	[AutoBind("./BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BuyButton/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_valuestateCtrl;

	[AutoBind("./BuyButton/ValueGroup/ItemValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPrice;

	[AutoBind("./BuyButton/ValueGroup/TicketIconImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtVoucherItem;

	[AutoBind("./BuyButton/ValueGroup/SymbolText1/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPriceName;

	public void ShowItem(ConfigDataGiftStoreItemInfo p1, bool p2)
	{
		if (p2)
		{
			m_stateCtrl.SetToUIStateExtra("Normal");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("Gray");
		}
		if (p1.Price - (double)(int)p1.Price != 0.0)
		{
			m_txtPrice.text = p1.Price.ToString("0.##");
		}
		else
		{
			m_txtPrice.text = ((int)p1.Price).ToString();
		}
		int num = GameDoPay.PDSDKGetGoods().FindIndex((GameDoPay.PDSDKGood pDSDKGood) => pDSDKGood.m_registerID == p1.GoodsRegisterId);
		if (num >= 0)
		{
			GameDoPay.PDSDKGetGoods().get_Item(num);
		}
		else
		{
			m_txtPriceName.SetTextSafely("¥");
		}
		m_valuestateCtrl.SetToUIStateExtra("Monoey");
	}
}
