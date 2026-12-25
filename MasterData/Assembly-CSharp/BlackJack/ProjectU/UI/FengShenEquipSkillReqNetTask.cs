using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenEquipSkillReqNetTask : NetWorkTaskBase<FengShenEquipSkillReqNetTask>
{
	public int m_charId;

	public int m_skillId;

	public bool m_isPositiveSkill;

	public FengShenEquipSkillReqNetTask(int p1, int p2, bool p3)
	{
		m_charId = p1;
		m_skillId = p2;
		m_isPositiveSkill = p3;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		GameStaticVar.playerContext.EventOnFengShenEquipSkillAck += OnEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		GameStaticVar.playerContext.EventOnFengShenEquipSkillAck -= OnEquipSkillAck;
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return GameStaticVar.playerContext.SendFengShenEquipSkillReq(m_charId, m_skillId, m_isPositiveSkill);
	}

	protected void OnEquipSkillAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
