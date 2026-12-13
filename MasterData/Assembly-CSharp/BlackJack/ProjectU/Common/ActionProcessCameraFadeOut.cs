using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCameraFadeOut : ActionProcess
{
	public int m_blackFlag;

	public ActionProcessCameraFadeOut(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CameraFadeOut;
	}
}
