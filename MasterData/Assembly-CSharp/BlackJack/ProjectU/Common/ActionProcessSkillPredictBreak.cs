using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSkillPredictBreak : ActionProcess
{
	public long m_skillPredictInfoId;

	public ActionProcessSkillPredictBreak(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SkillPredictBreak;
	}
}
