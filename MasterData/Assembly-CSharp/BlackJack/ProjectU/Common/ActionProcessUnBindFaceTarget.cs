using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessUnBindFaceTarget : ActionProcess
{
	public ActionProcessUnBindFaceTarget(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_UnBindFaceTarget;
	}
}
