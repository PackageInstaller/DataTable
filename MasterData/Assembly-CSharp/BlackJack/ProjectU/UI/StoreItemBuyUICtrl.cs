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
		m_ItemInputBuyCtrl.SetButtonClickListener("m_btnCancel", delegate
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

	public void ShowGift(GiftWareItemData _1)
	{
		m_commonUIState.SetToUIStateExtra("Show");
		m_leftUIState.SetToUIStateExtra("Item");
		m_rightUIState.SetToUIStateExtra("Chest");
		m_imgItem.SetSpriteSafely(AssetUtility.GetSprite(_1.ItemCfg.BigAdvertisingImage));
		if (_1.ItemCfg.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_FixedTime)
		{
			m_leftItemUIState.SetToUIStateExtra("Limit");
			if (_1.ItemCfg.StoreItemRefreshParam == 1)
			{
				string arg = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_DayBuyLimit), _1.ItemCfg.Count);
				m_txtLimitBuy.text = $"{arg}";
			}
			else
			{
				string arg2 = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit), _1.ItemCfg.Count);
				string arg3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
				m_txtLimitBuy.text = $"{_1.ItemCfg.StoreItemRefreshParam}{arg3}{arg2}";
			}
			m_txtLimitCount.text = $"({_1.BoughtCount}/{_1.ItemCfg.Count})";
		}
		else if (_1.ItemCfg.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_WeekTime)
		{
			m_leftItemUIState.SetToUIStateExtra("Limit");
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_WeekBuyLimit);
			m_txtLimitBuy.text = string.Format(format, _1.ItemCfg.Count);
			m_txtLimitCount.text = $"({_1.BoughtCount}/{_1.ItemCfg.Count})";
		}
		else if (_1.ItemCfg.StoreItemRefreshType == StoreItemRefreshType.StoreItemRefreshType_MonthTime)
		{
			m_leftItemUIState.SetToUIStateExtra("Limit");
			string format2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_MonthBuyLimit);
			m_txtLimitBuy.text = string.Format(format2, _1.ItemCfg.Count);
			m_txtLimitCount.text = $"({_1.BoughtCount}/{_1.ItemCfg.Count})";
		}
		else if (_1.ItemCfg.Count > 0)
		{
			m_leftItemUIState.SetToUIStateExtra("Limit");
			string format3 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit);
			m_txtLimitBuy.text = string.Format(format3, _1.ItemCfg.Count);
			m_txtLimitCount.text = $"({_1.BoughtCount}/{_1.ItemCfg.Count})";
		}
		else
		{
			m_leftItemUIState.SetActiveSafely(_1: false);
		}
		m_txtItemName.text = ConfigDataUtils._0024kGb(_1.ItemCfg.NameStrKey);
		m_txtCount.text = "";
		m_GiftBuyCtrl.Show(_1);
		UpdateCurrencyInfo(_1.ItemGold.itemfix);
	}

	public void ShowMonthCard(PrivilegeWareItemData _1)
	{
		m_commonUIState.SetToUIStateExtra("Show");
		m_leftUIState.SetToUIStateExtra("MonthCard");
		m_rightUIState.SetToUIStateExtra("MonthCardDesc");
		m_txtItemName.text = ConfigDataUtils._0024kGb(_1.ItemCfg.NameStrKey);
		if (spineObj != null)
		{
			UnityEngine.Object.Destroy(spineObj);
			spineObj = null;
		}
		if (m_goSpineDummy != null)
		{
			ConfigDataMonthCardInfo configDataMonthCardInfo = ConfigDataLoader.Instance.GetConfigDataMonthCardInfo(_1.ItemCfg.GiftParams1);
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
		MonthCard monthCard = projectUPlayerContext.GamePlayer._0024IuD(_1.ItemCfg.GiftParams1);
		if (monthCard != null)
		{
			if (monthCard.ExpiredTime >= projectUPlayerContext.GetCurrServerTime())
			{
				m_stateMonthCard.SetToUIStateExtra("Surplus");
				ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
				TimeSpan timeSpan = monthCard.ExpiredTime - projectUPlayerContext.GetCurrServerTime();
				m_txtRemainDays.text = UIUtility.TimeSpanToStringJustDay(timeSpan);
			}
			else
			{
				m_stateMonthCard.SetToUIStateExtra("Overdue");
			}
		}
		else
		{
			m_stateMonthCard.SetActiveSafely(_1: false);
		}
		m_MonthCardCtrl.Show(_1, monthCard);
		UpdateCurrencyInfo(null);
	}

	public void ShowGoldItem(GoldWareItemData _1, int _1)
	{
		bool num = _1.itemfix != null && _1.itemfix._0024sHb() > 0;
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
		if (_1.IsLevelGift)
		{
			text = "Limit";
		}
		m_leftItemUIState.SetToUIStateExtra(text);
		if (text == "Limit")
		{
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Store_BuyLimit);
			m_txtLimitBuy.text = string.Format(format, _1.maxtimes);
			m_txtLimitCount.text = $"({_1.itemfix._0024rHb()}/{_1.maxtimes})";
		}
		else
		{
			m_txtLimitBuy.text = string.Empty;
			m_txtLimitCount.text = string.Empty;
		}
		ItemUIInfo itemUIInfo = UIUtility.GetItemUIInfo(_1.info.ItemId, _1.info.ItemType);
		m_imgItem.sprite = AssetUtility.GetSprite(itemUIInfo.m_icon);
		m_txtCount.text = _1.info.Count.ToString();
		m_txtItemName.text = itemUIInfo.m_name;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1.info.ItemType != ItemType.ItemType_Currency)
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024MOd(_1.info.ItemId, _1.info.ItemType).ToString();
		}
		else
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024BeD((CurrencyType)_1.info.ItemId).ToString();
		}
		if (num)
		{
			m_ItemInputBuyCtrl.Show(_1, itemUIInfo, _1);
		}
		else
		{
			m_ItemBuyCtrl.Show(_1, itemUIInfo);
		}
		UpdateCurrencyInfo(_1.itemfix);
	}

	public void ShowBagItem(GoldWareItemData _1, BagItem _1, int _1)
	{
		bool num = _1.itemfix != null && _1.itemfix._0024sHb() > 0;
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
		ItemUIInfo itemUIInfo = UIUtility.GetItemUIInfo(_1.m_itemId, _1.m_type);
		m_imgItem.sprite = AssetUtility.GetSprite(itemUIInfo.m_icon);
		m_txtCount.text = _1.m_count.ToString();
		m_txtItemName.text = itemUIInfo.m_name;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024MOd(_1.m_itemId, _1.m_type).ToString();
		if (num)
		{
			m_ItemInputBuyCtrl.Show(_1, _1, itemUIInfo, _1);
		}
		else
		{
			m_ItemBuyCtrl.Show(_1, _1, itemUIInfo);
		}
		UpdateCurrencyInfo(_1.itemfix);
	}

	public void OnClose(Action _1)
	{
		m_commonUIState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			_1();
		});
		m_currencyNumberGroup.SetActiveSafely(_1: false);
	}

	public void OnBuy(int _1)
	{
		bool flag = true;
		if (OnBuyConfirm != null)
		{
			flag = OnBuyConfirm(_1);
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

	public void OnItemOrMonthCardBuy(UIControllerBase _1)
	{
		OnBuy(1);
	}

	private void UpdateCurrencyInfo(FixedStoreItem _1)
	{
		if (_1 == null)
		{
			m_currencyNumberGroup.SetActiveSafely(_1: false);
			return;
		}
		if (_1._0024KHb() != CurrencyType.CurrencyType_SoulCoin && _1._0024KHb() != CurrencyType.CurrencyType_SoulCoin2)
		{
			m_currencyNumberGroup.SetActiveSafely(_1: false);
			return;
		}
		m_currencyNumberGroup.SetActiveSafely(_1: true);
		m_currencyText.SetTextSafely(GameStaticVar.gamePlayer._0024BeD(_1._0024KHb()).ToString());
		UIUtility.SetItemIcon(m_currencyIcon, (int)_1._0024KHb(), ItemType.ItemType_Currency);
	}
}
