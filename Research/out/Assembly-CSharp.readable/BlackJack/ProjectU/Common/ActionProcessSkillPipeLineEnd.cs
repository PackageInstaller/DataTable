using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillPipeLineEnd : ActionProcess
{
	public ActionProcessSkillPipeLineEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SkillPipelineEnd;
	}
}
