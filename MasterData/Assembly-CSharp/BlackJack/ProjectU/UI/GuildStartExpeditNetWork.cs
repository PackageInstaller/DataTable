using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildStartExpeditNetWork : NetWorkTaskBase
{
	private ulong m_activityInstanceId;

	private int m_bossId;

	private List<int> m_characters;

	public int BossId => m_bossId;

	public GuildStartExpeditNetWork(ulong _1, int _1, List<int> _1)
	{
		m_activityInstanceId = _1;
		m_bossId = _1;
		m_characters = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildExpeditionAck += OnGuildExpeditionAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildExpeditionAck -= OnGuildExpeditionAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendGuildExpeditionReq(m_activityInstanceId, m_bossId, m_characters);
		}
		return flag;
	}

	private void OnGuildExpeditionAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
