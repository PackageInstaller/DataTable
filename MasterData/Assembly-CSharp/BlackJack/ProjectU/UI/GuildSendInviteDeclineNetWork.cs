using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildSendInviteDeclineNetWork : NetWorkTaskBase
{
	private ulong m_targetGuildId;

	public GuildSendInviteDeclineNetWork(ulong _1)
		: base(10f, true, false)
	{
		m_targetGuildId = _1;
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

	private void OnGuildInviteDeclineAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
