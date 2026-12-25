using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufTriggerAnnounceGroupBegin : ActionProcess
{
	public ActionProcessBufTriggerAnnounceGroupBegin(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BufTriggerAnnounceGroupBegin;
	}

	public override bool _0024mhd()
	{
		return false;
	}
}
