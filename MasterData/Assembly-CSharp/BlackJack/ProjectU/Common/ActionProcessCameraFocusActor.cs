using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCameraFocusActor : ActionProcess
{
	public int m_actorId;

	public int m_speed;

	public bool m_immediatelyEnd;

	public ActionProcessCameraFocusActor(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CameraFocusActor;
	}
}
