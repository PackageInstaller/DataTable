using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessResumeActorMaterial : ActionProcess
{
	public ActionProcessResumeActorMaterial(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ResumeActorMaterial;
	}
}
