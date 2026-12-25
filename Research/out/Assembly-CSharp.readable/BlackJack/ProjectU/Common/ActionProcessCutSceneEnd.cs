using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessCutSceneEnd : ActionProcess
{
	public ActionProcessCutSceneEnd(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_CutSceneEnd;
	}
}
