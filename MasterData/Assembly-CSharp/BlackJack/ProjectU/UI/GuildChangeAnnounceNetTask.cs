using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildChangeAnnounceNetTask : NetWorkTaskBase
{
	private string m_announce;

	public GuildChangeAnnounceNetTask(string _1)
	{
		m_announce = _1;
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

	private void OnGuildAnnounceModifyAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
