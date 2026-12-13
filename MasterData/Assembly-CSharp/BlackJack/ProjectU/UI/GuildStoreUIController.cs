using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildStoreUIController : UIControllerBase
{
	public Func<int, int, bool> m_onBuyConfirm;

	private List<FixedStoreItem> m_itemList;

	private PlayerCurrencyUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_canvasGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ItemList/NormalScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollview;

	[AutoBind("./ItemList/NormalScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_scrollpool;

	[AutoBind("./ItemList/StoreItem", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_scrollprefab;

	[AutoBind("./PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	public event Action EventOnCloseBtnClick;

	public event Action<FixedStoreItem> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_backButton.onClick.AddListener(OnBackBtnClick);
		GameObjectUtility.AddControllerToGameObject<StoreWareUICtrl_Gold>(m_scrollpool.poolInfo[0].prefab);
		GameObjectUtility.AddControllerToGameObject<GuildStoreItemUIController>(m_scrollpool.poolInfo[0].prefab);
		m_scrollpool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_scrollpool.CreatePools();
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_playerCurrency);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Reputation, ShowCurrencyType.Crystal);
	}

	public override void Clear()
	{
		m_currencyCtrl.Clear();
		base.Clear();
	}

	public void Close()
	{
		GuildUIUtil.SetCanvasGroupState(m_canvasGroup, false, true);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GuildStoreItemUIController component = _1.GetComponent<GuildStoreItemUIController>();
		component.Init(component);
		component.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnUIItemNeedFill));
		component.EventOnUIItemClick = (Action<UIControllerBase>)Delegate.Combine(component.EventOnUIItemClick, new Action<UIControllerBase>(OnUIItemClick));
	}

	private void OnUIItemNeedFill(UIControllerBase _1)
	{
		GuildStoreItemUIController guildStoreItemUIController = _1 as GuildStoreItemUIController;
		FixedStoreItem fixedStoreItem = ((m_itemList != null && m_itemList.Count > guildStoreItemUIController.ItemIndex) ? m_itemList.get_Item(guildStoreItemUIController.ItemIndex) : null);
		guildStoreItemUIController.UpdateItemInfo(fixedStoreItem);
	}

	private void OnUIItemClick(UIControllerBase _1)
	{
		GuildStoreItemUIController guildStoreItemUIController = _1 as GuildStoreItemUIController;
		FixedStoreItem obj = ((m_itemList != null && m_itemList.Count > guildStoreItemUIController.ItemIndex) ? m_itemList.get_Item(guildStoreItemUIController.ItemIndex) : null);
		if (EventOnItemClick != null)
		{
			EventOnItemClick(obj);
		}
	}

	private void OnBackBtnClick()
	{
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick();
		}
	}
}
