using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildSendInviteNetWork : NetWorkTaskBase
{
	private string m_targetUserId;

	public GuildSendInviteNetWork(string p1)
		: base(10f, p2: true, p3: false)
	{
		m_targetUserId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildSendInviteAck += OnGuildSendInviteAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildSendInviteAck -= OnGuildSendInviteAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildSendInviteReq(m_targetUserId);
		}
		return flag;
	}

	private void OnGuildSendInviteAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
