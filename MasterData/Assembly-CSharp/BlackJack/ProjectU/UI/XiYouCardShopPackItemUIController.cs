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

	public void UpdateView(ConfigDataXiyouCardPackInfo _1, int _1, bool _1)
	{
		PackInfo = _1;
		Count = _1;
		m_countText.SetTextSafely(_1);
		m_priceGroup.SetActiveSafely(_1);
		m_priceText.SetTextSafely(_1.PackShopCoinCount);
		m_nameText.SetTextSafely(_1.Name);
		m_iconImage.SetSpriteSafely(_1.IconRes);
		XiyouGameInfo xiyouGameInfo = GameStaticVar.gamePlayer._0024TUD();
		bool flag = xiyouGameInfo != null && xiyouGameInfo.CardShopInfo != null && xiyouGameInfo.CardShopInfo.PackCoinCount > 0;
		m_priceText.SetColorSafely(flag ? Color.white : Color.red);
	}

	public void SetSelected(bool _1, bool _1)
	{
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "UnSelect", _1);
	}
}
