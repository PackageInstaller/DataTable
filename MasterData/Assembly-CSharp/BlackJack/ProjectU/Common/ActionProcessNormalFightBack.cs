using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalFightBack : ActionProcessAttackBase
{
	public ActionProcessNormalFightBack(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_NormalFightBack;
	}
}
