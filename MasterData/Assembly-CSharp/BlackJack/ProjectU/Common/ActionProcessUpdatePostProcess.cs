using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessUpdatePostProcess : ActionProcess
{
	public int m_mapIndex;

	public ActionProcessUpdatePostProcess(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_UpdatePostProcess;
	}
}
