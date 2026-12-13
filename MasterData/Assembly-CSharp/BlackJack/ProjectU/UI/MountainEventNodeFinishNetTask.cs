using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class MountainEventNodeFinishNetTask : ProjectUNetWorkTansactionTask
{
	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainCurEventNodeFinish += OnMountainCurEventNodeFinish;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnMountainCurEventNodeFinish -= OnMountainCurEventNodeFinish;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendMountainEventNodeFinishReq();
		}
		return result;
	}

	private void OnMountainCurEventNodeFinish(int _1)
	{
		m_result = _1;
		OnTransactionComplete();
	}
}
