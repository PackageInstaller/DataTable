using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GodDemonCharJoinReqNetTask : NetWorkTaskBase<GodDemonCharJoinReqNetTask>
{
	public int m_charId;

	public int m_slotCharId;

	public int m_slot;

	public bool m_isAttack;

	public int OldGodDemonId { get; private set; }

	public GodDemonCharJoinReqNetTask(int _1, int _1, int _1, bool _1)
	{
		m_charId = _1;
		m_slotCharId = _1;
		m_slot = _1;
		m_isAttack = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCharacterGodDemonCharJoinAck += OnEquipAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnCharacterGodDemonCharJoinAck -= OnEquipAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendCharacterGodDemonCharJoinReq(m_charId, m_isAttack, m_slot, m_slotCharId);
	}

	protected void OnEquipAck(int _1, int _1, int _1, int _1, int _1)
	{
		Result = _1;
		OldGodDemonId = _1;
		m_charId = _1;
		m_slot = _1;
		m_slotCharId = _1;
		OnTransactionComplete();
	}
}
