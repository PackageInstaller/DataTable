using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleUrgentReqNetTask : NetWorkTaskBase
{
	private string m_userId;

	public GuildBattleUrgentReqNetTask(string p1)
		: base(10f, p2: true, p3: false)
	{
		m_userId = p1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildBattleUrgeAttackReq(m_userId);
		}
		return flag;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleUrgeAttackAck += OnGuildBattleUrgeAttackAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildBattleUrgeAttackAck -= OnGuildBattleUrgeAttackAck;
		}
	}

	private void OnGuildBattleUrgeAttackAck(int p1, string p2)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
