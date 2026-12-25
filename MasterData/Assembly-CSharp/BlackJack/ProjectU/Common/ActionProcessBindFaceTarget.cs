using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBindFaceTarget : ActionProcess
{
	public Grid2D m_targetLocation;

	public ActionProcessBindFaceTarget(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_BindFaceTarget;
	}
}
