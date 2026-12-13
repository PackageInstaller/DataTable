using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCameraFollow : ActionProcess
{
	public int m_followActorId;

	public ActionProcessCameraFollow(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CameraFollow;
	}
}
