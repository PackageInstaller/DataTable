using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessFadeIn : ActionProcess
{
	public int m_fadeDuration;

	public int m_eventDuration;

	public ActionProcessFadeIn(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_FadeIn;
	}
}
