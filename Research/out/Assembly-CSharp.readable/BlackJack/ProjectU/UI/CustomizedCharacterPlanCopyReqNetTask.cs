namespace BlackJack.ProjectU.UI;

public class CustomizedCharacterPlanCopyReqNetTask : PeakArenaNetTaskBase<CustomizedCharacterPlanCopyReqNetTask>
{
	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCustomizedCharacterPlanCopyReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharacterPlanCopyAck += OnCustomizedCharacterPlanCopyAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharacterPlanCopyAck -= OnCustomizedCharacterPlanCopyAck;
	}

	private void OnCustomizedCharacterPlanCopyAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
