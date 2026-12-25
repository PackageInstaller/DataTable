using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDSpCharacterLearnSkillNetTask : NetWorkTaskBase<GDBattleRecordResetNetTask>
{
	private int m_entryId;

	private int m_charId;

	private int m_skillId;

	public GDSpCharacterLearnSkillNetTask(int p1, int p2, int p3)
	{
		m_entryId = p1;
		m_charId = p2;
		m_skillId = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendGDTribulationSPCharStudy3CSkillReq(m_entryId, m_charId, m_skillId, SBSectMechanismUIUtil.GetSkillType(m_skillId) == SkillTypeEnum.PositiveSkill);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnGDTribulationSPCharStudy3CSkillAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnGDTribulationSPCharStudy3CSkillAck -= OnAck;
	}

	private void OnAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
