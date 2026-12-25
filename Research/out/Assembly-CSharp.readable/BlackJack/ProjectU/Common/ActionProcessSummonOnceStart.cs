using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSummonOnceStart : ActionProcess
{
	public ActionProcessSummonOnceStart(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SummonOnceStart;
	}
}
