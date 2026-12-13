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

	public GuildSearchReqNetTask(string _1, GuildSearchMode _1)
	{
		m_searchTxt = _1;
		m_mode = _1;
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

	private void OnGuildSearchResult(int _1, List<GuildSummaryInfo> _1)
	{
		Result = _1;
		searchResultList = _1;
		OnTransactionComplete();
	}
}
