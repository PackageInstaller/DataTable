using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessActorEffect : ActionProcess
{
	public int m_effectId;

	public int m_effectInstance;

	public BattleGrid m_battleGrid;

	public Grid2D m_dir;

	public ActionProcessActorEffect(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_ActorEffect;
	}
}
