using System;

namespace Azur.Gameplay.WorldPlayable;

public struct PlayableMonsterWaveInitByTagsData
{
	public string playableUnitName;

	public string[] waveTags;

	public Action<EnemyGroupInstanceComponent> onEnemyGroupCreated;

	public Action<int> onWaveAllEnemyCreated;
}
