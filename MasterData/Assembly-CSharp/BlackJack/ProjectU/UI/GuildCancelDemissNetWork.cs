using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildCancelDemissNetWork : NetWorkTaskBase
{
	private string m_targetUserid;

	public GuildCancelDemissNetWork(string _1)
	{
		m_targetUserid = _1;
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

	private void OnGuildCancelDemise(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
