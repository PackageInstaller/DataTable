using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCameraFadeIn : ActionProcess
{
	public int m_blackFlag;

	public bool m_isOnTop;

	public ActionProcessCameraFadeIn(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CameraFadeIn;
	}
}
