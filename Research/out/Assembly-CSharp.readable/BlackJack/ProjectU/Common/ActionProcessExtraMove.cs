using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExtraMove : ActionProcess
{
	public ActionProcessExtraMove(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ExtraMove;
	}
}
