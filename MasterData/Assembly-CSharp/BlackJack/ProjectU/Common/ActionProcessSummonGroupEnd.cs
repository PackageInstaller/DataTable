using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSummonGroupEnd : ActionProcess
{
	public ActionProcessSummonGroupEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SummonGroupEnd;
	}
}
