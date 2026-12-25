using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildDisAppointNetWork : NetWorkTaskBase
{
	private string m_targetUserid;

	public GuildDisAppointNetWork(string p1)
	{
		m_targetUserid = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildDismissAck += OnGuildDismiss;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildDismissAck -= OnGuildDismiss;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildDismissReq(m_targetUserid);
		}
		return flag;
	}

	private void OnGuildDismiss(int p1, string p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
