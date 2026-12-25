using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessDelay : ActionProcess
{
	public int m_delayTime;

	public bool m_ignoreTimeScale;

	public ActionProcessDelay(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_Delay;
	}
}
