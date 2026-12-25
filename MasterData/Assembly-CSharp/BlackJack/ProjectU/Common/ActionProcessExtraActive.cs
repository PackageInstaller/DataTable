using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExtraActive : ActionProcess
{
	public ActionProcessExtraActive(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ExtraActive;
	}
}
