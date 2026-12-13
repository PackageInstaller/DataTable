using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueStoreItemBuyUIController : UIControllerBase
{
	public XiyouShopEventInfo.ShopItem m_shopItem;

	public Action<int> ActionOnBuy;

	public Action ActionClose;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/LeftPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftCtrl;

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
	public UnderscoreLinkText m_itemDescTxt;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup/LimitTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitBuyTitle;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup/LimitValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_limitBuyValue;

	[AutoBind("./Detail/LeftPanel/ItemGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./Detail/LeftPanel/ItemGroup/ItemImage/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./Detail/LeftPanel/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemName;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyBtn.AddClickListener(OnBuyBtnClick);
		m_backButton.AddClickListener(OnCloseBtnClick);
		m_itemDescTxt.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void Show(XiyouShopEventInfo.ShopItem _1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		m_leftCtrl.SetToUIStateExtra("Item");
		m_rightCtrl.SetToUIStateExtra("ItemDesc");
		m_itemCtrl.SetToUIStateExtra("Limit");
		m_hideGroup1.SetActiveSafely(_1: false);
		m_hideGroup2.SetActiveSafely(_1: false);
		m_shopItem = _1;
		string text = string.Empty;
		string text2 = string.Empty;
		string text3 = string.Empty;
		ConfigDataXiyouShopItemInfo configDataXiyouShopItemInfo = ConfigDataLoader.Instance.GetConfigDataXiyouShopItemInfo(_1.Id);
		if (configDataXiyouShopItemInfo.Type == XiyouShopItemType.XiyouShopItemType_CardPack)
		{
			ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(configDataXiyouShopItemInfo.P1);
			if (configDataXiyouCardPackInfo != null)
			{
				text = configDataXiyouCardPackInfo.IconRes;
				text2 = configDataXiyouCardPackInfo.Name;
				text3 = configDataXiyouCardPackInfo.Desc;
			}
		}
		else if (configDataXiyouShopItemInfo.Type == XiyouShopItemType.XiyouShopItemType_Relic)
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(configDataXiyouShopItemInfo.P1);
			if (configDataXiyouRelicsInfo != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
				if (configDataItemInfo != null)
				{
					text = configDataItemInfo.ItemIcon;
					text2 = configDataItemInfo.ItemName;
					text3 = configDataItemInfo.ItemDesc;
				}
			}
		}
		Text moneyTxt = m_moneyTxt;
		string text4 = (m_moneyGreyTxt.text = _1.Price.ToString());
		moneyTxt.text = text4;
		m_itemDescTxt.SetTextSafely(text3);
		m_itemName.SetTextSafely(text2);
		m_itemCount.SetTextSafely("1");
		m_itemIcon.SetSpriteSafely(AssetUtility.GetSprite(text));
		m_limitBuyTitle.SetTextSafely(string.Format(StringTableId.StringTableId_Store_BuyLimit.GetString(), _1.BuyTimesMax));
		m_limitBuyValue.SetTextSafely($"({_1.BuyTimes}/1)");
		ConfigDataXiyouConstInfo value = ConfigDataLoader.Instance.GetAllConfigDataXiyouConstInfo().LastOrDefault().Value;
		UIUtility.SetItemIcon(m_currencyIcon, value.GoldItemId);
	}

	public void CloseUI(Action _1 = null)
	{
		m_stateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnBuyBtnClick()
	{
		if (ActionOnBuy != null)
		{
			ActionOnBuy(m_shopItem.Id);
		}
	}

	private void OnCloseBtnClick()
	{
		if (ActionClose != null)
		{
			ActionClose();
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (_1.Equals("soushenCard"))
		{
			if (int.TryParse(_1, out var result) && ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(result) != null)
			{
				SouShenCardDetailUITask.StartUITask(null, 0, result);
			}
		}
		else if (_1.Equals("buff"))
		{
			CommonSkillSimpleDescUIController.ShowBuffDesc(_1, transform);
		}
	}
}
