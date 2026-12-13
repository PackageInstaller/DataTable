using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleApplyReqNetTask : NetWorkTaskBase
{
	private int m_configId;

	public bool m_isApply { get; set; }

	public GuildBattleApplyReqNetTask(bool _1, int _1)
		: base(10f, true, false)
	{
		m_isApply = _1;
		m_configId = _1;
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

	private void OnGuildGuildBattleApplyAck(int _1, bool _1)
	{
		Result = _1;
		m_isApply = _1;
		OnTransactionComplete();
	}
}
