using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable;

public struct PlayableMonsterWaveInitData
{
	public string playableUnitName;

	public List<int> monsterGroupIdList;

	public EMonsterSpawnStrategy spawnStrategy;

	public List<float> monsterSpawnIntervals;

	public Action<EnemyGroupInstanceComponent> onEnemyGroupCreated;

	public Action onAllWaveEnemyDying;

	public Action<EnemyGroupUnit, int> onEnemyRemoved;
}
