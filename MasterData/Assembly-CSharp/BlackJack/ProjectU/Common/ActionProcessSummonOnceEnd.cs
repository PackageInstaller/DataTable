using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSummonOnceEnd : ActionProcess
{
	public ActionProcessSummonOnceEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SummonOnceEnd;
	}
}
