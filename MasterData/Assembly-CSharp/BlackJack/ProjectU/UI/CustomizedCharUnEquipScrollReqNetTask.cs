using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class CustomizedCharUnEquipScrollReqNetTask : PeakArenaNetTaskBase<CustomizedCharUnEquipScrollReqNetTask>
{
	public int charId { get; private set; }

	public CharacterEquipType equipType { get; private set; }

	public CustomizedCharUnEquipScrollReqNetTask(int p1, CharacterEquipType p2)
	{
		charId = p1;
		equipType = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCustomizedCharUnEquipScrollReq(charId, equipType);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharUnEquipScrollAck += OnReqCustomizedCharUnEquipScrollAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCustomizedCharUnEquipScrollAck -= OnReqCustomizedCharUnEquipScrollAck;
	}

	private void OnReqCustomizedCharUnEquipScrollAck(int p1, int p2, CharacterEquipType p3)
	{
		if (p2 == charId && p3 == equipType)
		{
			Result = p1;
			OnTransactionComplete();
		}
	}
}
