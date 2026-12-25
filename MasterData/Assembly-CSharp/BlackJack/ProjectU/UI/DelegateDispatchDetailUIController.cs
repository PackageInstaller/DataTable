using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateDispatchDetailUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn2;

	[AutoBind("./Detail/ScrollRect", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./Detail/ScrollRect/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./Detail/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_progressDetailObj;

	public Action actionOnCloseBtnClicked;

	public Action<int> actionOnItemCtrlBackBtnClicked;

	public Action<int> actionOnItemCtrlShareBtnClicked;

	public Action<int> actionOnItemCtrlMoveUpBtnClicked;

	private DelegateProgressDetailUIController m_progressDetailCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_closeBtn2.onClick.AddListener(OnCloseBtnClicked);
		m_pool.Init(OnItemInit);
		m_progressDetailCtrl = GameObjectUtility.AddControllerToGameObject<DelegateProgressDetailUIController>(m_progressDetailObj);
	}

	public void UpdateView(List<ILBProcessingDelegateMissionBase> p1, List<WaitCooperateDelegateMissionInfo> p2, bool p3)
	{
		m_pool.ReleaseAll();
		foreach (ILBProcessingDelegateMissionBase item in p1)
		{
			if (item._0024ZrD() && item._0024WrD() != null && item._0024WrD().Type != DelegateType.DelegateType_Assist)
			{
				m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item);
			}
		}
		foreach (ILBProcessingDelegateMissionBase item2 in p1)
		{
			if (!item2._0024ZrD() && item2._0024WrD() != null && item2._0024WrD().Type != DelegateType.DelegateType_Assist)
			{
				m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item2);
			}
		}
		foreach (ILBProcessingDelegateMissionBase item3 in p1)
		{
			if (item3._0024WrD() != null && item3._0024WrD().Type == DelegateType.DelegateType_Assist)
			{
				m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item3);
			}
		}
		foreach (WaitCooperateDelegateMissionInfo item4 in p2)
		{
			m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item4);
		}
		bool p4 = true;
		foreach (PendingDelegateMissionInfo item5 in GameStaticVar.gamePlayer._0024UrD())
		{
			m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item5, p4);
			p4 = false;
		}
		if (p3)
		{
			m_scrollRect.verticalNormalizedPosition = 1f;
		}
		if (DelegateUIUtility.GetStashMissionSlotCount() > 0)
		{
			m_progressDetailCtrl.SetActiveSafely(p2: true);
			m_progressDetailCtrl.UpdateView();
		}
		else
		{
			m_progressDetailCtrl.SetActiveSafely(p2: false);
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		DelegateDispatchDetailItemUIController delegateDispatchDetailItemUIController = GameObjectUtility.AddControllerToGameObject<DelegateDispatchDetailItemUIController>(p1.obj);
		delegateDispatchDetailItemUIController.actionOnBackBtnClicked = OnItemCtrlBackBtnClicked;
		delegateDispatchDetailItemUIController.actionOnShareBtnClicked = OnItemCtrlShareBtnClicked;
		delegateDispatchDetailItemUIController.actionOnMoveUpBtnClicked = OnItemCtrlMoveUpBtnClicked;
		p1.AddComponent(delegateDispatchDetailItemUIController);
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private void OnItemCtrlBackBtnClicked(int p1)
	{
		if (actionOnItemCtrlBackBtnClicked != null)
		{
			actionOnItemCtrlBackBtnClicked(p1);
		}
	}

	private void OnItemCtrlShareBtnClicked(int p1)
	{
		if (actionOnItemCtrlShareBtnClicked != null)
		{
			actionOnItemCtrlShareBtnClicked(p1);
		}
	}

	private void OnItemCtrlMoveUpBtnClicked(int p1)
	{
		if (actionOnItemCtrlMoveUpBtnClicked != null)
		{
			actionOnItemCtrlMoveUpBtnClicked(p1);
		}
	}
}
