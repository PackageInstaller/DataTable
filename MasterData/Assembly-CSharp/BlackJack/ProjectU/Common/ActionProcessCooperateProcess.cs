using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCooperateProcess : ActionProcessAttackBase
{
	public int m_processSkillId;

	public CooperateType m_cooperateType;

	public ActionProcessCooperateProcess(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CooperateAttack;
	}
}
