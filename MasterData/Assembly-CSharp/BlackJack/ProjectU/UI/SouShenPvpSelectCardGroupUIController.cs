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
		m_cardGroupItem.SetActiveSafely(_1: false);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_cardGroupItem.SetActiveSafely(_1: false);
		m_cardGroupItemRoot.SetActiveSafely(_1: false);
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("CardGroupItemPoolName" != _1))
		{
			SouShenPvpSelectCardGroupItemUIController component = _1.GetComponent<SouShenPvpSelectCardGroupItemUIController>();
			component.Init();
			component.EventOnCardGroupItemClick = (Action<int>)Delegate.Combine(component.EventOnCardGroupItemClick, new Action<int>(OnCardGroupItemClick));
			component.RegisterItemNeedFillEvent(OnCardGroupItemFill);
		}
	}

	public void ShowOrHidePanel(bool _1, bool _1)
	{
		CommonUIStateController mainStateCtrl = m_mainStateCtrl;
		string text;
		if (_1)
		{
			text = (m_hasCardGroup ? "Normal" : "None");
		}
		else
		{
			text = "Close";
		}
		mainStateCtrl.SetToUIStateExtra(text, _1);
	}

	public void RefreshPanelState()
	{
		UIStateDesc currentUIState = m_mainStateCtrl.GetCurrentUIState();
		if (currentUIState != null && !(currentUIState.StateName == "Close"))
		{
			m_mainStateCtrl.SetToUIStateExtra(m_hasCardGroup ? "Normal" : "None", true);
		}
	}

	public void UpdateCardGroupList(SouShenPVPCardGroupSelectType _1, List<int> _1, int _1, bool _1, bool _1)
	{
		m_groupType = _1;
		m_cardGroupList = _1;
		m_selectGroupId = _1;
		string empty = string.Empty;
		empty = ((_1 != SouShenPVPCardGroupSelectType.SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup) ? "Default" : "GodSearchingCardGroup");
		m_tabStateCtrl.SetToUIStateExtra(empty);
		m_scrollRect.totalCount = m_cardGroupList.Count;
		int num = ((!_1) ? m_scrollRect.StartItemIndex : (m_cardGroupList.Contains(_1) ? Mathf.Min(Mathf.Max(0, m_cardGroupList.Count - 4), m_cardGroupList.IndexOf(_1)) : 0));
		m_scrollRect.RefillCells(num, _1);
		m_hasCardGroup = _1.Count > 0;
		m_closeButton.SetActiveSafely(_1);
	}

	public void SetSelectItemPopState(bool _1, int _1)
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
			string text;
			if (component.GroupId != _1)
			{
				text = "Normal";
			}
			else
			{
				text = (_1 ? "Pop" : "Normal");
			}
			popStateCtrl.SetToUIStateExtra(text);
			if (flag)
			{
				if ((component.GroupId == m_selectGroupId) & _1)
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

	private void OnCardGroupItemFill(UIControllerBase _1)
	{
		SouShenPvpSelectCardGroupItemUIController souShenPvpSelectCardGroupItemUIController = _1 as SouShenPvpSelectCardGroupItemUIController;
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

	private void OnCardGroupItemClick(int _1)
	{
		if (EventOnCardGroupItemClick != null)
		{
			EventOnCardGroupItemClick(_1);
		}
	}
}
