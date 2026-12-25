using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class FlowerPoolNodeUnlockNetTask : NetWorkTaskBase
{
	private int m_nodeId;

	public FlowerPoolNodeUnlockNetTask(int p1)
	{
		m_nodeId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnlockFlowerPoolNodeAck += OnUnlockFlowerPoolNodeAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnUnlockFlowerPoolNodeAck -= OnUnlockFlowerPoolNodeAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendUnlockFlowerPoolNodeReq(m_nodeId);
	}

	private void OnUnlockFlowerPoolNodeAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
