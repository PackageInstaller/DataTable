using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildCreateReqNetTask : NetWorkTaskBase
{
	private string m_name;

	private string m_announce;

	private bool m_bAutoJoin;

	public GuildCreateReqNetTask(string _1, string _1, bool _1)
	{
		m_name = _1;
		m_announce = _1;
		m_bAutoJoin = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildCreateAck += OnGuildCreateResult;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildCreateAck -= OnGuildCreateResult;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildCreateReq(m_name, m_announce, m_bAutoJoin);
		}
		return flag;
	}

	private void OnGuildCreateResult(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
