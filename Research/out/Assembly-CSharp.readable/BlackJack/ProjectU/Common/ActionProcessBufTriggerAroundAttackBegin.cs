using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufTriggerAroundAttackBegin : ActionProcess
{
	public ActionProcessBufTriggerAroundAttackBegin(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BufTriggerAroundAttackBegin;
	}
}
