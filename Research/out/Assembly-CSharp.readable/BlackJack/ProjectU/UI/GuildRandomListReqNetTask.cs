using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildRandomListReqNetTask : NetWorkTaskBase
{
	private int m_page;

	public List<GuildSummaryInfo> guildList { get; private set; }

	public GuildRandomListReqNetTask(int p1)
	{
		m_page = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildRandomListAck += OnGuildRandomListResult;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildRandomListAck -= OnGuildRandomListResult;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildRandomListReq(m_page);
		}
		return flag;
	}

	private void OnGuildRandomListResult(int p1, List<GuildSummaryInfo> p2)
	{
		Result = p1;
		guildList = p2;
		OnTransactionComplete();
	}
}
