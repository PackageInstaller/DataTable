namespace BlackJack.ProjectU.UI;

public class PeakArenaMercenaryEquipSkillReqNetTask : PeakArenaNetTaskBase<PeakArenaMercenaryEquipSkillReqNetTask>
{
	public int charId { get; private set; }

	public int skillId { get; private set; }

	public bool isActiveSkill { get; private set; }

	public PeakArenaMercenaryEquipSkillReqNetTask(int _1, int _1, bool _1)
	{
		charId = _1;
		skillId = _1;
		isActiveSkill = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendPeakArenaPublicBoxEquipSkillReq(charId, skillId, isActiveSkill);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnPeakArenaEquipPublicBoxSkill += OnReqMercenaryEquipSkillAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnPeakArenaEquipPublicBoxSkill -= OnReqMercenaryEquipSkillAck;
	}

	private void OnReqMercenaryEquipSkillAck(int _1, int _1, int _1, bool _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
