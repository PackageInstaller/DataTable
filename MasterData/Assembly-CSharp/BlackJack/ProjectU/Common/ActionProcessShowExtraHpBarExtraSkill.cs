using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessShowExtraHpBarExtraSkill : ActionProcess
{
	public int m_skillId;

	public bool m_isShow;

	public ActionProcessShowExtraHpBarExtraSkill(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_ShowExtraHpBarExtraSkill;
	}
}
