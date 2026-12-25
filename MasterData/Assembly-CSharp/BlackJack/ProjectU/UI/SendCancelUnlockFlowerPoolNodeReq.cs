using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SendCancelUnlockFlowerPoolNodeReq : NetWorkTaskBase
{
	private int m_nodeId;

	public SendCancelUnlockFlowerPoolNodeReq(int p1)
	{
		m_nodeId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCancelUnlockFlowerPoolNodeAck += OnCancelUnlockFlowerPoolNodeAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCancelUnlockFlowerPoolNodeAck -= OnCancelUnlockFlowerPoolNodeAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendCancelUnlockFlowerPoolNodeReq(m_nodeId);
	}

	private void OnCancelUnlockFlowerPoolNodeAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
