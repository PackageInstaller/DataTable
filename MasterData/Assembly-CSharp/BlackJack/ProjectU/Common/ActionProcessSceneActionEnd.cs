using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneActionEnd : ActionProcess
{
	public int m_actionId;

	public ActionProcessSceneActionEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SceneActionEnd;
	}
}
