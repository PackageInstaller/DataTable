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

	public void Show(PrivilegeWareItemData _1, MonthCard _1)
	{
		ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(_1.ItemCfg.GiftParams1);
		if (configDataMonthCardInfo == null)
		{
			return;
		}
		int num = 0;
		CurrencyType currencyType = CurrencyType.CurrencyType_Crystal;
		if (_1.ItemCfg.Reward.Count > 0 && _1.ItemCfg.Reward.get_Item(0).ItemType == ItemType.ItemType_Currency)
		{
			currencyType = (CurrencyType)_1.ItemCfg.Reward.get_Item(0).ItemId;
			num = _1.ItemCfg.Reward.get_Item(0).Count;
		}
		m_txtItemDes.text = ConfigDataUtils._0024kGb(configDataMonthCardInfo.DescStrKey);
		if (num > 0)
		{
			m_goGetDiamondGroup.SetActiveSafely(_1: true);
			if (_1.ItemCfg.Reward.Count > 0)
			{
				ItemInfo itemInfo = _1.ItemCfg.Reward.get_Item(0);
				m_txtExtraGet.text = itemInfo.Count.ToString();
			}
			string text = BagItemHelper._0024lKB(ItemType.ItemType_Currency, (int)currencyType);
			if (!string.IsNullOrEmpty(text))
			{
				m_imgExtraGet.sprite = AssetUtility.GetSprite(text);
			}
		}
		else
		{
			m_goGetDiamondGroup.SetActiveSafely(_1: false);
		}
		string text2 = "NTD";
		double price = _1.ItemCfg.Price;
		bool flag = _1.ItemCfg.Discount > 0.0;
		bool flag2 = configDataMonthCardInfo.NeedItems != null && configDataMonthCardInfo.NeedItems.Count > 0;
		if (flag2)
		{
			m_buyState.ShowBuyPrice((CurrencyType)configDataMonthCardInfo.NeedItems.get_Item(0).ItemId, configDataMonthCardInfo.NeedItems.get_Item(0).Count);
			m_discountText.text = _1.ItemCfg.Discount.ToString("0.#");
			m_discountText2.text = _1.ItemCfg.Discount.ToString("0.#");
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataMonthCardInfo.NeedItems.get_Item(0).ItemId);
			m_subscribePriceImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			m_subscribePriceText.text = configDataMonthCardInfo.NeedItems.get_Item(0).Count.ToString();
		}
		else
		{
			m_buyState.ShowBuyPrice(CurrencyType.CurrencyType_Unknow, price, text2);
			m_buyState.CheckShowVoucher(_1.ItemCfg);
		}
		m_subscribePriceRoot.SetActiveSafely(_1: false);
		m_discountRoot.SetActiveSafely(_1: false);
		m_discountRoot2.SetActiveSafely(_1: false);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1 != null)
		{
			if (_1.ExpiredTime >= projectUPlayerContext.GetCurrServerTime())
			{
				if (projectUPlayerContext.GamePlayer._0024UTD(_1.ItemCfg.ID) >= _1.ItemCfg.Count)
				{
					m_btnBuy.SetActiveSafely(_1: false);
					m_btnContinue.SetActiveSafely(_1: false);
					return;
				}
				m_btnBuy.SetActiveSafely(_1: false);
				m_btnContinue.SetActiveSafely(_1: true);
				if (flag2)
				{
					m_subscribePriceRoot.SetActiveSafely(_1: true);
					m_discountRoot.SetActiveSafely(flag);
				}
			}
			else
			{
				m_btnBuy.SetActiveSafely(_1: true);
				m_btnContinue.SetActiveSafely(_1: false);
				if (flag2)
				{
					m_discountRoot2.SetActiveSafely(flag);
				}
			}
		}
		else
		{
			m_btnBuy.SetActiveSafely(_1: true);
			m_btnContinue.SetActiveSafely(_1: false);
			if (flag2)
			{
				m_discountRoot2.SetActiveSafely(flag);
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
