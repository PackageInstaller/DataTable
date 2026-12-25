using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSummonOnceEnd : ActionProcess
{
	public ActionProcessSummonOnceEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SummonOnceEnd;
	}
}
