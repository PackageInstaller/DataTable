using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildSendInviteNetWork : NetWorkTaskBase
{
	private string m_targetUserId;

	public GuildSendInviteNetWork(string _1)
		: base(10f, true, false)
	{
		m_targetUserId = _1;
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

	private void OnGuildSendInviteAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
