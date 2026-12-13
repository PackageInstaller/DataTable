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

	public EquipSeparatorEquipGodDemonReqNetTask(EquipSeparatorType _1, int _1, int _1, int _1, bool _1)
	{
		m_equipSeparatorType = _1;
		m_charId = _1;
		m_slotCharId = _1;
		m_slot = _1;
		m_isAttack = _1;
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
