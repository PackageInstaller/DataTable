using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleInfoGetReqNetTask : NetWorkTaskBase
{
	public GuildBattleInfoGetReqNetTask()
		: base(10f, p2: true, p3: false)
	{
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildBattleInfoGetReq();
		}
		return flag;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleInfoGetAck += OnGuildBattleInfoGetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleInfoGetAck -= OnGuildBattleInfoGetAck;
		}
	}

	private void OnGuildBattleInfoGetAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
