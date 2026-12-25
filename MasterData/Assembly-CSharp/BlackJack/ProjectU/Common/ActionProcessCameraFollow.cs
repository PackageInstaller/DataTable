using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCameraFollow : ActionProcess
{
	public int m_followActorId;

	public ActionProcessCameraFollow(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CameraFollow;
	}
}
