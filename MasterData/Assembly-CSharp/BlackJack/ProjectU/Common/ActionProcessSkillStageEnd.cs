using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillStageEnd : ActionProcess
{
	public int m_skillId;

	public int m_stage;

	public ActionProcessSkillStageEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SkillStageEnd;
	}
}
