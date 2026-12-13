using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessStartNextWave : ActionProcess
{
	public int m_wave;

	public bool m_isBoss;

	public ActionProcessStartNextWave(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_StartNextWave;
	}
}
