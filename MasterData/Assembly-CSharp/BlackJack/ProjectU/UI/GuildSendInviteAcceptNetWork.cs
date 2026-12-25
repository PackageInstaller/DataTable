using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildSendInviteAcceptNetWork : NetWorkTaskBase
{
	private ulong m_targetGuildId;

	public GuildSendInviteAcceptNetWork(ulong p1)
		: base(10f, p2: true, p3: false)
	{
		m_targetGuildId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildInviteAcceptAck += OnGuildInviteAcceptAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildInviteAcceptAck -= OnGuildInviteAcceptAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildInviteAcceptReq(m_targetGuildId);
		}
		return flag;
	}

	private void OnGuildInviteAcceptAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
