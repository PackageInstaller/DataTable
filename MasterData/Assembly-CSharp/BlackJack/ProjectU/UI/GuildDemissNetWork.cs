using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildDemissNetWork : NetWorkTaskBase
{
	private string m_targetUserid;

	public GuildDemissNetWork(string _1)
	{
		m_targetUserid = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildDemiseAck += OnGuildDemise;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildDemiseAck -= OnGuildDemise;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.SendGuildDemiseReq(m_targetUserid);
		}
		return result;
	}

	private void OnGuildDemise(int _1, string _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
