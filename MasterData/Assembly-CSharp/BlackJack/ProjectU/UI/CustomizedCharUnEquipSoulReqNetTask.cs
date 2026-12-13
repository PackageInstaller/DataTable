namespace BlackJack.ProjectU.UI;

public class CustomizedCharUnEquipSoulReqNetTask : PeakArenaNetTaskBase<CustomizedCharUnEquipSoulReqNetTask>
{
	public int charId { get; private set; }

	public long soulInstanceId { get; private set; }

	public CustomizedCharUnEquipSoulReqNetTask(int _1, long _1)
	{
		charId = _1;
		soulInstanceId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCustomizedCharUnEquipSoulReq(charId, soulInstanceId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharUnEquipSoulAck += OnReqCustomizedCharUnEquipSoulAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharUnEquipSoulAck -= OnReqCustomizedCharUnEquipSoulAck;
	}

	private void OnReqCustomizedCharUnEquipSoulAck(int _1, int _1, long _1)
	{
		if (_1 == charId && _1 == soulInstanceId)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
