using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCutSceneEnd : ActionProcess
{
	public ActionProcessCutSceneEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_CutSceneEnd;
	}
}
