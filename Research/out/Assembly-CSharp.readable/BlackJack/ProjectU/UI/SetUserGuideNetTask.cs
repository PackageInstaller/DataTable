using BlackJack.BJFramework.Runtime.TaskNs;

namespace BlackJack.ProjectU.UI;

public class SetUserGuideNetTask : ProjectUNetWorkTansactionTask
{
	public int id;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnUserGuideSetAck += OnUserGuideSetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (playerContext != null)
		{
			playerContext.EventOnUserGuideSetAck -= OnUserGuideSetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool result = base.StartNetWorking();
		if (playerContext != null)
		{
			result = playerContext.SendUserGuideSetReq(new int[1] { id });
		}
		return result;
	}

	private void OnUserGuideSetAck(int p1)
	{
		m_result = p1;
		OnTransactionComplete();
	}
}
