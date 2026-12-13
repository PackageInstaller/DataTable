using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessWait : ActionProcess
{
	public float m_duration;

	public ActionProcessWait(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Wait;
	}
}
