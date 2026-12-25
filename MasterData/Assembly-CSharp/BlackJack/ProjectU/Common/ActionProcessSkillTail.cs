using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillTail : ActionProcess
{
	public ActionProcessSkillTail(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SkillTail;
	}
}
