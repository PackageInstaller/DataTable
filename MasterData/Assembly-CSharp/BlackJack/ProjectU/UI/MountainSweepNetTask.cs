using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class MountainSweepNetTask : ProjectUNetWorkTansactionTask
{
	protected override bool needHandleErrorCode => false;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainSweepAck += OnMountainSweepFinish;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainSweepAck -= OnMountainSweepFinish;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainSweepReq();
		}
		return result;
	}

	private void OnMountainSweepFinish(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
