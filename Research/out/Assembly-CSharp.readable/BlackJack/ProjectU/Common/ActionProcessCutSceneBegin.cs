using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCutSceneBegin : ActionProcess
{
	public ActionProcessCutSceneBegin(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CutSceneBegin;
	}
}
