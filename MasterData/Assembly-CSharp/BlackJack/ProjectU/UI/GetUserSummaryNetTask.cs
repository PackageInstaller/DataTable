using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class GetUserSummaryNetTask : NetWorkTaskBase<GetUserSummaryNetTask>
{
	private List<string> m_idList = new List<string>();

	public List<UserSummary> m_summaries;

	public GetUserSummaryNetTask(List<string> p1)
	{
		m_idList = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUserSummaryGetAck += OnUserSummaryGetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUserSummaryGetAck -= OnUserSummaryGetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUserSummaryGetReq(m_idList);
	}

	private void OnUserSummaryGetAck(int p1, List<UserSummary> p2)
	{
		Result = p1;
		m_summaries = p2;
		OnTransactionComplete();
	}
}
