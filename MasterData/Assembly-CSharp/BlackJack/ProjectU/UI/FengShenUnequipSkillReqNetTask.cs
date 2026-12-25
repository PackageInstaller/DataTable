using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenUnequipSkillReqNetTask : NetWorkTaskBase<FengShenUnequipSkillReqNetTask>
{
	public int m_charId;

	public int m_skillId;

	public bool m_isPositiveSkill;

	public FengShenUnequipSkillReqNetTask(int p1, int p2, bool p3)
	{
		m_charId = p1;
		m_skillId = p2;
		m_isPositiveSkill = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnFengShenUnequipSkillAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnFengShenUnequipSkillAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendFengShenUnequipSkillReq(m_charId, m_skillId, m_isPositiveSkill);
	}

	protected void OnEquipSkillAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
