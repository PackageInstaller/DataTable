using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessTimeLine : ActionProcess
{
	public int m_timeLineId;

	public int m_actor;

	public int m_positionX;

	public int m_positionY;

	public int m_positionZ;

	public bool m_isLoopMode;

	public ActionProcessTimeLine(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_TimeLine;
	}
}
