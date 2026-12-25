using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorEquipSkillReqNetTask : NetWorkTaskBase<EquipSeparatorEquipSkillReqNetTask>
{
	public EquipSeparatorType m_equipSeparatorType;

	public int m_charId;

	public int m_skillId;

	public bool m_isPositiveSkill;

	public bool m_isEquip;

	public EquipSeparatorEquipSkillReqNetTask(EquipSeparatorType p1, int p2, int p3, bool p4, bool p5)
	{
		m_equipSeparatorType = p1;
		m_charId = p2;
		m_skillId = p3;
		m_isPositiveSkill = p4;
		m_isEquip = p5;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipSkillAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EquipSeparatorEquipSkillAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendEquipSeparatorEquipSkillReq(m_equipSeparatorType, m_charId, m_skillId, m_isPositiveSkill, m_isEquip);
	}

	protected void OnEquipSkillAck(int p1, EquipSeparatorType p2, int p3, int p4, bool p5, bool p6)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
