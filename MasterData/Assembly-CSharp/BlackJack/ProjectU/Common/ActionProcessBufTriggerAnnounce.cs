using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufTriggerAnnounce : ActionProcess
{
	public int m_triggerBufId;

	public ActionProcessBufTriggerAnnounce(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_BufTriggerAnnounce;
	}

	public override string ToString()
	{
		return $"{base.ToString()}, bufId:{m_triggerBufId}";
	}
}
