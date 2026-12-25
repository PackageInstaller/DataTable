using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildSendInviteDeclineNetWork : NetWorkTaskBase
{
	private ulong m_targetGuildId;

	public GuildSendInviteDeclineNetWork(ulong p1)
		: base(10f, p2: true, p3: false)
	{
		m_targetGuildId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildInviteDeclineAck += OnGuildInviteDeclineAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildInviteDeclineAck -= OnGuildInviteDeclineAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildInviteDeclinetReq(m_targetGuildId);
		}
		return flag;
	}

	private void OnGuildInviteDeclineAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
