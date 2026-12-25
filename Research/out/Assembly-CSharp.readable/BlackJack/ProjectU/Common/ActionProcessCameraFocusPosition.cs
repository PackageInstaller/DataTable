using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCameraFocusPosition : ActionProcess
{
	public GridPosition m_position;

	public int m_speed;

	public bool m_immediatelyEnd;

	public ActionProcessCameraFocusPosition(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CameraFocusPosition;
	}
}
