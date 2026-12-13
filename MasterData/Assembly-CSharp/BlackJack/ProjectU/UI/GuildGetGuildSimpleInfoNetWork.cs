using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildGetGuildSimpleInfoNetWork : NetWorkTaskBase
{
	private IEnumerable<ulong> m_guildIds;

	public List<GuildSimpleInfo> m_guildInfos { get; private set; }

	public GuildGetGuildSimpleInfoNetWork(IEnumerable<ulong> _1)
		: base(10f, true, false)
	{
		m_guildIds = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetGuildSimpleInfoAck += OnGetGuildSimpleInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetGuildSimpleInfoAck -= OnGetGuildSimpleInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGetGuildSimpleInfoReq(m_guildIds);
		}
		return flag;
	}

	private void OnGetGuildSimpleInfoAck(int _1, List<GuildSimpleInfo> _1)
	{
		Result = _1;
		m_guildInfos = _1;
		OnTransactionComplete();
	}
}
