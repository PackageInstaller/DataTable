using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessSceneObjSetRotation : ActionProcess
{
	public List<int> m_idList;

	public int m_x;

	public int m_y;

	public int m_z;

	public ActionProcessSceneObjSetRotation(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_SceneObjSetRotation;
	}
}
