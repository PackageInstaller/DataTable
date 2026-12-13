using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillStageBegin : ActionProcess
{
	public int m_skillId;

	public int m_stage;

	public ActionProcessSkillStageBegin(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SkillStageBegin;
	}
}
