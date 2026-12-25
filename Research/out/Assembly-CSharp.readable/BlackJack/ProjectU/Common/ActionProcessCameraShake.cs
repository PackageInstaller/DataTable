using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCameraShake : ActionProcess
{
	public float m_duration;

	public float m_amplitude;

	public int m_frequency;

	public ActionProcessCameraShake(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CameraShake;
	}
}
