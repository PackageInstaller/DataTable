using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessInnerSkillHead : ActionProcess
{
	public int m_skillId;

	public int? m_srcBufId;

	public ActionProcessInnerSkillHead(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_InnerSkillHead;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, skillId:{m_skillId}, bufId:{m_srcBufId}";
	}
}
