using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GuildExpedtionGetRewardNetWork : NetWorkTaskBase
{
	private ulong m_activityInstanceId;

	private int m_bossId;

	public List<BagItem> m_rewards { get; private set; }

	public GuildExpedtionGetRewardNetWork(ulong p1, int p2)
	{
		m_activityInstanceId = p1;
		m_bossId = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildExpeditionGetRewardAck += OnGuildExpeditionGetRewardAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGuildExpeditionGetRewardAck -= OnGuildExpeditionGetRewardAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.SendGuildExpeditionGetRewardReq(m_activityInstanceId, m_bossId);
		}
		return result;
	}

	private void OnGuildExpeditionGetRewardAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_rewards = p2;
		OnTransactionComplete();
	}
}
