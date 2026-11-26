using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class PrologueProxy : SceneProxy
{
	private int m_StoryId = 100601;

	protected override void OnScenePrepared(VarList args)
	{
		base.OnScenePrepared(args);
	}

	protected override void OnStart()
	{
		PlayStory();
	}

	private void PlayStory()
	{
		OnStoryEnd(worldId);
	}

	private void OnStoryEnd(int id)
	{
		IReadOnlyList<int> worldMapsByCityId = TDWorldmapTable.GetWorldMapsByCityId(worldId);
		if (worldMapsByCityId == null || worldMapsByCityId.Count == 0)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < worldMapsByCityId.Count; i++)
		{
			num = worldMapsByCityId.get_Item(i);
			if (GetWorldObjectType(num, out var type) && (type == EWorldObjectType.RandomEnemies || type == EWorldObjectType.FixedEnemies || type == EWorldObjectType.AffixBoss))
			{
				num = worldMapsByCityId.get_Item(i);
				break;
			}
		}
		WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(num);
		if (worldMapUnit?.Group != null)
		{
			worldMapUnit.Group.TryEnterBattleWithAround();
		}
		else
		{
			AzurWorld.service.map.MarkObjectActiveState(num, isActive: true);
		}
	}

	private bool GetWorldObjectType(int worldObjId, out EWorldObjectType type)
	{
		type = EWorldObjectType.None;
		TDWorldmap data = TDWorldmapTable.GetData(worldObjId, worldId);
		if (data == null)
		{
			return false;
		}
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2 == null)
		{
			return false;
		}
		type = data2.GetObjectType();
		return true;
	}
}
