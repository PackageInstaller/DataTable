using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExtraActive : ActionProcess
{
	public ActionProcessExtraActive(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ExtraActive;
	}
}
