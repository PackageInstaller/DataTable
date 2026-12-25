using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMonsterRefinerManaUpdate : ActionProcess
{
	public ControllerId m_controllerId;

	public int m_curMana;

	public int m_maxMana;

	public ActionProcessMonsterRefinerManaUpdate(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_MonsterRefinerManaUpdate;
	}
}
