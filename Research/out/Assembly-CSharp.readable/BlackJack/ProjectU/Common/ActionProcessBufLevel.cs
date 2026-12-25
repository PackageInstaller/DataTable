using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBufLevel : ActionProcess
{
	public int m_bufInstanceId;

	public int m_bufId;

	public int m_bufLevel;

	public int m_lifeTime;

	public ActionProcessBufLevel(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BuffLevel;
	}
}
