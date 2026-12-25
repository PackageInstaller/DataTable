using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorEquipSoulReqNetTask : NetWorkTaskBase<EquipSeparatorEquipSoulReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_slotIndex;

	public long m_soulInstanceId;

	public bool m_equip;

	public EquipSeparatorEquipSoulReqNetTask(EquipSeparatorType p1, int p2, int p3, long p4, bool p5)
	{
		m_equipSeparatorType = p1;
		m_charId = p2;
		m_slotIndex = p3;
		m_soulInstanceId = p4;
		m_equip = p5;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipSoulAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipSoulAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorEquipSoulReq(m_equipSeparatorType, m_charId, m_slotIndex, m_soulInstanceId, m_equip);
	}

	protected void OnEquipSkillAck(int p1, EquipSeparatorType p2, int p3, int p4, long p5, bool p6)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
