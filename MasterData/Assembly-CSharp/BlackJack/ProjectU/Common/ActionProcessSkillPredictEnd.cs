using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillPredictEnd : ActionProcess
{
	public long m_skillPredictInfoId;

	public ActionProcessSkillPredictEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SkillPredictEnd;
	}
}
