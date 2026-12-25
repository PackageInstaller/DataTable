using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenPvpSelectCardGroupUIController : UIControllerBase
{
	private const string CardGroupItemPoolName = "CardGroupItemPoolName";

	private SouShenPVPCardGroupSelectType m_groupType;

	private int m_selectGroupId;

	private List<int> m_cardGroupList;

	public Action<int> EventOnCardGroupItemClick;

	public Action EventOnCardGroupItemFill;

	private bool m_hasCardGroup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./TopGroup/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tabStateCtrl;

	[AutoBind("./LeftScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./LeftScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./LeftScrollView/Prefab/CardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardGroupItem;

	[AutoBind("./LeftScrollView/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardGroupItemRoot;

	[AutoBind("./CloseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_showButton;

	[AutoBind("./TopGroup/ButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_cardGroupItem);
		GameObjectUtility.AddControllerToGameObject<SouShenPvpSelectCardGroupItemUIController>(m_cardGroupItem);
		m_easyObjectPool.GetPoolInfoByName("CardGroupItemPoolName").prefab = m_cardGroupItem;
		m_cardGroupItem.SetActiveSafely(p2: false);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_cardGroupItem.SetActiveSafely(p2: false);
		m_cardGroupItemRoot.SetActiveSafely(p2: false);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("CardGroupItemPoolName" != p1))
		{
			SouShenPvpSelectCardGroupItemUIController component = p2.GetComponent<SouShenPvpSelectCardGroupItemUIController>();
			component.Init();
			component.EventOnCardGroupItemClick = (Action<int>)Delegate.Combine(component.EventOnCardGroupItemClick, new Action<int>(OnCardGroupItemClick));
			component.RegisterItemNeedFillEvent(OnCardGroupItemFill);
		}
	}

	public void ShowOrHidePanel(bool p1, bool p2)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string p3;
		if (p1)
		{
			p3 = (m_hasCardGroup ? "Normal" : "None");
		}
		else
		{
			p3 = "Close";
		}
		mainStateCtrl.SetToUIStateExtra(p3, p2);
	}

	public void RefreshPanelState()
	{
		UIStateDesc currentUIState = m_mainStateCtrl.GetCurrentUIState();
		if (currentUIState != null && !(currentUIState.StateName == "Close"))
		{
			m_mainStateCtrl.SetToUIStateExtra(m_hasCardGroup ? "Normal" : "None", p2: true);
		}
	}

	public void UpdateCardGroupList(SouShenPVPCardGroupSelectType p1, List<int> p2, int p3, bool p4, bool p5)
	{
		m_groupType = p1;
		m_cardGroupList = p2;
		m_selectGroupId = p3;
		string empty = string.Empty;
		empty = ((p1 != SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup) ? "Default" : "GodSearchingCardGroup");
		m_tabStateCtrl.SetToUIStateExtra(empty);
		m_scrollRect.totalCount = m_cardGroupList.Count;
		int p6 = ((!p4) ? m_scrollRect.StartItemIndex : (m_cardGroupList.Contains(p3) ? Mathf.Min(Mathf.Max(0, m_cardGroupList.Count - 4), m_cardGroupList.IndexOf(p3)) : 0));
		m_scrollRect.RefillCells(p6, p4);
		m_hasCardGroup = p2.Count > 0;
		m_closeButton.SetActiveSafely(p5);
	}

	public void SetSelectItemPopState(bool p1, int p2)
	{
		bool flag = m_groupType == SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ServerSelectPreCardGroup;
		foreach (GameObject item in m_scrollRect.GetActiveGameObjectListInContext())
		{
			SouShenPvpSelectCardGroupItemUIController component = item.GetComponent<SouShenPvpSelectCardGroupItemUIController>();
			if (!(component != null))
			{
				continue;
			}
			CommonUIStateController popStateCtrl = component.m_popStateCtrl;
			string p3;
			if (component.GroupId != p2)
			{
				p3 = "Normal";
			}
			else
			{
				p3 = (p1 ? "Pop" : "Normal");
			}
			popStateCtrl.SetToUIStateExtra(p3);
			if (flag)
			{
				if ((component.GroupId == m_selectGroupId) & p1)
				{
					component.m_selectStateCtrl.SetToUIStateExtra("HightLight");
				}
				else
				{
					component.m_selectStateCtrl.SetToUIStateExtra("Normal");
				}
			}
		}
	}

	private void OnCardGroupItemFill(UIControllerBase p1)
	{
		SouShenPvpSelectCardGroupItemUIController souShenPvpSelectCardGroupItemUIController = p1 as SouShenPvpSelectCardGroupItemUIController;
		if (!(souShenPvpSelectCardGroupItemUIController != null))
		{
			return;
		}
		int index = souShenPvpSelectCardGroupItemUIController.GetIndex();
		if (m_cardGroupList != null && m_cardGroupList.IsIndexValid(index))
		{
			souShenPvpSelectCardGroupItemUIController.UpdateItem(m_groupType, m_cardGroupList.get_Item(index), m_selectGroupId);
			if (EventOnCardGroupItemFill != null)
			{
				EventOnCardGroupItemFill();
			}
		}
	}

	private void OnCardGroupItemClick(int p1)
	{
		if (EventOnCardGroupItemClick != null)
		{
			EventOnCardGroupItemClick(p1);
		}
	}
}
