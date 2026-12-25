using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueUIController : UIControllerBase
{
	private CurrencyItemUIController m_currencyCtrl;

	private XiYouRoguePlayerInfoUIController m_playerInfoCtrl;

	private XiyouGameInfo m_gameInfo;

	private int m_goldCount;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Root/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardStoreButton;

	[AutoBind("./Root/ShopButton/ValueGroup/Text02", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shopCoinCount;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyRoot;

	[AutoBind("./Root/Currency1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_currencyGetEffectStateCtrl;

	[AutoBind("./Root/GiveUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_giveUpButton;

	[AutoBind("./Root/TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_difficultyBtn;

	[AutoBind("./Root/TitleGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hardText;

	[AutoBind("./Root/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_cardStoreStateCtrl;

	public XiYouRoguePlayerInfoUIController PlayerInfoCtrl => m_playerInfoCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_playerInfoCtrl = XiYouRoguePlayerInfoUIController.CreateUIController(gameObject.transform);
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<CurrencyItemUIController>(m_currencyRoot);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanel(XiyouGameInfo p1, bool p2)
	{
		PlayerInfoCtrl.UpdatePlayerInfo(p1, p2);
		if (ConfigDataLoader.Instance.GetConfigDataItemInfo(XiYouRogueUIUtil.ConstInfo.GoldItemId) != null)
		{
			m_currencyCtrl.ShowItem(XiYouRogueUIUtil.ConstInfo.GoldItemId);
		}
		m_currencyCtrl.m_text.text = p1.Gold.ToString();
		if (m_goldCount < p1.Gold && !p2)
		{
			m_currencyGetEffectStateCtrl.SetToUIStateExtra("Show");
		}
		m_goldCount = p1.Gold;
		ConfigDataXiyouDifficultyEffectInfo configDataXiyouDifficultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataXiyouDifficultyEffectInfo(p1.DifficultyConfId);
		m_hardText.text = configDataXiyouDifficultyEffectInfo.Name;
		m_shopCoinCount.SetTextSafely(p1.CardShopInfo.PackCoinCount);
		bool flag = false;
		foreach (KeyValuePair<int, int> item in p1.CardShopInfo.PackId2Count)
		{
			if (item.Value > 0)
			{
				flag = true;
				break;
			}
		}
		m_cardStoreStateCtrl.SetToUIStateExtra(flag ? "Glow" : "Normal");
	}
}
