using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildSearchReqNetTask : NetWorkTaskBase
{
	private string m_searchTxt;

	private GuildSearchMode m_mode;

	public List<GuildSummaryInfo> searchResultList { get; private set; }

	public GuildSearchReqNetTask(string p1, GuildSearchMode p2)
	{
		m_searchTxt = p1;
		m_mode = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildSearchAck += OnGuildSearchResult;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildSearchAck -= OnGuildSearchResult;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildSearchReq(m_searchTxt, m_mode);
		}
		return flag;
	}

	private void OnGuildSearchResult(int p1, List<GuildSummaryInfo> p2)
	{
		Result = p1;
		searchResultList = p2;
		OnTransactionComplete();
	}
}
