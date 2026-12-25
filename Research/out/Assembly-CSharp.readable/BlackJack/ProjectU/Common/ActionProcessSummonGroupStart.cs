using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSummonGroupStart : ActionProcess
{
	public bool m_focusCamera;

	public ActionProcessSummonGroupStart(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SummonGroupStart;
	}
}
