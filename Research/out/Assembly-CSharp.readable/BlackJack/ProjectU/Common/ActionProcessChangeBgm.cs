using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessChangeBgm : ActionProcess
{
	public string m_paramStr;

	public ActionProcessChangeBgm(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ChangeBgm;
	}
}
