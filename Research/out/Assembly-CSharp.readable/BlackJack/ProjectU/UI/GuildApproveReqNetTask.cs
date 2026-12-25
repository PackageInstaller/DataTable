using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildApproveReqNetTask : NetWorkTaskBase
{
	private string m_userId;

	public GuildApproveReqNetTask(string p1)
	{
		m_userId = p1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag2 = false;
		if (!string.IsNullOrEmpty(m_userId) && projectUPlayerContext != null)
		{
			flag2 = projectUPlayerContext.SendGuildApproveApplyReq(m_userId);
		}
		return flag & flag2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildApproveApplyAck += OnGuildApproveAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildApproveApplyAck -= OnGuildApproveAck;
		}
	}

	protected void OnGuildApproveAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
