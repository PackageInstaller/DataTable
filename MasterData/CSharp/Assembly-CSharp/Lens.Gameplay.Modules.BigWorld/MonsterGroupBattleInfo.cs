using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterGroupBattleInfo : IClass
{
	public MonsterGroupBattleCacheType cacheType;

	public int overDyingMonsterId;

	public bool isNeedShowFinalEffect;

	public EnemyGroupUnit enemyGroup;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		cacheType = MonsterGroupBattleCacheType.None;
		overDyingMonsterId = 0;
		isNeedShowFinalEffect = false;
		enemyGroup = null;
	}
}
