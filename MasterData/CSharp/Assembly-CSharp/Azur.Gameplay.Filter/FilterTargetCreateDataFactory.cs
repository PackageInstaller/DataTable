using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.Filter;

public static class FilterTargetCreateDataFactory
{
	public static BaseFilterTargetCreateData MakeCreateData(FilterTargetData instanceData, FilterTargetData templateData)
	{
		if (instanceData == null || instanceData.filterTargetType == EFilterTargetType.None)
		{
			return MakeCreateData(templateData);
		}
		return MakeCreateData(instanceData);
	}

	public static BaseFilterTargetCreateData MakeCreateData(FilterTargetData data)
	{
		if (data == null)
		{
			MJLog.LogError("Make FilterTargetCreateData Failed. No Valid Data.", ELogModule.World);
			return null;
		}
		switch (data.filterTargetType)
		{
		case EFilterTargetType.EnemyId:
		{
			EnemyIdFilterTargetCreateData enemyIdFilterTargetCreateData = ClassManager.Get<EnemyIdFilterTargetCreateData>();
			enemyIdFilterTargetCreateData.enemyId = data.id;
			return enemyIdFilterTargetCreateData;
		}
		case EFilterTargetType.GameplayTag:
		{
			GameplayTagFilterTargetCreateData gameplayTagFilterTargetCreateData = ClassManager.Get<GameplayTagFilterTargetCreateData>();
			gameplayTagFilterTargetCreateData.gameplayTag = data.gameplayTag;
			return gameplayTagFilterTargetCreateData;
		}
		case EFilterTargetType.AnyEnemy:
			return ClassManager.Get<AnyEnemyFilterTargetCreateData>();
		case EFilterTargetType.SpawnerId:
		{
			SpawnerIdTargetCreateData spawnerIdTargetCreateData = ClassManager.Get<SpawnerIdTargetCreateData>();
			spawnerIdTargetCreateData.spawnerId = data.id;
			return spawnerIdTargetCreateData;
		}
		default:
			MJLog.LogError("Make FilterTargetCreateData Failed. No Valid Data.", ELogModule.World);
			return null;
		}
	}
}
