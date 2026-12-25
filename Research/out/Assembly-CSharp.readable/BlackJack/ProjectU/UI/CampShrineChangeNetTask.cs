using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CampShrineChangeNetTask : NetWorkTaskBase<CampShrineChangeNetTask>
{
	private readonly int m_shrineId;

	public CampShrineChangeNetTask(int p1)
	{
		m_shrineId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnShrineShowChangeAck += OnReceiveTribute;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnShrineShowChangeAck -= OnReceiveTribute;
	}

	private void OnReceiveTribute(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendShrineShowChangeReq(m_shrineId);
	}
}
