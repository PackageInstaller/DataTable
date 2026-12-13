namespace BlackJack.ProjectU.UI;

public class CustomizedCharEquipScrollReqNetTask : PeakArenaNetTaskBase<CustomizedCharEquipScrollReqNetTask>
{
	public int charId { get; private set; }

	public long scrollInstanceId { get; private set; }

	public CustomizedCharEquipScrollReqNetTask(int _1, long _1)
	{
		charId = _1;
		scrollInstanceId = _1;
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

	private void OnReqCustomizedCharEquipScrollAck(int _1, int _1, long _1)
	{
		if (_1 == charId && _1 == scrollInstanceId)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
