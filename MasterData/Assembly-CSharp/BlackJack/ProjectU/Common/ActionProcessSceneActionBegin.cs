using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneActionBegin : ActionProcess
{
	public int m_actionId;

	public int? m_bigBloodBossId;

	public ActionProcessSceneActionBegin(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SceneActionBegin;
	}
}
