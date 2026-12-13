using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillPredictStart : ActionProcess
{
	public SkillPredictInfo m_skillPredictInfo;

	public ActionProcessSkillPredictStart(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SkillPredictStart;
	}
}
