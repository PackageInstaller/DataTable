using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class MovePassThroughInfo
{
	public List<BattleGrid> m_path = new List<BattleGrid>();

	public List<BattleActorBase> m_passThroughActors = new List<BattleActorBase>();

	public int m_passThroughActorCount;

	public int m_passThroughEnemyCount;

	public int m_actorId;

	public void _0024kyA()
	{
		m_path.Clear();
		m_passThroughActors.Clear();
		m_passThroughActorCount = 0;
		m_passThroughEnemyCount = 0;
		m_actorId = 0;
	}
}
