using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FriendServerListUIController : UIControllerBase
{
	private GameObjectPool<FriendServerItemUIController> m_itemPool = new GameObjectPool<FriendServerItemUIController>();

	public GameObject m_serverItemGameObject;

	[AutoBind("./Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_serverListGroup;

	public event Action<LoginUIServerInfo.ServerInfo> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void ShowServerInfo(GameObject p1)
	{
		m_serverItemGameObject = p1;
		m_itemPool.Setup(m_serverItemGameObject, m_serverListGroup.gameObject);
		SetServerListInfo();
	}

	private void SetServerListInfo()
	{
		m_itemPool.Deactive();
		LoginUITask.GetCurrentSelectServerInfo();
		foreach (LoginUIServerInfo.ServerInfo server in LoginUITask.ServerList)
		{
			bool p = false;
			FriendServerItemUIController friendServerItemUIController = m_itemPool.Allocate(out p);
			friendServerItemUIController.ShowView(server);
			if (p)
			{
				friendServerItemUIController.EventOnClick += CtrlOnEventOnClick;
			}
		}
		if (LoginUITask.ServerList.Count < 10)
		{
			bool p2 = false;
			m_itemPool.Allocate(out p2).ShowView(null);
		}
	}

	private void CtrlOnEventOnClick(LoginUIServerInfo.ServerInfo p1)
	{
		if (EventOnClick != null)
		{
			EventOnClick(p1);
		}
	}
}
