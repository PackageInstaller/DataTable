using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeBgm : ActionProcess
{
	public string m_paramStr;

	public ActionProcessChangeBgm(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ChangeBgm;
	}
}
