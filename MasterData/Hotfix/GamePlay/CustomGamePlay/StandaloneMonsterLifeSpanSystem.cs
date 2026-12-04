#define LOG_PUBLISH
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class StandaloneMonsterLifeSpanSystem : SystemBase, IExecuteSystem, ISystem
{
	private const int MaxSpawnPerFrame = 32;

	private const int MaxDespawnPerFrame = 64;

	public void Execute()
	{
		if (!GetWorld().IsStandalone)
		{
			return;
		}
		MonsterLifespanComponent singletonComponent = GetWorld().GetSingletonComponent<MonsterLifespanComponent>();
		if (singletonComponent == null)
		{
			return;
		}
		int num = 0;
		while (singletonComponent.WaitingSpawnStandaloneEntity.Count > 0 && num < 32)
		{
			MonsterSpawnInfo spawnInfo = singletonComponent.WaitingSpawnStandaloneEntity.Dequeue();
			MonsterStandaloneSpawnParameters monsterStandaloneSpawnParameters = GetWorld().AcquireEntitySpawnParameters<MonsterStandaloneEntityFactory, MonsterStandaloneSpawnParameters>(0u);
			if (monsterStandaloneSpawnParameters != null)
			{
				monsterStandaloneSpawnParameters.SpawnPosition = spawnInfo.SpawnPos;
				monsterStandaloneSpawnParameters.SpawnRotation = spawnInfo.SpawnRot;
				monsterStandaloneSpawnParameters.SpawnInfo = spawnInfo;
				if (GetWorld().CreateEntity<Game>(EEntityUsage.Replicated, monsterStandaloneSpawnParameters) != null)
				{
				}
				num++;
			}
			else
			{
				Log.Error($"[AI][Monster]:SpawnMonster Standalone but use Not MonsterStandaloneSpawnParameters ,MonsterInstanceId:{spawnInfo.MonsterInstanceId}, SpawnEventName:{spawnInfo.SpawnEventName}");
			}
		}
		int num2 = 0;
		while (singletonComponent.WaitingDeSpawnStandaloneEntity.Count > 0 && num2 < 64)
		{
			uint id = singletonComponent.WaitingDeSpawnStandaloneEntity.Dequeue();
			Entity entity = GetWorld().GetEntity(id);
			if (entity != null)
			{
				GetWorld().DestroyEntity(entity);
			}
			num2++;
		}
	}
}
