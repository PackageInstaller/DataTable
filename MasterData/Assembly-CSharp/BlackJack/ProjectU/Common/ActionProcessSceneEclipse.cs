using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneEclipse : ActionProcess
{
	public GridPosition m_position;

	public int m_duration;

	public int m_speed;

	public int m_eclipseType;

	public int m_eclipseStyle;

	public ActionProcessSceneEclipse(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SceneEclipse;
	}
}
