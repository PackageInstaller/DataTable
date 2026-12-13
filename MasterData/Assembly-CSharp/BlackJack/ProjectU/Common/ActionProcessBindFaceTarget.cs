using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBindFaceTarget : ActionProcess
{
	public Grid2D m_targetLocation;

	public ActionProcessBindFaceTarget(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_BindFaceTarget;
	}
}
