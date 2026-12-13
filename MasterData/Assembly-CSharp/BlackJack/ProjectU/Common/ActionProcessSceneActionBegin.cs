using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneActionBegin : ActionProcess
{
	public int m_actionId;

	public int? m_bigBloodBossId;

	public ActionProcessSceneActionBegin(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SceneActionBegin;
	}
}
