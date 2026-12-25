using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouCardShopPackItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./TagGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ItemGroup/TipGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./ItemGroup/BoxDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./ItemGroup/ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_priceGroup;

	[AutoBind("./ItemGroup/ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_priceText;

	[AutoBind("./ItemGroup/ValueGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIcon;

	[AutoBind("./SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	public ConfigDataXiyouCardPackInfo PackInfo { get; private set; }

	public int Count { get; private set; }

	public void UpdateView(ConfigDataXiyouCardPackInfo p1, int p2, bool p3)
	{
		PackInfo = p1;
		Count = p2;
		m_countText.SetTextSafely(p2);
		m_priceGroup.SetActiveSafely(p3);
		m_priceText.SetTextSafely(p1.PackShopCoinCount);
		m_nameText.SetTextSafely(p1.Name);
		m_iconImage.SetSpriteSafely(p1.IconRes);
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024nbe();
		bool flag = xiyouGameInfo != null && xiyouGameInfo.CardShopInfo != null && xiyouGameInfo.CardShopInfo.PackCoinCount > 0;
		m_priceText.SetColorSafely(flag ? Color.white : Color.red);
	}

	public void SetSelected(bool p1, bool p2)
	{
		m_selectStateCtrl.SetToUIStateExtra(p1 ? "Select" : "UnSelect", p2);
	}
}
