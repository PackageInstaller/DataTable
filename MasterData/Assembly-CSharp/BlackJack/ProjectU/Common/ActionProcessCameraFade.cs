using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCameraFade : ActionProcess
{
	public int m_mode;

	public float m_start;

	public float m_duration;

	public ActionProcessCameraFade(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CameraFade;
	}
}
