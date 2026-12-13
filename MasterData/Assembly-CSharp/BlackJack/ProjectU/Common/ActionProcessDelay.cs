using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessDelay : ActionProcess
{
	public int m_delayTime;

	public bool m_ignoreTimeScale;

	public ActionProcessDelay(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Delay;
	}
}
