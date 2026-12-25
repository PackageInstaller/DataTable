using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildSettingModifyNetTask : NetWorkTaskBase
{
	private bool m_bAutoJoin;

	public GuildSettingModifyNetTask(bool p1)
	{
		m_bAutoJoin = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildSettingModifyAck += OnGuildSettingModifyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildSettingModifyAck -= OnGuildSettingModifyAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildSettingModifyReq(m_bAutoJoin);
		}
		return flag;
	}

	private void OnGuildSettingModifyAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
