using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSixXuanXuTalismanTask : ActionProcess
{
	public int m_talismanId;

	public int m_currentProgress;

	public bool m_isCompleted;

	public ActionProcessSixXuanXuTalismanTask(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SixXuanXuTalismanTask;
	}
}
