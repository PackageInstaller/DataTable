using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCooperateProcess : ActionProcessAttackBase
{
	public int m_processSkillId;

	public CooperateType m_cooperateType;

	public ActionProcessCooperateProcess(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CooperateAttack;
	}
}
