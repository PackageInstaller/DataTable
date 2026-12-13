using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class FengShenEquipSkillReqNetTask : NetWorkTaskBase<FengShenEquipSkillReqNetTask>
{
	public int m_charId;

	public int m_skillId;

	public bool m_isPositiveSkill;

	public FengShenEquipSkillReqNetTask(int _1, int _1, bool _1)
	{
		m_charId = _1;
		m_skillId = _1;
		m_isPositiveSkill = _1;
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

	protected void OnEquipSkillAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
