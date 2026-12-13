using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCutSceneBegin : ActionProcess
{
	public ActionProcessCutSceneBegin(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CutSceneBegin;
	}
}
