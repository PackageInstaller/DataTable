namespace BlackJack.ProjectU.UI;

public class PeakArenaMercenaryUnequipSkillReqNetTask : PeakArenaNetTaskBase<PeakArenaMercenaryUnequipSkillReqNetTask>
{
	public int charId { get; private set; }

	public int skillId { get; private set; }

	public bool isActiveSkill { get; private set; }

	public PeakArenaMercenaryUnequipSkillReqNetTask(int p1, int p2, bool p3)
	{
		charId = p1;
		skillId = p2;
		isActiveSkill = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaPublicBoxUnequipSkillReq(charId, skillId, isActiveSkill);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaUnequipPublicBoxSkill += OnReqMercenaryUnequipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaUnequipPublicBoxSkill -= OnReqMercenaryUnequipSkillAck;
	}

	private void OnReqMercenaryUnequipSkillAck(int p1, int p2, int p3, bool p4)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
