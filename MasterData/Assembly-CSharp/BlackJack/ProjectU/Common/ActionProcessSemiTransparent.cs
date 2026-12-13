using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSemiTransparent : ActionProcess
{
	public int m_fadeDuration;

	public int m_eventDuration;

	public float m_transparentValue;

	public ActionProcessSemiTransparent(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SemiTransparent;
	}
}
