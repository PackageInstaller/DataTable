using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildChangeAnnounceNetTask : NetWorkTaskBase
{
	private string m_announce;

	public GuildChangeAnnounceNetTask(string p1)
	{
		m_announce = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildAnnounceModifyAck += OnGuildAnnounceModifyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildAnnounceModifyAck -= OnGuildAnnounceModifyAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.SendGuildAnnounceModifyReq(m_announce);
		}
		return result;
	}

	private void OnGuildAnnounceModifyAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
