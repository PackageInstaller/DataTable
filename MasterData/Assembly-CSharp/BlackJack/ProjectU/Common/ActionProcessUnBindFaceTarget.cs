using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessUnBindFaceTarget : ActionProcess
{
	public ActionProcessUnBindFaceTarget(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_UnBindFaceTarget;
	}
}
