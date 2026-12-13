using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessBattleActorSignChange : ActionProcess
{
	public int m_actorId;

	public ActorSign? m_changeedSign;

	public ActionProcessBattleActorSignChange(int _1)
		: base(_1)
	{
		m_type = ProcessType.ProcessType_BattleActorSignChange;
	}
}
