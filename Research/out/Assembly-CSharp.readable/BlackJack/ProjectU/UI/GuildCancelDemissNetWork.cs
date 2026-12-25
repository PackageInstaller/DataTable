using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildCancelDemissNetWork : NetWorkTaskBase
{
	private string m_targetUserid;

	public GuildCancelDemissNetWork(string p1)
	{
		m_targetUserid = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildCancelDemiseAck += OnGuildCancelDemise;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildCancelDemiseAck -= OnGuildCancelDemise;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildCancelDemiseReq(m_targetUserid);
		}
		return flag;
	}

	private void OnGuildCancelDemise(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
