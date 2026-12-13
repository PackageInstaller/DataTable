using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.Comp.Base.ClimbTower;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanEventTreasureExchangeUICtroller : UIControllerBase
{
	public int m_treasureId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightCtrl;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemCtrl;

	[AutoBind("./Detail/RightGroup/ItemDesc/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buyBtnCtrl;

	[AutoBind("./Detail/RightGroup/ItemDesc/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyBtn;

	[AutoBind("./Detail/RightGroup/ItemDesc/BuyButton/VoucherImage/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIcon;

	[AutoBind("./Detail/RightGroup/ItemDesc/BuyButton/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hideGroup1;

	[AutoBind("./Detail/RightGroup/ItemDesc/BuyButton/SymbolText", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_hideGroup2;

	[AutoBind("./Detail/RightGroup/ItemDesc/BuyButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moneyTxt;

	[AutoBind("./Detail/RightGroup/ItemDesc/BuyButton/TextGrey", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_moneyGreyTxt;

	[AutoBind("./Detail/RightGroup/ItemDesc/DescScorllViewList/ViewPort/Contect/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemDescTxt;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_haveTxt;

	[AutoBind("./Detail/LeftPanel/ItemGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./Detail/LeftPanel/ItemGroup/ItemImage/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./Detail/LeftPanel/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemName;

	public void Show(int _1, int _1, int _1)
	{
		gameObject.SetActive(value: true);
		m_stateCtrl.SetToUIStateExtra("Show");
		m_rightCtrl.SetToUIStateExtra("ItemDesc");
		m_itemCtrl.SetToUIStateExtra("Have");
		m_hideGroup1.SetActiveSafely(_1: false);
		m_hideGroup2.SetActiveSafely(_1: false);
		m_treasureId = _1;
		IClimbTowerGame climbTowerGame = ((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext) ? projectUPlayerContext.GamePlayer._0024OID(_1) : null);
		ConfigDataClimbTowerTreasureCardItemInfo configDataClimbTowerTreasureCardItemInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardItemInfo(m_treasureId);
		ConfigDataClimbTowerTreasureCardInfo configDataClimbTowerTreasureCardInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerTreasureCardInfo(configDataClimbTowerTreasureCardItemInfo.TreasureCardId);
		int num = configDataClimbTowerTreasureCardItemInfo.NormalPrice;
		if (climbTowerGame != null)
		{
			num = ClimbTowerDifficultyHelper._0024jGb(climbTowerGame.GetDifficulty(), _1, num);
		}
		Text moneyTxt = m_moneyTxt;
		string text = (m_moneyGreyTxt.text = num.ToString());
		moneyTxt.text = text;
		m_itemDescTxt.text = ConfigDataUtils._0024kGb(configDataClimbTowerTreasureCardItemInfo.DescriptionStrKey);
		m_itemName.text = ConfigDataUtils._0024kGb(configDataClimbTowerTreasureCardItemInfo.NameStrKey);
		m_itemCount.text = "1";
		m_itemIcon.sprite = AssetUtility.GetSprite(configDataClimbTowerTreasureCardInfo.Icon);
		m_haveTxt.text = ((climbTowerGame != null) ? climbTowerGame.GetGameTreasureCardCount(m_treasureId).ToString() : "0");
		UIUtility.SetItemIcon(m_currencyIcon, (int)configDataClimbTowerTreasureCardItemInfo.CurrencyType, ItemType.ItemType_Currency);
	}
}
