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

public class ExchangeStoreItemBuyUICtrl : UIControllerBase
{
	public Func<int, bool> OnBuyConfirm;

	public Action OnCloseTask;

	public ExchangeItemBuyCtrl m_itemBuyCtrl;

	public ExchangeItemBuyInputCtrl m_itemInputBuyCtrl;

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

	[AutoBind("./Detail/Number", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_numRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBuyCtrl = GameObjectUtility.AddControllerToGameObject<ExchangeItemBuyCtrl>(m_ItemDes);
		m_itemInputBuyCtrl = GameObjectUtility.AddControllerToGameObject<ExchangeItemBuyInputCtrl>(m_ItemInputDes);
		m_ChestDes.SetActiveSafely(p2: false);
		m_MonthCardDes.SetActiveSafely(p2: false);
		m_itemInputBuyCtrl.SetButtonClickListener("m_btnCancel", (UIControllerBase p1) =>
		{
			if (OnCloseTask != null)
			{
				OnCloseTask();
			}
		});
		m_itemBuyCtrl.SetButtonClickListener("m_btnBuy", OnItemOrMonthCardBuy);
		m_itemInputBuyCtrl.OnBuyOperation = OnBuy;
	}

	public void ShowExchangeItem(ExchangeStoreItem p1, int p2)
	{
		bool flag = p1._0024qHb() > 0;
		m_commonUIState.SetToUIStateExtra("Show");
		m_leftUIState.SetToUIStateExtra("Item");
		if (flag)
		{
			m_rightUIState.SetToUIStateExtra("OptionalPackage");
		}
		else
		{
			m_rightUIState.SetToUIStateExtra("ItemDesc");
		}
		m_leftItemUIState.SetToUIStateExtra("Have");
		ItemUIInfo itemUIInfo = UIUtility.GetItemUIInfo(p1._0024oHb().ItemId, p1._0024oHb().ItemType);
		m_imgItem.sprite = AssetUtility.GetSprite(itemUIInfo.m_icon);
		m_txtCount.text = p1._0024oHb().Count.ToString();
		m_txtItemName.text = itemUIInfo.m_name;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1._0024oHb().ItemType != ItemType.ItemType_Currency)
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024Sud(p1._0024oHb().ItemId, p1._0024oHb().ItemType).ToString();
		}
		else
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024ckD((CurrencyType)p1._0024oHb().ItemId).ToString();
		}
		if (flag)
		{
			int p3 = ((p1._0024PHb() > 0) ? (p1._0024PHb() - p1._0024pHb()) : int.MaxValue);
			m_itemInputBuyCtrl.Show(p3, itemUIInfo, p2);
		}
		else
		{
			m_itemBuyCtrl.Show(p1, itemUIInfo, p2);
		}
	}

	public void ShowExchangeItem(FixedStoreItem p1, int p2)
	{
		bool flag = p1._0024AIb() > 0;
		m_commonUIState.SetToUIStateExtra("Show");
		m_leftUIState.SetToUIStateExtra("Item");
		if (flag)
		{
			m_rightUIState.SetToUIStateExtra("OptionalPackage");
		}
		else
		{
			m_rightUIState.SetToUIStateExtra("ItemDesc");
		}
		m_leftItemUIState.SetToUIStateExtra("Have");
		ItemUIInfo itemUIInfo = UIUtility.GetItemUIInfo(p1._0024Sib().ItemId, p1._0024Sib().ItemType);
		m_imgItem.sprite = AssetUtility.GetSprite(itemUIInfo.m_icon);
		m_txtCount.text = p1._0024Sib().Count.ToString();
		m_txtItemName.text = itemUIInfo.m_name;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1._0024Sib().ItemType != ItemType.ItemType_Currency)
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024Sud(p1._0024Sib().ItemId, p1._0024Sib().ItemType).ToString();
		}
		else
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024ckD((CurrencyType)p1._0024Sib().ItemId).ToString();
		}
		if (flag)
		{
			int p3 = ((p1._0024aIb() > 0) ? (p1._0024aIb() - p1._0024Zib()) : int.MaxValue);
			m_itemInputBuyCtrl.Show(p3, itemUIInfo, p2);
		}
		else
		{
			m_itemBuyCtrl.Show(p1, itemUIInfo, p2);
		}
	}

	public void OnClose(Action p1)
	{
		m_commonUIState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			p1();
		});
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
}
