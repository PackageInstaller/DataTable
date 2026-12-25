using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Battle;

[Serializable]
public class WithDrawSnapShotTurnData
{
	public int TurnIndex;

	public List<WithDrawSnapShotActorData> PlayerDeadActors;

	public List<WithDrawSnapShotActorData> AliveEnemies;
}
