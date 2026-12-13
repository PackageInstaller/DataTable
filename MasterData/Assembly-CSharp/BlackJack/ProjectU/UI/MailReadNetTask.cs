using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class MailReadNetTask : NetWorkTaskBase
{
	public ulong m_instanceID;

	public MailReadNetTask(ulong _1)
	{
		m_instanceID = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnMailReadAck += OnMailReadAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnMailReadAck -= OnMailReadAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendMailReadReq(m_instanceID);
	}

	private void OnMailReadAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
