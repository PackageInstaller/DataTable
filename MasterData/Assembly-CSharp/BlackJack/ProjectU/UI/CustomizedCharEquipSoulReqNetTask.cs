namespace BlackJack.ProjectU.UI;

public class CustomizedCharEquipSoulReqNetTask : PeakArenaNetTaskBase<CustomizedCharEquipSoulReqNetTask>
{
	public int charId { get; private set; }

	public long soulInstanceId { get; private set; }

	public int slotIndex { get; private set; }

	public CustomizedCharEquipSoulReqNetTask(int _1, long _1, int _1)
	{
		charId = _1;
		soulInstanceId = _1;
		slotIndex = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCustomizedCharEquipSoulReq(charId, soulInstanceId, slotIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharEquipSoulAck += OnReqCustomizedCharEquipSoulAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharEquipSoulAck -= OnReqCustomizedCharEquipSoulAck;
	}

	private void OnReqCustomizedCharEquipSoulAck(int _1, int _1, long _1, int _1)
	{
		if (_1 == charId && _1 == soulInstanceId && _1 == slotIndex)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
