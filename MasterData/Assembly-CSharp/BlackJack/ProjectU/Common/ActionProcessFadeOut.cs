using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessFadeOut : ActionProcess
{
	public int m_fadeDuration;

	public int m_eventDuration;

	public ActionProcessFadeOut(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_FadeOut;
	}
}
