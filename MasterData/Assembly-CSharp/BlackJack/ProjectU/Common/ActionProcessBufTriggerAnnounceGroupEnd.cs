using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufTriggerAnnounceGroupEnd : ActionProcess
{
	public ActionProcessBufTriggerAnnounceGroupEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_BufTriggerAnnounceGroupEnd;
	}

	public override bool _0024kgd()
	{
		return false;
	}
}
