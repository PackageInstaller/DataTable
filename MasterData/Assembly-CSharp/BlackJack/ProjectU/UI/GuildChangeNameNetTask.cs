using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildChangeNameNetTask : NetWorkTaskBase
{
	private string m_name;

	public GuildChangeNameNetTask(string _1)
	{
		m_name = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildNameModifyAck += OnGuildNameModifyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildNameModifyAck -= OnGuildNameModifyAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.SendGuildNameModifyReq(m_name);
		}
		return result;
	}

	private void OnGuildNameModifyAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
