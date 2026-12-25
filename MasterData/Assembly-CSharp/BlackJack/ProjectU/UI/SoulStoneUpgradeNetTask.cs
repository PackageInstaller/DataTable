using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SoulStoneUpgradeNetTask : NetWorkTaskBase
{
	private long m_instanceId;

	private List<long> m_matItems = new List<long>();

	private List<BagItem> m_commonItems = new List<BagItem>();

	public SoulStoneUpgradeNetTask(long p1, List<long> p2, List<BagItem> p3)
	{
		m_instanceId = p1;
		m_matItems.AddRange(p2);
		m_commonItems.AddRange(p3);
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulAddExpAck += OnSoulStoneMerge;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSoulAddExpAck -= OnSoulStoneMerge;
		}
	}

	private void OnSoulStoneMerge(int p1, long p2)
	{
		Result = p1;
		m_instanceId = p2;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSoulStoneAddExp(m_instanceId, m_matItems, m_commonItems);
	}
}
