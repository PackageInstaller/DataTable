using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildKickNetTask : NetWorkTaskBase
{
	private string m_targetUserid;

	public GuildKickNetTask(string _1)
	{
		m_targetUserid = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildKickOutAck += OnGuildKickOutAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildKickOutAck -= OnGuildKickOutAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildKickOutReq(m_targetUserid);
		}
		return flag;
	}

	private void OnGuildKickOutAck(int _1, string _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
