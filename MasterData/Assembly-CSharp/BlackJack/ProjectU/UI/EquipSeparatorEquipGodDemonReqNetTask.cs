using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorEquipGodDemonReqNetTask : NetWorkTaskBase<EquipSeparatorEquipGodDemonReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_slotCharId;

	public int m_slot;

	public bool m_isAttack;

	public int OldGodDemonId { get; private set; }

	public EquipSeparatorEquipGodDemonReqNetTask(EquipSeparatorType p1, int p2, int p3, int p4, bool p5)
	{
		m_equipSeparatorType = p1;
		m_charId = p2;
		m_slotCharId = p3;
		m_slot = p4;
		m_isAttack = p5;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorGodDemonCharJoinAck += OnEquipAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorGodDemonCharJoinAck -= OnEquipAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorGodDemonCharJoinReq(m_equipSeparatorType, m_charId, m_isAttack, m_slot, m_slotCharId);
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
