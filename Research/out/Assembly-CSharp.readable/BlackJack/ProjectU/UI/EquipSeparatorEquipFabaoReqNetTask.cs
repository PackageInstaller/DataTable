using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorEquipFabaoReqNetTask : NetWorkTaskBase<EquipSeparatorEquipFabaoReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_fabaoId;

	public int m_enhanceslot;

	public bool m_isEquip;

	public EquipSeparatorEquipFabaoReqNetTask(EquipSeparatorType p1, int p2, int p3, int p4, bool p5)
	{
		m_equipSeparatorType = p1;
		m_charId = p2;
		m_fabaoId = p3;
		m_enhanceslot = p4;
		m_isEquip = p5;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipFabaoAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipFabaoAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorEquipFabaoReq(m_equipSeparatorType, m_charId, m_fabaoId, m_enhanceslot, m_isEquip);
	}

	protected void OnEquipSkillAck(int p1, EquipSeparatorType p2, int p3, int p4, int p5, bool p6)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
