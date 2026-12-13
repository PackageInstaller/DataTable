using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufTriggerAroundAttackBegin : ActionProcess
{
	public ActionProcessBufTriggerAroundAttackBegin(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_BufTriggerAroundAttackBegin;
	}
}
