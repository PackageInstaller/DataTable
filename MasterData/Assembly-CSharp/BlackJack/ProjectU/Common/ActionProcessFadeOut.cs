using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessFadeOut : ActionProcess
{
	public int m_fadeDuration;

	public int m_eventDuration;

	public ActionProcessFadeOut(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_FadeOut;
	}
}
