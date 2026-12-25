using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSemiTransparent : ActionProcess
{
	public int m_fadeDuration;

	public int m_eventDuration;

	public float m_transparentValue;

	public ActionProcessSemiTransparent(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SemiTransparent;
	}
}
