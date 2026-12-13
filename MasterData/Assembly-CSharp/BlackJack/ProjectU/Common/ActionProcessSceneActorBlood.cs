using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneActorBlood : ActionProcess
{
	public bool m_isShowSceneBlood;

	public List<int> m_actorIds = new List<int>();

	public ActionProcessSceneActorBlood(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_SceneActorBlood;
	}
}
