using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessWait : ActionProcess
{
	public float m_duration;

	public ActionProcessWait(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Wait;
	}
}
