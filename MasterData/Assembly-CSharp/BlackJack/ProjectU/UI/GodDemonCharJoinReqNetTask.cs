using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GodDemonCharJoinReqNetTask : NetWorkTaskBase<GodDemonCharJoinReqNetTask>
{
	public int m_charId;

	public int m_slotCharId;

	public int m_slot;

	public bool m_isAttack;

	public int OldGodDemonId { get; private set; }

	public GodDemonCharJoinReqNetTask(int p1, int p2, int p3, bool p4)
	{
		m_charId = p1;
		m_slotCharId = p2;
		m_slot = p3;
		m_isAttack = p4;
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

	protected void OnEquipAck(int p1, int p2, int p3, int p4, int p5)
	{
		Result = p1;
		OldGodDemonId = p5;
		m_charId = p2;
		m_slot = p3;
		m_slotCharId = p4;
		OnTransactionComplete();
	}
}
