using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMonsterRefinerManaUpdate : ActionProcess
{
	public ControllerId m_controllerId;

	public int m_curMana;

	public int m_maxMana;

	public ActionProcessMonsterRefinerManaUpdate(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_MonsterRefinerManaUpdate;
	}
}
