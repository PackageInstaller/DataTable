using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessNormalFightBack : ActionProcessAttackBase
{
	public ActionProcessNormalFightBack(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_NormalFightBack;
	}
}
