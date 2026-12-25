using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneActorBlood : ActionProcess
{
	public bool m_isShowSceneBlood;

	public List<int> m_actorIds = new List<int>();

	public ActionProcessSceneActorBlood(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SceneActorBlood;
	}
}
