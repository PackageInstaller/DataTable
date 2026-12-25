using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufTriggerAroundAttackEnd : ActionProcess
{
	public ActionProcessBufTriggerAroundAttackEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BufTriggerAroundAttackEnd;
	}
}
