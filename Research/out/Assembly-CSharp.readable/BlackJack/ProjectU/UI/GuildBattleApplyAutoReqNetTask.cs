using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildBattleApplyAutoReqNetTask : NetWorkTaskBase
{
	private int m_configId;

	private bool m_isAuto;

	public bool m_isApply;

	public GuildBattleApplyAutoReqNetTask(bool p1, int p2)
		: base(10f, p2: true, p3: false)
	{
		m_isAuto = p1;
		m_configId = p2;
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

	private void OnGuildGuildBattleSetAutoApplyAck(int p1, bool p2, bool p3)
	{
		Result = p1;
		m_isAuto = p2;
		m_isApply = p3;
		OnTransactionComplete();
	}
}
