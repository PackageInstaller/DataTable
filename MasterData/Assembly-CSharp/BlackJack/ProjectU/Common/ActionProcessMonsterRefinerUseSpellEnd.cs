using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessMonsterRefinerUseSpellEnd : ActionProcess
{
	public ControllerId m_controllerId;

	public ActionProcessMonsterRefinerUseSpellEnd(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_MonsterRefinerUseSpellEnd;
	}
}
