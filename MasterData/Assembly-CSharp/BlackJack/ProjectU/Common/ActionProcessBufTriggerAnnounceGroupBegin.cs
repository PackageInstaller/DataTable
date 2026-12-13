using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufTriggerAnnounceGroupBegin : ActionProcess
{
	public ActionProcessBufTriggerAnnounceGroupBegin(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_BufTriggerAnnounceGroupBegin;
	}

	public override bool _0024kgd()
	{
		return false;
	}
}
