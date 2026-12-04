using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class MonsterGroupSpawnSystem : ExecuteSystemBase<Game>
{
	public MonsterGroupSpawnSystem()
		: base((IMatcher)null)
	{
	}

	public override void Execute()
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		LevelModuleDataImpl_Ai moduleDataImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI);
		if (moduleDataImpl == null)
		{
			return;
		}
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(world, EModuleCfgType.AI);
		if (originalSceneConfig == null)
		{
			return;
		}
		foreach (KeyValuePair<string, uint> item in moduleDataImpl.MonsterGroupStage)
		{
			string key = item.Key;
			uint value = item.Value;
			if (!originalSceneConfig.GroupSpawnPointData.TryGetValue(key, out SceneAIGroupConfig value2))
			{
				continue;
			}
			uint value3 = 0u;
			moduleDataImpl.MonsterGroupEntityCount.TryGetValue(key, out value3);
			if (value2._StageLimitList[(int)value] - value3 == 0)
			{
				continue;
			}
			uint commandFrame = world.CommandFrame;
			if (moduleDataImpl.MonsterRefreshNextSecond.TryGetValue(key, out var value4))
			{
				if (commandFrame < value4)
				{
					continue;
				}
			}
			else
			{
				if (!moduleDataImpl.MonsterGroupFirstActiveStage.ContainsKey(key))
				{
					moduleDataImpl.MonsterRefreshNextSecond[key] = world.CommandFrame + world.CalcFrameAfterSecs(value2._SpawnLimitSecond);
					break;
				}
				moduleDataImpl.MonsterGroupFirstActiveStage.Remove(key);
			}
			MonsterUtility.MonsterGroupSpawnOnce(world, moduleDataImpl, key, value);
			moduleDataImpl.MonsterRefreshNextSecond.Remove(key);
		}
	}
}
