using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetUserSummaryNetWork : NetWorkTaskBase
{
	private IEnumerable<string> m_userList;

	private string m_userId;

	public List<UserSummary> UserSummaryList { get; private set; }

	public GetUserSummaryNetWork(IEnumerable<string> p1)
	{
		m_userList = p1;
		m_userId = string.Empty;
	}

	public GetUserSummaryNetWork(string p1)
	{
		m_userId = p1;
		m_userList = null;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUserSummaryGetAck += UserSummaryGetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUserSummaryGetAck -= UserSummaryGetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			if (m_userList != null)
			{
				projectUPlayerContext.SendUserSummaryGetReq(m_userList);
				return result;
			}
			if (!string.IsNullOrEmpty(m_userId))
			{
				projectUPlayerContext.SendUserSummaryGetReq(m_userId);
			}
		}
		return result;
	}

	private void UserSummaryGetAck(int p1, List<UserSummary> p2)
	{
		Result = p1;
		UserSummaryList = p2;
		OnTransactionComplete();
	}
}
