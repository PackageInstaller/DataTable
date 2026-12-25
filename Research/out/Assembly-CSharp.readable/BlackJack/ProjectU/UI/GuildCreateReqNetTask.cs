using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildCreateReqNetTask : NetWorkTaskBase
{
	private string m_name;

	private string m_announce;

	private bool m_bAutoJoin;

	public GuildCreateReqNetTask(string p1, string p2, bool p3)
	{
		m_name = p1;
		m_announce = p2;
		m_bAutoJoin = p3;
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

	private void OnGuildCreateResult(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
