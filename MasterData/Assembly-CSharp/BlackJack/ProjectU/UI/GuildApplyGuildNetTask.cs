using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildApplyGuildNetTask : NetWorkTaskBase
{
	private GuildSummaryInfo m_guild;

	public GuildApplyGuildNetTask(GuildSummaryInfo _1)
	{
		m_guild = _1;
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag2 = false;
		if (projectUPlayerContext != null)
		{
			flag2 = projectUPlayerContext.SendGuildJoinApplyReq(m_guild.GuildId);
		}
		return flag & flag2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildJoinApplyAck += OnGuildJoinApplyAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildJoinApplyAck -= OnGuildJoinApplyAck;
		}
	}

	protected void OnGuildJoinApplyAck(int _1)
	{
		Result = _1;
		if (m_guild != null)
		{
			m_guild.HaveSendJoinReq = _1 == 0;
		}
		OnTransactionComplete();
	}
}
