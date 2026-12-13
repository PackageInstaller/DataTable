using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LoginUIQueueUIController : UIControllerBase
{
	public enum E_QUEUE_STATE
	{
		E_INIT,
		E_WAITQUEUE,
		E_SELECTSERVER
	}

	public E_QUEUE_STATE meState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ButtonGroup/ServerButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_serverBtn;

	[AutoBind("./Detail/ButtonGroup/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_cancelBtn;

	[AutoBind("./Detail/TextGroup/ServerGroup/ServerName", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_serverText;

	[AutoBind("./Detail/TextGroup/TimeGroup/TimeNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	[AutoBind("./Detail/TextGroup/TextGroup/PlayerNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_playerNumText;

	public Action m_actionOnServerBtnClicked;

	public Action m_actionOnCancelBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_cancelBtn", OnCancelButtonClick);
		SetButtonClickListener("m_serverBtn", OnServerButtonClick);
		Singleton<EventManager>.Instance._0024MNb(EventID.LOGIN_QUEUE_CANCEL_SUCCESS, OnCancelQueue);
		Singleton<EventManager>.Instance._0024MNb(EventID.LOGIN_QUEUE_QUERY_WAITING, OnWaitQueue);
		Singleton<EventManager>.Instance._0024MNb(EventID.LOGIN_QUEUE_RETURN_SELECTSERVER, OnReturnSelectServer);
	}

	public override void Clear()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.LOGIN_QUEUE_CANCEL_SUCCESS, OnCancelQueue);
		Singleton<EventManager>.Instance._0024pNb(EventID.LOGIN_QUEUE_QUERY_WAITING, OnWaitQueue);
		Singleton<EventManager>.Instance._0024pNb(EventID.LOGIN_QUEUE_RETURN_SELECTSERVER, OnReturnSelectServer);
		base.Clear();
	}

	public void OnCancelQueue()
	{
		Show(_1: false);
		meState = E_QUEUE_STATE.E_INIT;
	}

	public void OnOpenServerList()
	{
		Show(_1: false);
		meState = E_QUEUE_STATE.E_SELECTSERVER;
	}

	public void OnWaitQueue()
	{
		if (meState == E_QUEUE_STATE.E_INIT)
		{
			if (!gameObject.activeInHierarchy)
			{
				Show(_1: true);
				Refresh();
			}
			meState = E_QUEUE_STATE.E_WAITQUEUE;
		}
		else if (meState == E_QUEUE_STATE.E_WAITQUEUE)
		{
			Refresh();
		}
	}

	public void OnReturnSelectServer()
	{
		meState = E_QUEUE_STATE.E_WAITQUEUE;
		Show(_1: true);
		Refresh();
	}

	private void OnCancelButtonClick(UIControllerBase _1)
	{
		if (m_actionOnCancelBtnClicked != null)
		{
			m_actionOnCancelBtnClicked();
			OnCancelQueue();
		}
	}

	private void OnServerButtonClick(UIControllerBase _1)
	{
		if (m_actionOnServerBtnClicked != null)
		{
			m_actionOnServerBtnClicked();
			OnOpenServerList();
		}
	}

	public void Show(bool _1)
	{
		gameObject.SetActiveSafely(_1);
	}

	public void Refresh()
	{
		m_serverText.text = LoginQueueTask._0024Jvb()._0024mvb().ToString();
		string text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_UnitMinute);
		m_timeText.text = LoginQueueTask._0024Jvb()._0024Lvb() + text;
		m_playerNumText.text = LoginQueueTask._0024Jvb()._0024lvb().ToString();
	}
}
