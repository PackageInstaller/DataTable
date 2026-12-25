using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExtraAction : ActionProcess
{
	public bool m_isTriggeredByOugi;

	public ActionProcessExtraAction(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ExtraAction;
	}
}
