using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessResumeActorMaterial : ActionProcess
{
	public ActionProcessResumeActorMaterial(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ResumeActorMaterial;
	}
}
