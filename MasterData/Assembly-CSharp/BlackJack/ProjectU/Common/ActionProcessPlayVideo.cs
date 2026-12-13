using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessPlayVideo : ActionProcess
{
	public int m_videoId;

	public bool m_isClose;

	public int m_immEndEvent;

	public bool m_canSkip;

	public ActionProcessPlayVideo(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_PlayVideo;
	}
}
