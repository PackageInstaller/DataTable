using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleApplyAutoReqNetTask : NetWorkTaskBase
{
	private int m_configId;

	private bool m_isAuto;

	public bool m_isApply;

	public GuildBattleApplyAutoReqNetTask(bool _1, int _1)
		: base(10f, true, false)
	{
		m_isAuto = _1;
		m_configId = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		return flag & ((GameManager.Instance.PlayerContext as ProjectUPlayerContext)?.SendGuildBattleSetAutoApplyReq(m_isAuto, m_configId) ?? flag);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildGuildBattleSetAutoApplyAck += OnGuildGuildBattleSetAutoApplyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildGuildBattleSetAutoApplyAck -= OnGuildGuildBattleSetAutoApplyAck;
		}
	}

	private void OnGuildGuildBattleSetAutoApplyAck(int _1, bool _1, bool _1)
	{
		Result = _1;
		m_isAuto = _1;
		m_isApply = _1;
		OnTransactionComplete();
	}
}
