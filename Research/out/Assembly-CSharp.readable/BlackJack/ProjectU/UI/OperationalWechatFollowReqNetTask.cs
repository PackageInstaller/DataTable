using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class OperationalWechatFollowReqNetTask : NetWorkTaskBase
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeChatOfficialAccountsFollowAck += OnWeChatOfficialAccountsFollowAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnWeChatOfficialAccountsFollowAck -= OnWeChatOfficialAccountsFollowAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendWeChatOfficialAccountsFollowReq();
		}
		return flag;
	}

	private void OnWeChatOfficialAccountsFollowAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
