using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MonthCardBuyCtrl : UIControllerBase
{
	private BuyButtonCtrl m_buyState;

	public Action<int> OnBuyOperation;

	[AutoBind("./GetDiamondGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGetDiamondGroup;

	[AutoBind("./GetDiamondGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtExtraGet;

	[AutoBind("./GetDiamondGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgExtraGet;

	[AutoBind("./DescScorllViewList/ViewPort/Contect/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtItemDes;

	[AutoBind("./BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBuy;

	[AutoBind("./SubscribeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnContinue;

	[AutoBind("./SubscribePriceGroup/FoldGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_discountRoot;

	[AutoBind("./SubscribePriceGroup/FoldGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_discountText;

	[AutoBind("./BuyButton/FoldGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_discountRoot2;

	[AutoBind("./BuyButton/FoldGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_discountText2;

	[AutoBind("./SubscribePriceGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_subscribePriceRoot;

	[AutoBind("./SubscribePriceGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_subscribePriceText;

	[AutoBind("./SubscribePriceGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_subscribePriceImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyState = GameObjectUtility.AddControllerToGameObject<BuyButtonCtrl>(m_btnBuy.gameObject);
		m_btnBuy.onClick.AddListener(OnMonthCardBuy);
		m_btnContinue.onClick.AddListener(OnMonthCardBuy);
	}

	public void Show(PrivilegeWareItemData p1, MonthCard p2)
	{
		ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(p1.ItemCfg.GiftParams1);
		if (configDataMonthCardInfo == null)
		{
			return;
		}
		int num = 0;
		CurrencyType p3 = CurrencyType.CurrencyType_Crystal;
		if (p1.ItemCfg.Reward.Count > 0 && p1.ItemCfg.Reward.get_Item(0).ItemType == ItemType.ItemType_Currency)
		{
			p3 = (CurrencyType)p1.ItemCfg.Reward.get_Item(0).ItemId;
			num = p1.ItemCfg.Reward.get_Item(0).Count;
		}
		m_txtItemDes.text = ConfigDataUtils._0024Shb(configDataMonthCardInfo.DescStrKey);
		if (num > 0)
		{
			m_goGetDiamondGroup.SetActiveSafely(p2: true);
			if (p1.ItemCfg.Reward.Count > 0)
			{
				ItemInfo itemInfo = p1.ItemCfg.Reward.get_Item(0);
				m_txtExtraGet.text = itemInfo.Count.ToString();
			}
			string text = BagItemHelper._0024SmB(ItemType.ItemType_Currency, (int)p3);
			if (!string.IsNullOrEmpty(text))
			{
				m_imgExtraGet.sprite = AssetUtility.GetSprite(text);
			}
		}
		else
		{
			m_goGetDiamondGroup.SetActiveSafely(p2: false);
		}
		string p4 = "NTD";
		double price = p1.ItemCfg.Price;
		bool p5 = p1.ItemCfg.Discount > 0.0;
		bool flag = configDataMonthCardInfo.NeedItems != null && configDataMonthCardInfo.NeedItems.Count > 0;
		if (flag)
		{
			m_buyState.ShowBuyPrice((CurrencyType)configDataMonthCardInfo.NeedItems.get_Item(0).ItemId, configDataMonthCardInfo.NeedItems.get_Item(0).Count);
			m_discountText.text = p1.ItemCfg.Discount.ToString("0.#");
			m_discountText2.text = p1.ItemCfg.Discount.ToString("0.#");
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataMonthCardInfo.NeedItems.get_Item(0).ItemId);
			m_subscribePriceImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_subscribePriceText.text = configDataMonthCardInfo.NeedItems.get_Item(0).Count.ToString();
		}
		else
		{
			m_buyState.ShowBuyPrice(CurrencyType.CurrencyType_Unknow, price, p4);
			m_buyState.CheckShowVoucher(p1.ItemCfg);
		}
		m_subscribePriceRoot.SetActiveSafely(p2: false);
		m_discountRoot.SetActiveSafely(p2: false);
		m_discountRoot2.SetActiveSafely(p2: false);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p2 != null)
		{
			if (p2.ExpiredTime >= projectUPlayerContext.GetCurrServerTime())
			{
				if (projectUPlayerContext.GamePlayer._0024oae(p1.ItemCfg.ID) >= p1.ItemCfg.Count)
				{
					m_btnBuy.SetActiveSafely(p2: false);
					m_btnContinue.SetActiveSafely(p2: false);
					return;
				}
				m_btnBuy.SetActiveSafely(p2: false);
				m_btnContinue.SetActiveSafely(p2: true);
				if (flag)
				{
					m_subscribePriceRoot.SetActiveSafely(p2: true);
					m_discountRoot.SetActiveSafely(p5);
				}
			}
			else
			{
				m_btnBuy.SetActiveSafely(p2: true);
				m_btnContinue.SetActiveSafely(p2: false);
				if (flag)
				{
					m_discountRoot2.SetActiveSafely(p5);
				}
			}
		}
		else
		{
			m_btnBuy.SetActiveSafely(p2: true);
			m_btnContinue.SetActiveSafely(p2: false);
			if (flag)
			{
				m_discountRoot2.SetActiveSafely(p5);
			}
		}
	}

	private void OnMonthCardBuy()
	{
		if (OnBuyOperation != null)
		{
			OnBuyOperation(1);
		}
	}
}
