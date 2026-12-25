namespace BlackJack.ProjectU.UI;

public class CustomizedCharEquipScrollReqNetTask : PeakArenaNetTaskBase<CustomizedCharEquipScrollReqNetTask>
{
	public int charId { get; private set; }

	public long scrollInstanceId { get; private set; }

	public CustomizedCharEquipScrollReqNetTask(int p1, long p2)
	{
		charId = p1;
		scrollInstanceId = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCustomizedCharEquipScrollReq(charId, scrollInstanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharEquipScrollAck += OnReqCustomizedCharEquipScrollAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharEquipScrollAck -= OnReqCustomizedCharEquipScrollAck;
	}

	private void OnReqCustomizedCharEquipScrollAck(int p1, int p2, long p3)
	{
		if (p2 == charId && p3 == scrollInstanceId)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
