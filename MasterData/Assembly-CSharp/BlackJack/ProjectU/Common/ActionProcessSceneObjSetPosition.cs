using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneObjSetPosition : ActionProcess
{
	public List<int> m_idList;

	public int m_x;

	public int m_y;

	public int m_z;

	public ActionProcessSceneObjSetPosition(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SceneObjSetPosition;
	}
}
