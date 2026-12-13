using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GiftBuyCtrl : UIControllerBase
{
	public Action<int> OnBuyOperation;

	public BuyButtonCtrl m_buyOneState;

	public BuyButtonCtrl m_buySevenState;

	public UIItemList<GiftChestItem> m_chestItemList = new UIItemList<GiftChestItem>();

	[AutoBind("./DescScorllViewList/ViewPort/Contect", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chestItemRoot;

	[AutoBind("./DescScorllViewList/ViewPort/Contect/ChestItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chestItem;

	[AutoBind("./DescScorllViewList/ViewPort/Contect/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descContent;

	[AutoBind("./ButtonGroup/Buy1Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goBuyOneDay;

	[AutoBind("./ButtonGroup/Buy1Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBuyOne;

	[AutoBind("./ButtonGroup/Buy1Button/PosState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateBuyOne;

	[AutoBind("./ButtonGroup/Buy7Group", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goBuySevenDay;

	[AutoBind("./ButtonGroup/Buy7Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBuySeven;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyOneState = GameObjectUtility.AddControllerToGameObject<BuyButtonCtrl>(m_btnBuyOne.gameObject);
		m_buySevenState = GameObjectUtility.AddControllerToGameObject<BuyButtonCtrl>(m_btnBuySeven.gameObject);
		m_chestItemList.Create(m_chestItemRoot, m_chestItemRoot.transform, m_chestItem, 8);
		m_btnBuyOne.onClick.AddListener(() =>
		{
			OnGiftItemBuy(1);
		});
		m_btnBuySeven.onClick.AddListener(() =>
		{
			OnGiftItemBuy(7);
		});
	}

	public void Show(GiftWareItemData _1)
	{
		if (_1.ItemCfg.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_FixedTime && _1.ItemCfg.StoreItemRefreshParam == 1)
		{
			m_goBuyOneDay.SetActiveSafely(_1: true);
			m_btnBuyOne.SetActiveSafely(_1: true);
			string text = "NTD";
			double price = _1.ItemCfg.Price;
			m_buyOneState.ShowBuyPrice(CurrencyType.CurrencyType_Unknow, price, text);
			m_buyOneState.CheckShowVoucher(_1.ItemCfg);
			ConfigDataGiftStoreItemInfo configDataGiftStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataGiftStoreItemInfo(_1.ItemCfg.Group);
			if (configDataGiftStoreItemInfo != null)
			{
				m_goBuySevenDay.SetActiveSafely(_1: true);
				m_btnBuySeven.SetActiveSafely(_1: true);
				text = "NTD";
				price = configDataGiftStoreItemInfo.Price;
				m_buySevenState.ShowBuyPrice(CurrencyType.CurrencyType_Unknow, price, text);
				m_buySevenState.CheckShowVoucher(configDataGiftStoreItemInfo);
				m_stateBuyOne.SetToUIStateExtra("Left");
			}
			else
			{
				m_goBuySevenDay.SetActiveSafely(_1: false);
				m_btnBuySeven.SetActiveSafely(_1: false);
				m_stateBuyOne.SetToUIStateExtra("Middle");
			}
		}
		else
		{
			m_stateBuyOne.SetToUIStateExtra("Middle");
			m_goBuyOneDay.SetActiveSafely(_1: false);
			m_btnBuyOne.SetActiveSafely(_1: true);
			m_goBuySevenDay.SetActiveSafely(_1: false);
			m_btnBuySeven.SetActiveSafely(_1: false);
			string text2 = "NTD";
			double price2 = _1.ItemCfg.Price;
			bool flag = _1.IsLevelGift || _1.IsNewPlayerLimitGift;
			m_buyOneState.ShowBuyPrice(CurrencyType.CurrencyType_Unknow, price2, text2, flag);
			m_buyOneState.CheckShowVoucher(_1.ItemCfg);
		}
		ShowContent(_1);
	}

	public void ShowContent(GiftWareItemData _1)
	{
		m_chestItemList.ClearItem();
		if (m_descContent != null)
		{
			m_descContent.SetActiveSafely(_1: false);
			if (_1.ItemCfg.GiftType == GiftType.GiftType_NoviceLevelMission)
			{
				m_descContent.SetActiveSafely(_1: true);
				m_descContent.SetTextSafely(ConfigDataUtils._0024MGb(_1.ItemCfg.DescStrKey));
				return;
			}
		}
		for (int i = 0; i < _1.ItemCfg.Reward.Count; i++)
		{
			m_chestItemList.CreateItem().Show(_1.ItemCfg.Reward.get_Item(i));
		}
	}

	private void OnGUI()
	{
	}

	public bool HasGiftGroupBuyKey()
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		return PlayerPrefs.HasKey("GiftBuyGroup_" + projectUPlayerContext.GamePlayer._0024ojD());
	}

	public void ClearGiftGroupBuyKey(bool _1)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		string key = "GiftBuyGroup_" + projectUPlayerContext.GamePlayer._0024ojD();
		if (_1)
		{
			PlayerPrefs.SetInt(key, 1);
		}
		else
		{
			PlayerPrefs.DeleteKey(key);
		}
	}

	public void OnGiftItemBuy(int _1)
	{
		if (_1 > 1)
		{
			if (!HasGiftGroupBuyKey())
			{
				MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_GiftBuyGroup), () =>
				{
					if (OnBuyOperation != null)
					{
						OnBuyOperation(_1);
					}
				}, () =>
				{
				}, (bool flag) =>
				{
					ClearGiftGroupBuyKey(flag);
				}, ConfigDataUtils._0024nGb(StringTableId.StringTableId_ConfirmDefaultSince));
			}
			else if (OnBuyOperation != null)
			{
				OnBuyOperation(_1);
			}
		}
		else if (OnBuyOperation != null)
		{
			OnBuyOperation(_1);
		}
	}
}
