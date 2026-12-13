using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessDialog : ActionProcess
{
	public int m_dialogId;

	public int m_dialogType;

	public ActionProcessDialog(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_Dialog;
	}
}
