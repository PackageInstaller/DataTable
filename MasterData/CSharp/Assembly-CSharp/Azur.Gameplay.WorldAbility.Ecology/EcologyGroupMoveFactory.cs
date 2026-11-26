using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldAbility.Ecology;

public class EcologyGroupMoveFactory : IEcologyGroupMoveFactory
{
	private Dictionary<EGroupMoveType, Func<IEcologyMoveData, IGroupMoveStrategy>> m_CreateFuncDict = new Dictionary<EGroupMoveType, Func<IEcologyMoveData, IGroupMoveStrategy>>();

	public void Create()
	{
		m_CreateFuncDict.Add(EGroupMoveType.Snake, CreateSnakeMoveData);
	}

	public void Dispose()
	{
		m_CreateFuncDict.Clear();
	}

	private IGroupMoveStrategy CreateSnakeMoveData(IEcologyMoveData data)
	{
		GroupSnakeMoveStrategy groupSnakeMoveStrategy = ClassManager.Get<GroupSnakeMoveStrategy>();
		groupSnakeMoveStrategy.InitData(data);
		List<int> enemyIds = AzurCollectionPool<List<int>, int>.Get();
		GetGroupEnemyIds(data.GetGroupId(), ref enemyIds);
		groupSnakeMoveStrategy.SetEnemyIds(enemyIds);
		enemyIds.Clear();
		AzurCollectionPool<List<int>, int>.Release(enemyIds);
		return groupSnakeMoveStrategy;
	}

	private void GetGroupEnemyIds(int groupId, ref List<int> enemyIds)
	{
		WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(groupId);
		if (worldMapUnit == null || worldMapUnit.Group == null)
		{
			return;
		}
		for (int i = 0; i < worldMapUnit.Group.MaxEnemyCount; i++)
		{
			int entityIDByEnemyIndex = worldMapUnit.Group.GetEntityIDByEnemyIndex(i);
			if (entityIDByEnemyIndex > 0)
			{
				EntityHandle monsterEntity = EntityManager.GetMonsterEntity(entityIDByEnemyIndex);
				if (monsterEntity != null && monsterEntity.IsValid())
				{
					enemyIds.Add(entityIDByEnemyIndex);
				}
			}
		}
	}

	public IGroupMoveStrategy GetGroupMoveStrategy(IEcologyMoveData data)
	{
		return m_CreateFuncDict.get_Item(data.GetMoveType())(data);
	}

	public void FreeGroupMove(IGroupMoveStrategy data)
	{
		ClassManager.Free(data);
	}
}
