using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ActivityItemExchangeItemUIController : UIControllerBase
{
	public enum RewardState
	{
		Locked,
		UnLocked,
		CanChange,
		Changed
	}

	public delegate bool CustomCanBuyCheck(ExchangeStoreItem _1, int _1, out string _1);

	public StoreId m_storeId;

	private CommonItemIconUIController m_exchangeItemCtrl;

	private readonly List<CommonItemIconUIController> m_items = new List<CommonItemIconUIController>();

	private CustomCanBuyCheck m_customCanBuyCheck;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.Active, false)]
	public Transform m_itemDummy1;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.Active, false)]
	public Transform m_itemDummy2;

	[AutoBind("./ItemDummy3", AutoBindAttribute.InitState.Active, false)]
	public Transform m_itemDummy3;

	[AutoBind("./ItemDummy4", AutoBindAttribute.InitState.Active, false)]
	public Transform m_itemDummy4;

	[AutoBind("./RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightGroup;

	[AutoBind("./RightGroup/ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_exchangeButton;

	[AutoBind("./RightGroup/AmountGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_amountText;

	[AutoBind("./Notice", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_notice;

	[AutoBind("./Notice/Pattern/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noticeText;

	public ExchangeStoreItem ExchangeStoreItem { get; private set; }

	public ConfigDataExchangeStoreItemInfo ConfExchangeItemInfo { get; protected set; }

	public event Action<ActivityItemExchangeItemUIController> EventOnExchange;

	public void ShowItem(ExchangeStoreItem _1, StoreId _1, CustomCanBuyCheck _1 = null)
	{
		ExchangeStoreItem = _1;
		ConfExchangeItemInfo = _1._0024Hhb();
		m_storeId = _1;
		ShowItems();
		ShowBtnState(_1);
		StrangeMazeUtil.AddExchangeItemNew(_1, _1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_exchangeItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy1));
		m_exchangeItemCtrl.RegisterDefaultItemClick();
		if (m_items.Count == 0)
		{
			m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy2)));
			m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy3)));
			m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy4)));
			m_items.ForEach((CommonItemIconUIController commonItemIconUIController) =>
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			});
			m_items.ForEach((CommonItemIconUIController commonItemIconUIController) =>
			{
				commonItemIconUIController.SetActiveSafely(_1: false);
			});
		}
		m_exchangeButton.onClick.AddListener(OnExchangeBtnCb);
	}

	private void ShowItems()
	{
		m_exchangeItemCtrl.SetItemInfo(ConfExchangeItemInfo.ItemType, ConfExchangeItemInfo.ItemId, ConfExchangeItemInfo.Count.ToString());
		for (int i = 0; i < m_items.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_items.get_Item(i);
			if (i < ConfExchangeItemInfo.NeedItems.Count)
			{
				commonItemIconUIController.SetItemInfo(ConfExchangeItemInfo.NeedItems.get_Item(i));
				commonItemIconUIController.SetActiveSafely(_1: true);
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(_1: false);
			}
		}
	}

	private void ShowBtnState(CustomCanBuyCheck _1 = null)
	{
		m_customCanBuyCheck = _1;
		m_notice.SetActiveSafely(_1: false);
		int playerBuyMinLevel = ConfExchangeItemInfo.PlayerBuyMinLevel;
		int num = GameStaticVar.gamePlayer._0024uiD();
		if (ExchangeStoreItem._0024ohb() != StoreItemUnlockType.StoreItemUnlockType_None || num < playerBuyMinLevel)
		{
			m_rightGroup.SetActiveSafely(_1: false);
			ShowLockState();
			return;
		}
		if (ExchangeStoreItem._0024Lhb())
		{
			m_rightGroup.SetToUIStateExtra("Exchanged");
			return;
		}
		int _2 = 0;
		ExchangeStoreItem _3 = ExchangeStoreItem;
		bool flag = GameStaticVar.gamePlayer._0024SsD((int)m_storeId, ExchangeStoreItem._0024hhb(), 1, out _3, out _2);
		if (_1 != null)
		{
			flag &= _1(ExchangeStoreItem, 1, out var _);
		}
		m_rightGroup.SetToUIStateExtra(flag ? "Normal" : "Disable");
		m_amountText.text = ExchangeStoreItem._0024jhb() + "/" + ExchangeStoreItem._0024Jhb();
	}

	private void ShowLockState()
	{
		m_notice.SetActiveSafely(_1: true);
		int playerBuyMinLevel = ConfExchangeItemInfo.PlayerBuyMinLevel;
		int num = GameStaticVar.gamePlayer._0024uiD();
		string empty = string.Empty;
		empty = ((num >= playerBuyMinLevel) ? ConfExchangeItemInfo.StoreItemTip : string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ExchangeStoreTip1), playerBuyMinLevel));
		m_noticeText.text = empty;
	}

	private void OnExchangeBtnCb()
	{
		if (m_customCanBuyCheck != null && !m_customCanBuyCheck(ExchangeStoreItem, 1, out var ))
		{
			TipWindowUITask.ShowTipWindow();
		}
		else if (EventOnExchange != null)
		{
			EventOnExchange(this);
		}
	}
}
