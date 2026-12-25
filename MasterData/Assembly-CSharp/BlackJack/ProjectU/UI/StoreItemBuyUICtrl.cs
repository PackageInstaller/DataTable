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

public class StoreItemBuyUICtrl : UIControllerBase
{
	public Func<int, bool> OnBuyConfirm;

	public Action OnCloseTask;

	public ItemBuyCtrl m_ItemBuyCtrl;

	public GiftBuyCtrl m_GiftBuyCtrl;

	public MonthCardBuyCtrl m_MonthCardCtrl;

	public ItemBuyInputCtrl m_ItemInputBuyCtrl;

	public GameObject spineObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightUIState;

	[AutoBind("./Detail/RightGroup/ItemDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemDes;

	[AutoBind("./Detail/RightGroup/MonthCard", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_MonthCardDes;

	[AutoBind("./Detail/RightGroup/ChestDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ChestDes;

	[AutoBind("./Detail/RightGroup/OptionalPackageDesc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemInputDes;

	[AutoBind("./Detail/LeftPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftUIState;

	[AutoBind("./Detail/LeftPanel/ItemGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgItem;

	[AutoBind("./Detail/LeftPanel/ItemGroup/ItemImage/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCount;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftItemUIState;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtHasValue;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup/LimitTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLimitBuy;

	[AutoBind("./Detail/LeftPanel/ItemGroup/CountGroup/LimitValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLimitCount;

	[AutoBind("./Detail/LeftPanel/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtItemName;

	[AutoBind("./Detail/LeftPanel/MonthGroup/CardImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgMonthCard;

	[AutoBind("./Detail/LeftPanel/MonthGroup/StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateMonthCard;

	[AutoBind("./Detail/LeftPanel/MonthGroup/StateGroup/SurplusCountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRemainDays;

	[AutoBind("./Detail/LeftPanel/MonthGroup/CardImage/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSpineDummy;

	[AutoBind("./Detail/Number", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currencyNumberGroup;

	[AutoBind("./Detail/Number/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyIcon;

	[AutoBind("./Detail/Number/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_ItemBuyCtrl = GameObjectUtility.AddControllerToGameObject<ItemBuyCtrl>(m_ItemDes);
		m_GiftBuyCtrl = GameObjectUtility.AddControllerToGameObject<GiftBuyCtrl>(m_ChestDes);
		m_MonthCardCtrl = GameObjectUtility.AddControllerToGameObject<MonthCardBuyCtrl>(m_MonthCardDes);
		m_ItemInputBuyCtrl = GameObjectUtility.AddControllerToGameObject<ItemBuyInputCtrl>(m_ItemInputDes);
		m_ItemInputBuyCtrl.SetButtonClickListener("m_btnCancel", (UIControllerBase p1) =>
		{
			if (OnCloseTask != null)
			{
				OnCloseTask();
			}
		});
		m_ItemBuyCtrl.SetButtonClickListener("m_btnBuy", OnItemOrMonthCardBuy);
		m_GiftBuyCtrl.OnBuyOperation = OnBuy;
		m_MonthCardCtrl.OnBuyOperation = OnBuy;
		m_ItemInputBuyCtrl.OnBuyOperation = OnBuy;
	}

	public void ShowGift(GiftWareItemData p1)
	{
		m_commonUIState.SetToUIStateExtra("Show");
		m_leftUIState.SetToUIStateExtra("Item");
		m_rightUIState.SetToUIStateExtra("Chest");
		m_imgItem.SetSpriteSafely(AssetUtility.GetSprite(p1.ItemCfg.BigAdvertisingImage));
		if (p1.ItemCfg.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_FixedTime)
		{
			m_leftItemUIState.SetToUIStateExtra("Limit");
			if (p1.ItemCfg.StoreItemRefreshParam == 1)
			{
				string arg = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_DayBuyLimit), p1.ItemCfg.Count);
				m_txtLimitBuy.text = $"{arg}";
			}
			else
			{
				string arg2 = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit), p1.ItemCfg.Count);
				string arg3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
				m_txtLimitBuy.text = $"{p1.ItemCfg.StoreItemRefreshParam}{arg3}{arg2}";
			}
			m_txtLimitCount.text = $"({p1.BoughtCount}/{p1.ItemCfg.Count})";
		}
		else if (p1.ItemCfg.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_WeekTime)
		{
			m_leftItemUIState.SetToUIStateExtra("Limit");
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_WeekBuyLimit);
			m_txtLimitBuy.text = string.Format(format, p1.ItemCfg.Count);
			m_txtLimitCount.text = $"({p1.BoughtCount}/{p1.ItemCfg.Count})";
		}
		else if (p1.ItemCfg.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_MonthTime)
		{
			m_leftItemUIState.SetToUIStateExtra("Limit");
			string format2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_MonthBuyLimit);
			m_txtLimitBuy.text = string.Format(format2, p1.ItemCfg.Count);
			m_txtLimitCount.text = $"({p1.BoughtCount}/{p1.ItemCfg.Count})";
		}
		else if (p1.ItemCfg.Count > 0)
		{
			m_leftItemUIState.SetToUIStateExtra("Limit");
			string format3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit);
			m_txtLimitBuy.text = string.Format(format3, p1.ItemCfg.Count);
			m_txtLimitCount.text = $"({p1.BoughtCount}/{p1.ItemCfg.Count})";
		}
		else
		{
			m_leftItemUIState.SetActiveSafely(p2: false);
		}
		m_txtItemName.text = ConfigDataUtils._0024Shb(p1.ItemCfg.NameStrKey);
		m_txtCount.text = "";
		m_GiftBuyCtrl.Show(p1);
		UpdateCurrencyInfo(p1.ItemGold.itemfix);
	}

	public void ShowMonthCard(PrivilegeWareItemData p1)
	{
		m_commonUIState.SetToUIStateExtra("Show");
		m_leftUIState.SetToUIStateExtra("MonthCard");
		m_rightUIState.SetToUIStateExtra("MonthCardDesc");
		m_txtItemName.text = ConfigDataUtils._0024Shb(p1.ItemCfg.NameStrKey);
		if (spineObj != null)
		{
			UnityEngine.Object.Destroy(spineObj);
			spineObj = null;
		}
		if (m_goSpineDummy != null)
		{
			ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(p1.ItemCfg.GiftParams1);
			if (configDataMonthCardInfo != null)
			{
				GameObject asset = AssetUtility.GetAsset<GameObject>(configDataMonthCardInfo.Spine);
				if (asset != null)
				{
					spineObj = GameObjectInstanteUtil.Instantiate(asset);
					if (spineObj != null)
					{
						spineObj.SetParent(m_goSpineDummy.gameObject);
						spineObj.transform.localPosition = Vector3.zero;
						spineObj.transform.localScale = Vector3.one;
					}
				}
			}
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		MonthCard monthCard = projectUPlayerContext.GamePlayer._0024cAe(p1.ItemCfg.GiftParams1);
		if (monthCard != null)
		{
			if (monthCard.ExpiredTime >= projectUPlayerContext.GetCurrServerTime())
			{
				m_stateMonthCard.SetToUIStateExtra("Surplus");
				ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
				TimeSpan p2 = monthCard.ExpiredTime - projectUPlayerContext.GetCurrServerTime();
				m_txtRemainDays.text = UIUtility.TimeSpanToStringJustDay(p2);
			}
			else
			{
				m_stateMonthCard.SetToUIStateExtra("Overdue");
			}
		}
		else
		{
			m_stateMonthCard.SetActiveSafely(p2: false);
		}
		m_MonthCardCtrl.Show(p1, monthCard);
		UpdateCurrencyInfo(null);
	}

	public void ShowGoldItem(GoldWareItemData p1, int p2)
	{
		bool num = p1.itemfix != null && p1.itemfix._0024AIb() > 0;
		m_commonUIState.SetToUIStateExtra("Show");
		m_leftUIState.SetToUIStateExtra("Item");
		if (num)
		{
			m_rightUIState.SetToUIStateExtra("OptionalPackage");
		}
		else
		{
			m_rightUIState.SetToUIStateExtra("ItemDesc");
		}
		string text = "Have";
		if (p1.IsLevelGift)
		{
			text = "Limit";
		}
		m_leftItemUIState.SetToUIStateExtra(text);
		if (text == "Limit")
		{
			string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_Store_BuyLimit);
			m_txtLimitBuy.text = string.Format(format, p1.maxtimes);
			m_txtLimitCount.text = $"({p1.itemfix._0024Zib()}/{p1.maxtimes})";
		}
		else
		{
			m_txtLimitBuy.text = string.Empty;
			m_txtLimitCount.text = string.Empty;
		}
		ItemUIInfo itemUIInfo = UIUtility.GetItemUIInfo(p1.info.ItemId, p1.info.ItemType);
		m_imgItem.sprite = AssetUtility.GetSprite(itemUIInfo.m_icon);
		m_txtCount.text = p1.info.Count.ToString();
		m_txtItemName.text = itemUIInfo.m_name;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1.info.ItemType != ItemType.ItemType_Currency)
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024Sud(p1.info.ItemId, p1.info.ItemType).ToString();
		}
		else
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024ckD((CurrencyType)p1.info.ItemId).ToString();
		}
		if (num)
		{
			m_ItemInputBuyCtrl.Show(p1, itemUIInfo, p2);
		}
		else
		{
			m_ItemBuyCtrl.Show(p1, itemUIInfo);
		}
		UpdateCurrencyInfo(p1.itemfix);
	}

	public void ShowBagItem(GoldWareItemData p1, BagItem p2, int p3)
	{
		bool num = p1.itemfix != null && p1.itemfix._0024AIb() > 0;
		m_commonUIState.SetToUIStateExtra("Show");
		m_leftUIState.SetToUIStateExtra("Item");
		if (num)
		{
			m_rightUIState.SetToUIStateExtra("OptionalPackage");
		}
		else
		{
			m_rightUIState.SetToUIStateExtra("ItemDesc");
		}
		m_leftItemUIState.SetToUIStateExtra("Have");
		ItemUIInfo itemUIInfo = UIUtility.GetItemUIInfo(p2.m_itemId, p2.m_type);
		m_imgItem.sprite = AssetUtility.GetSprite(itemUIInfo.m_icon);
		m_txtCount.text = p2.m_count.ToString();
		m_txtItemName.text = itemUIInfo.m_name;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024Sud(p2.m_itemId, p2.m_type).ToString();
		if (num)
		{
			m_ItemInputBuyCtrl.Show(p1, p2, itemUIInfo, p3);
		}
		else
		{
			m_ItemBuyCtrl.Show(p1, p2, itemUIInfo);
		}
		UpdateCurrencyInfo(p1.itemfix);
	}

	public void OnClose(Action p1)
	{
		m_commonUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			p1();
		});
		m_currencyNumberGroup.SetActiveSafely(p2: false);
	}

	public void OnBuy(int p1)
	{
		bool flag = true;
		if (OnBuyConfirm != null)
		{
			flag = OnBuyConfirm(p1);
		}
		if (flag && OnCloseTask != null)
		{
			OnCloseTask();
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (spineObj != null)
		{
			UnityEngine.Object.Destroy(spineObj);
			spineObj = null;
		}
	}

	public void OnItemOrMonthCardBuy(UIControllerBase p1)
	{
		OnBuy(1);
	}

	private void UpdateCurrencyInfo(FixedStoreItem p1)
	{
		if (p1 == null)
		{
			m_currencyNumberGroup.SetActiveSafely(p2: false);
			return;
		}
		if (p1._0024tib() != CurrencyType.CurrencyType_SoulCoin && p1._0024tib() != CurrencyType.CurrencyType_SoulCoin2)
		{
			m_currencyNumberGroup.SetActiveSafely(p2: false);
			return;
		}
		m_currencyNumberGroup.SetActiveSafely(p2: true);
		m_currencyText.SetTextSafely(GameStaticVar.gamePlayer._0024ckD(p1._0024tib()).ToString());
		UIUtility.SetItemIcon(m_currencyIcon, (int)p1._0024tib(), ItemType.ItemType_Currency);
	}
}
