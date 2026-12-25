using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillStageEnd : ActionProcess
{
	public int m_skillId;

	public int m_stage;

	public ActionProcessSkillStageEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SkillStageEnd;
	}
}
