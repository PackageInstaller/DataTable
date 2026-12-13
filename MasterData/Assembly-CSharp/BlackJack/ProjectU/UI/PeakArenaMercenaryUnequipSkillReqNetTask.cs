namespace BlackJack.ProjectU.UI;

public class PeakArenaMercenaryUnequipSkillReqNetTask : PeakArenaNetTaskBase<PeakArenaMercenaryUnequipSkillReqNetTask>
{
	public int charId { get; private set; }

	public int skillId { get; private set; }

	public bool isActiveSkill { get; private set; }

	public PeakArenaMercenaryUnequipSkillReqNetTask(int _1, int _1, bool _1)
	{
		charId = _1;
		skillId = _1;
		isActiveSkill = _1;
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

	private void OnReqMercenaryUnequipSkillAck(int _1, int _1, int _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
