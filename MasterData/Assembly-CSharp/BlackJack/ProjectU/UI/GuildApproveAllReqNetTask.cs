using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildApproveAllReqNetTask : NetWorkTaskBase
{
	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag2 = false;
		if (projectUPlayerContext != null)
		{
			flag2 = projectUPlayerContext.SendGuildApproveAllApplyReq();
		}
		return flag & flag2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildApproveAllApplyAck += OnGuildApproveAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildApproveAllApplyAck -= OnGuildApproveAck;
		}
	}

	protected void OnGuildApproveAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
