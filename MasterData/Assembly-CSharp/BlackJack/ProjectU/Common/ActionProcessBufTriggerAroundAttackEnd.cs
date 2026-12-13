using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufTriggerAroundAttackEnd : ActionProcess
{
	public ActionProcessBufTriggerAroundAttackEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_BufTriggerAroundAttackEnd;
	}
}
