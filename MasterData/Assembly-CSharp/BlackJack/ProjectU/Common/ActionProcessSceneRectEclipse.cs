using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneRectEclipse : ActionProcess
{
	public Grid2D m_startGrid;

	public Grid2D m_endGrid;

	public ActionProcessSceneRectEclipse(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SceneRectEclipse;
	}
}
