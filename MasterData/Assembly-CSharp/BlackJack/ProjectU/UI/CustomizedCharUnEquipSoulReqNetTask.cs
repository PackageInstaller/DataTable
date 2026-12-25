namespace BlackJack.ProjectU.UI;

public class CustomizedCharUnEquipSoulReqNetTask : PeakArenaNetTaskBase<CustomizedCharUnEquipSoulReqNetTask>
{
	public int charId { get; private set; }

	public long soulInstanceId { get; private set; }

	public CustomizedCharUnEquipSoulReqNetTask(int p1, long p2)
	{
		charId = p1;
		soulInstanceId = p2;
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

	private void OnReqCustomizedCharUnEquipSoulAck(int p1, int p2, long p3)
	{
		if (p2 == charId && p3 == soulInstanceId)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
