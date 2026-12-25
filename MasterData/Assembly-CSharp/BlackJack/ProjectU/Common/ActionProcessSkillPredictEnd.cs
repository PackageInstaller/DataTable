using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillPredictEnd : ActionProcess
{
	public long m_skillPredictInfoId;

	public ActionProcessSkillPredictEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SkillPredictEnd;
	}
}
