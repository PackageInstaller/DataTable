using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneObjSetActive : ActionProcess
{
	public List<int> m_idList;

	public bool m_active;

	public ActionProcessSceneObjSetActive(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SceneObjSetActive;
	}
}
