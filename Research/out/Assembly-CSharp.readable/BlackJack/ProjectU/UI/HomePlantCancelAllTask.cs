using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class HomePlantCancelAllTask : NetWorkTaskBase
{
	public Dictionary<int, List<BagItem>> m_rewardItems = new Dictionary<int, List<BagItem>>();

	public List<BagItem> m_items = new List<BagItem>();

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeAutoAllMutexPlantCancelAck += OnHomeTravelCancelAllAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnHomeAutoAllMutexPlantCancelAck -= OnHomeTravelCancelAllAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendHomeAutoAllMutexPlantCancelReq();
	}

	private void OnHomeTravelCancelAllAck(int p1, Dictionary<int, List<BagItem>> p2, List<BagItem> p3)
	{
		Result = p1;
		m_rewardItems = p2;
		m_items = p3;
		OnTransactionComplete();
	}
}
