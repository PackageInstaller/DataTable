using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCameraFocusPositionByTime : ActionProcess
{
	public GridPosition m_position;

	public int m_time;

	public bool m_immediatelyEnd;

	public ActionProcessCameraFocusPositionByTime(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CameraFocusPositionByTime;
	}
}
