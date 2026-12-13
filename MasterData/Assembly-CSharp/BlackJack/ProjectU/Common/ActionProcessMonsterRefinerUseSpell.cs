using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMonsterRefinerUseSpell : ActionProcess
{
	public ControllerId m_controllerId;

	public CardRecord m_record;

	public ActionProcessMonsterRefinerUseSpell(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_MonsterRefinerUseSpell;
	}
}
