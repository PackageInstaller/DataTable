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

	public GuildStartExpeditNetWork(ulong p1, int p2, List<int> p3)
	{
		m_activityInstanceId = p1;
		m_bossId = p2;
		m_characters = p3;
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

	private void OnGuildExpeditionAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
