using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufTriggerAnnounceGroupEnd : ActionProcess
{
	public ActionProcessBufTriggerAnnounceGroupEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BufTriggerAnnounceGroupEnd;
	}

	public override bool _0024mhd()
	{
		return false;
	}
}
