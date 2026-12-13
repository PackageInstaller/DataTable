using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildGetGuildInfoNetTask : NetWorkTaskBase
{
	private GuildDataSectionId? m_dsId;

	public GuildGetGuildInfoNetTask(GuildDataSectionId? _1)
	{
		m_dsId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildInfoGetAck += OnGuildInfoGetResult;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildInfoGetAck -= OnGuildInfoGetResult;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag = ((!m_dsId.HasValue) ? (flag & projectUPlayerContext.SendGuildInfoGetReq()) : (flag & projectUPlayerContext.SendGuildInfoGetReq(m_dsId.Value)));
		}
		return flag;
	}

	private void OnGuildInfoGetResult(int _1, List<GuildDataSectionId> _1)
	{
		if ((!m_dsId.HasValue || _1.Contains(m_dsId.Value)) && (m_dsId.HasValue || _1.Count >= 1))
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
