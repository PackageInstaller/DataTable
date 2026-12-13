using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSummonOnceStart : ActionProcess
{
	public ActionProcessSummonOnceStart(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SummonOnceStart;
	}
}
