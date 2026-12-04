using CSnap.Core;
using Main.Client;
using Net;
using ProtoCsmsg;

namespace CSnap.Client;

public class NetMsgLockView
{
	private static NetMsgLockView m_instance = new NetMsgLockView();

	public static NetMsgLockView Instance => m_instance;

	public MSG_ID serverKey { get; private set; }

	public void OnInit()
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.AddSendListener(OnMsgSend);
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.AddDispatchListener(OnMsgDispatch);
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.AddDisconnectListener(OnDisconnected);
		serverKey = MSG_ID.MsgNone;
	}

	public void OnDestory()
	{
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.RemoveSendListener(OnMsgSend);
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.RemoveDispatchListener(OnMsgDispatch);
		CSnap.Core.MonoSingleton<NetMsgDispatcher>.Instance.RemoveDisconnectListener(OnDisconnected);
	}

	public void OnMsgSend(int id)
	{
		if (NetMsgLock.IsContainsServerKey(id))
		{
			serverKey = (MSG_ID)id;
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() <= 3)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowScreenMask(WaitPanelType.Delayed);
			}
		}
	}

	public void OnMsgDispatch(int id)
	{
		if (NetMsgLock.IsMatchServerKey((int)serverKey, id))
		{
			serverKey = MSG_ID.MsgNone;
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideScreenMask();
		}
	}

	public void OnDisconnected(TcpTransporter.EDisconnectReason reason)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideScreenMask();
	}
}
