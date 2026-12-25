using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleApplyReqNetTask : NetWorkTaskBase
{
	private int m_configId;

	public bool m_isApply { get; set; }

	public GuildBattleApplyReqNetTask(bool p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		m_isApply = p1;
		m_configId = p2;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		return flag & ((GameManager.Instance.PlayerContext as ProjectUPlayerContext)?.SendGuildBattleApplyReq(m_isApply, m_configId) ?? flag);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildGuildBattleApplyAck += OnGuildGuildBattleApplyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildGuildBattleApplyAck -= OnGuildGuildBattleApplyAck;
		}
	}

	private void OnGuildGuildBattleApplyAck(int p1, bool p2)
	{
		Result = p1;
		m_isApply = p2;
		OnTransactionComplete();
	}
}
