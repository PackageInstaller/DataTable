using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildRefuseReqNetTask : NetWorkTaskBase
{
	private string m_userId;

	public GuildRefuseReqNetTask(string p1)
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
			flag2 = projectUPlayerContext.SendGuildRefuseApplyReq(m_userId);
		}
		return flag & flag2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildRefuseApplyAck += OnGuildRefuseAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildRefuseApplyAck -= OnGuildRefuseAck;
		}
	}

	protected void OnGuildRefuseAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
