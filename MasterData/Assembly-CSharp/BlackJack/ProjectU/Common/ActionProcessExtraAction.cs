using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExtraAction : ActionProcess
{
	public bool m_isTriggeredByOugi;

	public ActionProcessExtraAction(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ExtraAction;
	}
}
