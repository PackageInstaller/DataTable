using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class CustomizedCharUnEquipScrollReqNetTask : PeakArenaNetTaskBase<CustomizedCharUnEquipScrollReqNetTask>
{
	public int charId { get; private set; }

	public CharacterEquipType equipType { get; private set; }

	public CustomizedCharUnEquipScrollReqNetTask(int _1, CharacterEquipType _1)
	{
		charId = _1;
		equipType = _1;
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

	private void OnReqCustomizedCharUnEquipScrollAck(int _1, int _1, CharacterEquipType _1)
	{
		if (_1 == charId && _1 == equipType)
		{
			Result = _1;
			OnTransactionComplete();
		}
	}
}
