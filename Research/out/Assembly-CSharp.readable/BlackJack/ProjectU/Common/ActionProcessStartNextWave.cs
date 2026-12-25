using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessStartNextWave : ActionProcess
{
	public int m_wave;

	public bool m_isBoss;

	public ActionProcessStartNextWave(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_StartNextWave;
	}
}
