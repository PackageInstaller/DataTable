using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildRefuseAllReqNetTask : NetWorkTaskBase
{
	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag2 = false;
		if (projectUPlayerContext != null)
		{
			flag2 = projectUPlayerContext.SendGuildRefuseAllApplyReq();
		}
		return flag & flag2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildRefuseAllApplyAck += OnGuildRefuseAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildRefuseAllApplyAck -= OnGuildRefuseAck;
		}
	}

	protected void OnGuildRefuseAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
