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

	public void UpdateView(List<ILBProcessingDelegateMissionBase> _1, List<WaitCooperateDelegateMissionInfo> _1, bool _1)
	{
		m_pool.ReleaseAll();
		foreach (ILBProcessingDelegateMissionBase item in _1)
		{
			if (item._0024HlD() && item._0024ElD() != null && item._0024ElD().Type != DelegateType.DelegateType_Assist)
			{
				m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item);
			}
		}
		foreach (ILBProcessingDelegateMissionBase item2 in _1)
		{
			if (!item2._0024HlD() && item2._0024ElD() != null && item2._0024ElD().Type != DelegateType.DelegateType_Assist)
			{
				m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item2);
			}
		}
		foreach (ILBProcessingDelegateMissionBase item3 in _1)
		{
			if (item3._0024ElD() != null && item3._0024ElD().Type == DelegateType.DelegateType_Assist)
			{
				m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item3);
			}
		}
		foreach (WaitCooperateDelegateMissionInfo item4 in _1)
		{
			m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item4);
		}
		bool flag = true;
		foreach (PendingDelegateMissionInfo item5 in GameStaticVar.gamePlayer._0024ClD())
		{
			m_pool.FetchComponent<DelegateDispatchDetailItemUIController>().UpdateView(item5, flag);
			flag = false;
		}
		if (_1)
		{
			m_scrollRect.verticalNormalizedPosition = 1f;
		}
		if (DelegateUIUtility.GetStashMissionSlotCount() > 0)
		{
			m_progressDetailCtrl.SetActiveSafely(_1: true);
			m_progressDetailCtrl.UpdateView();
		}
		else
		{
			m_progressDetailCtrl.SetActiveSafely(_1: false);
		}
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	public void PlayClose(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		DelegateDispatchDetailItemUIController delegateDispatchDetailItemUIController = GameObjectUtility.AddControllerToGameObject<DelegateDispatchDetailItemUIController>(_1.obj);
		delegateDispatchDetailItemUIController.actionOnBackBtnClicked = OnItemCtrlBackBtnClicked;
		delegateDispatchDetailItemUIController.actionOnShareBtnClicked = OnItemCtrlShareBtnClicked;
		delegateDispatchDetailItemUIController.actionOnMoveUpBtnClicked = OnItemCtrlMoveUpBtnClicked;
		_1.AddComponent(delegateDispatchDetailItemUIController);
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private void OnItemCtrlBackBtnClicked(int _1)
	{
		if (actionOnItemCtrlBackBtnClicked != null)
		{
			actionOnItemCtrlBackBtnClicked(_1);
		}
	}

	private void OnItemCtrlShareBtnClicked(int _1)
	{
		if (actionOnItemCtrlShareBtnClicked != null)
		{
			actionOnItemCtrlShareBtnClicked(_1);
		}
	}

	private void OnItemCtrlMoveUpBtnClicked(int _1)
	{
		if (actionOnItemCtrlMoveUpBtnClicked != null)
		{
			actionOnItemCtrlMoveUpBtnClicked(_1);
		}
	}
}
