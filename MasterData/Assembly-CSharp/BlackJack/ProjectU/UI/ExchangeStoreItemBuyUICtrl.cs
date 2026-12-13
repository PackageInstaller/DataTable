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
		m_ChestDes.SetActiveSafely(_1: false);
		m_MonthCardDes.SetActiveSafely(_1: false);
		m_itemInputBuyCtrl.SetButtonClickListener("m_btnCancel", delegate
		{
			if (OnCloseTask != null)
			{
				OnCloseTask();
			}
		});
		m_itemBuyCtrl.SetButtonClickListener("m_btnBuy", OnItemOrMonthCardBuy);
		m_itemInputBuyCtrl.OnBuyOperation = OnBuy;
	}

	public void ShowExchangeItem(ExchangeStoreItem _1, int _1)
	{
		bool flag = _1._0024khb() > 0;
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
		ItemUIInfo itemUIInfo = UIUtility.GetItemUIInfo(_1._0024ihb().ItemId, _1._0024ihb().ItemType);
		m_imgItem.sprite = AssetUtility.GetSprite(itemUIInfo.m_icon);
		m_txtCount.text = _1._0024ihb().Count.ToString();
		m_txtItemName.text = itemUIInfo.m_name;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1._0024ihb().ItemType != ItemType.ItemType_Currency)
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024Qtd(_1._0024ihb().ItemId, _1._0024ihb().ItemType).ToString();
		}
		else
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024ajD((CurrencyType)_1._0024ihb().ItemId).ToString();
		}
		if (flag)
		{
			int num = ((_1._0024Jhb() > 0) ? (_1._0024Jhb() - _1._0024jhb()) : int.MaxValue);
			m_itemInputBuyCtrl.Show(num, itemUIInfo, _1);
		}
		else
		{
			m_itemBuyCtrl.Show(_1, itemUIInfo, _1);
		}
	}

	public void ShowExchangeItem(FixedStoreItem _1, int _1)
	{
		bool flag = _1._0024UHb() > 0;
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
		ItemUIInfo itemUIInfo = UIUtility.GetItemUIInfo(_1._0024MHb().ItemId, _1._0024MHb().ItemType);
		m_imgItem.sprite = AssetUtility.GetSprite(itemUIInfo.m_icon);
		m_txtCount.text = _1._0024MHb().Count.ToString();
		m_txtItemName.text = itemUIInfo.m_name;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (_1._0024MHb().ItemType != ItemType.ItemType_Currency)
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024Qtd(_1._0024MHb().ItemId, _1._0024MHb().ItemType).ToString();
		}
		else
		{
			m_txtHasValue.text = projectUPlayerContext.GamePlayer._0024ajD((CurrencyType)_1._0024MHb().ItemId).ToString();
		}
		if (flag)
		{
			int num = ((_1._0024uHb() > 0) ? (_1._0024uHb() - _1._0024THb()) : int.MaxValue);
			m_itemInputBuyCtrl.Show(num, itemUIInfo, _1);
		}
		else
		{
			m_itemBuyCtrl.Show(_1, itemUIInfo, _1);
		}
	}

	public void OnClose(Action _1)
	{
		m_commonUIState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			_1();
		});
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
}
