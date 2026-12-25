using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleUrgentAllReqNetTask : NetWorkTaskBase
{
	public GuildBattleUrgentAllReqNetTask()
		: base(10f, p2: true, p3: false)
	{
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildBattleAutoUrgeAttackReq();
		}
		return flag;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleAutoUrgeAttackAck += OnGuildBattleAutoUrgeAttackAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleAutoUrgeAttackAck -= OnGuildBattleAutoUrgeAttackAck;
		}
	}

	private void OnGuildBattleAutoUrgeAttackAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
