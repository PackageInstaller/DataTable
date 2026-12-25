using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessInnerSkillTail : ActionProcess
{
	public int m_skillId;

	public int? m_srcBufId;

	public ActionProcessInnerSkillTail(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_InnerSkillTail;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, skillId:{m_skillId}, bufId:{m_srcBufId}";
	}
}
