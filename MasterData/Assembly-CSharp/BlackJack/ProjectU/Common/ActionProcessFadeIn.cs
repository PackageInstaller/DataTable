using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessFadeIn : ActionProcess
{
	public int m_fadeDuration;

	public int m_eventDuration;

	public ActionProcessFadeIn(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_FadeIn;
	}
}
