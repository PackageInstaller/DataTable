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

	public EquipSeparatorEquipSkillReqNetTask(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1)
	{
		m_equipSeparatorType = _1;
		m_charId = _1;
		m_skillId = _1;
		m_isPositiveSkill = _1;
		m_isEquip = _1;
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

	protected void OnEquipSkillAck(int _1, EquipSeparatorType _1, int _1, int _1, bool _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
