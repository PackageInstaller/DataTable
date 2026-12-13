using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessExtraMove : ActionProcess
{
	public ActionProcessExtraMove(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ExtraMove;
	}
}
