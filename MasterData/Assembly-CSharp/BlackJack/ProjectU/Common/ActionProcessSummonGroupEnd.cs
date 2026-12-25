using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSummonGroupEnd : ActionProcess
{
	public ActionProcessSummonGroupEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SummonGroupEnd;
	}
}
