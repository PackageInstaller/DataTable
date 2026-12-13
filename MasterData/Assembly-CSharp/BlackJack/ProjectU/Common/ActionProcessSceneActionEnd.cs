using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneActionEnd : ActionProcess
{
	public int m_actionId;

	public ActionProcessSceneActionEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SceneActionEnd;
	}
}
