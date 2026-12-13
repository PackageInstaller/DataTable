using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CampShrineChangeNetTask : NetWorkTaskBase<CampShrineChangeNetTask>
{
	private readonly int m_shrineId;

	public CampShrineChangeNetTask(int _1)
	{
		m_shrineId = _1;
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

	private void OnReceiveTribute(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendShrineShowChangeReq(m_shrineId);
	}
}
