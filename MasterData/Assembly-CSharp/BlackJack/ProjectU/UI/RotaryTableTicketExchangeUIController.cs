using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RotaryTableTicketExchangeUIController : UIControllerBase
{
	public Action EventOnCurrencyChange;

	private int m_storeId;

	private List<ExchangeStoreItem> m_itemDataList = new List<ExchangeStoreItem>();

	private List<RotaryTableTicketExchangeItemController> m_itemUIList = new List<RotaryTableTicketExchangeItemController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGBtn;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./Detail/ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_contentTrans;

	[AutoBind("./Detail/ListScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemPrefabObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public override void Clear()
	{
		base.Clear();
		m_itemDataList.Clear();
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(bool p1 = true)
	{
		UpdateItemDataList();
		RefreshItemUIList(p1);
	}

	private void UpdateItemDataList()
	{
		m_itemDataList.Clear();
		m_itemDataList = RotaryTableUtils.GetStoreItemList(out m_storeId);
		if (m_itemDataList != null && m_itemDataList.Count > 0)
		{
			m_itemDataList.Sort(ItemSortor);
		}
	}

	private int ItemSortor(ExchangeStoreItem p1, ExchangeStoreItem p2)
	{
		return p1._0024nHb() - p2._0024nHb();
	}

	private void RefreshItemUIList(bool p1 = true)
	{
		int num = m_itemDataList.Count - m_contentTrans.childCount;
		for (int i = 0; i < num; i++)
		{
			GameObjectInstanteUtil.Instantiate(m_itemPrefabObj, m_contentTrans);
		}
		if (m_itemUIList.Count != m_contentTrans.childCount)
		{
			m_itemUIList.Clear();
			for (int j = 0; j < m_contentTrans.childCount; j++)
			{
				Transform child = m_contentTrans.GetChild(j);
				RotaryTableTicketExchangeItemController rotaryTableTicketExchangeItemController = child.GetComponent<RotaryTableTicketExchangeItemController>();
				if (rotaryTableTicketExchangeItemController == null)
				{
					rotaryTableTicketExchangeItemController = GameObjectUtility.AddControllerToGameObject<RotaryTableTicketExchangeItemController>(child.gameObject);
				}
				rotaryTableTicketExchangeItemController.EventOnExchange = OnExchange;
				m_itemUIList.Add(rotaryTableTicketExchangeItemController);
			}
		}
		int hasExchangeTicketNum = RotaryTableUtils.GetHasExchangeTicketNum();
		for (int k = 0; k < m_itemUIList.Count; k++)
		{
			m_itemUIList.get_Item(k).SetActiveSafely(k < m_itemDataList.Count);
			if (k < m_itemDataList.Count)
			{
				m_itemUIList.get_Item(k).UpdateView(m_itemDataList.get_Item(k), hasExchangeTicketNum);
			}
		}
		if (p1)
		{
			m_scrollView.verticalNormalizedPosition = 1f;
		}
	}

	private void OnExchange(ExchangeStoreItem p1)
	{
		if (p1 == null || p1._0024NHb() == null)
		{
			return;
		}
		Debug.Log("兑换" + p1._0024nHb());
		ExchangeItemBuyUITask.StartTask(p1, GetCanBuyMaxCount(p1), (int p2) =>
		{
			if (!CanExchangeStoreItem(p1, p2))
			{
				return false;
			}
			SendExchangeMsg(p1._0024nHb(), p2);
			return true;
		});
	}

	private bool CanExchangeStoreItem(ExchangeStoreItem p1, int p2)
	{
		int p3 = 0;
		bool flag = GameStaticVar.gamePlayer._0024UtD(m_storeId, p1._0024nHb(), p2, out p1, out p3);
		if (p1 != null && p1._0024uHb() == StoreItemUnlockType.StoreItemUnlockType_PrestigeLevel)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_PrestigeLevelNoReach);
		}
		else if (p1 != null && p1._0024uHb() == StoreItemUnlockType.StoreItemUnlockType_WayPointEvent)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_WayPointLock);
		}
		else if (!flag)
		{
			CommonUtility.ShowErrorCodeStringInfo(p3);
		}
		return flag;
	}

	private int GetCanBuyMaxCount(ExchangeStoreItem p1)
	{
		if (p1 == null || p1._0024NHb() == null)
		{
			return 0;
		}
		RepeatedField<ItemInfo> needItems = p1._0024NHb().NeedItems;
		if (needItems == null || needItems.Count == 0)
		{
			return 0;
		}
		int a = ((p1._0024PHb() > 0) ? p1._0024PHb() : int.MaxValue);
		a = Mathf.Min(a, p1._0024qHb());
		for (int i = 0; i < needItems.Count; i++)
		{
			if (needItems.get_Item(i).Count > 0)
			{
				long num = BagUtilty.GetItemNum(needItems.get_Item(i).ItemId, needItems.get_Item(i).ItemType) / needItems.get_Item(i).Count;
				if (a > num)
				{
					a = (int)num;
				}
			}
		}
		return a;
	}

	private void SendExchangeMsg(int p1, int p2)
	{
		ActivityItemExchangeNetTask activityItemExchangeNetTask = new ActivityItemExchangeNetTask(m_storeId, p1, p2);
		activityItemExchangeNetTask.EventOnStop += (Task task) =>
		{
			if (task is ActivityItemExchangeNetTask { IsNetworkError: false } activityItemExchangeNetTask2)
			{
				if (activityItemExchangeNetTask2.Result == 0)
				{
					ShowRewardUITask.StartUITask(activityItemExchangeNetTask2.m_bagItems);
					RefreshView(p1: false);
					if (EventOnCurrencyChange != null)
					{
						EventOnCurrencyChange();
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(activityItemExchangeNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("ActivityItemExchangeNetTask is Network Error");
			}
		};
		activityItemExchangeNetTask.Start();
	}
}
