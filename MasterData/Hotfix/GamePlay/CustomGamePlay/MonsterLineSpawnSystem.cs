#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class MonsterLineSpawnSystem : ExecuteSystemBase<Game>
{
	private LevelModuleDataImpl_Ai subModuleImpl;

	private Dictionary<string, int> eventLevelDict = new Dictionary<string, int>();

	private Dictionary<ETeam, int> teamMonsterWaveIndex = new Dictionary<ETeam, int>();

	private VersionList<MonsterLineEnhanceBuffData> teamMonsterBuffChange = new VersionList<MonsterLineEnhanceBuffData>();

	public MonsterLineSpawnSystem()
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
		MatchPhaseBaseComponent singletonComponent = world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent == null || singletonComponent.CurrentMatchPhase != EGameMatchPhase.kMatchPhase3)
		{
			return;
		}
		uint num = math.max(0u, world.CommandFrame - singletonComponent.EnterMatchPhaseFrame);
		subModuleImpl = LevelUtils.GetModuleDataImpl<LevelModuleDataImpl_Ai>(world, EModuleCfgType.AI);
		if (subModuleImpl == null)
		{
			return;
		}
		OriginalSceneConfigRecord_AiSpawnPoint originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AiSpawnPoint>(world, EModuleCfgType.AI);
		if (originalSceneConfig == null)
		{
			return;
		}
		List<string> list = CollectionPool<List<string>, string>.Get();
		foreach (KeyValuePair<string, int> item in subModuleImpl.EventMonsterLineLevel)
		{
			string key = item.Key;
			int num2 = item.Value;
			if (originalSceneConfig.LineSpawnPointData.TryGetValue(key, out SceneAILineConfig value))
			{
				(int, int) tuple = subModuleImpl.CalcCurrentLineMonsterLevel(value);
				if (tuple.Item1 > num2)
				{
					(num2, _) = tuple;
					eventLevelDict[key] = tuple.Item1;
				}
				int num3 = (int)world.CalcFrameAfterSecs(value.RespawnInterval);
				if (subModuleImpl.EventMonsterNextRefreshFrame.TryGetValue(key, out var value2))
				{
					if (num < value2)
					{
						continue;
					}
					subModuleImpl.EventMonsterNextRefreshFrame[key] += num3;
				}
				else
				{
					subModuleImpl.EventMonsterNextRefreshFrame.Add(key, num3 + (int)num);
				}
				if (value.LineSpawnIDList.Count > num2)
				{
					if (teamMonsterWaveIndex.TryGetValue(value.BelongTeam, out var value3))
					{
						value3++;
					}
					if (value3 >= value.LineSpawnIDList[num2].Count)
					{
						value3 = 0;
					}
					teamMonsterWaveIndex[value.BelongTeam] = value3;
					if (value.LineSpawnIDList[num2].Count <= value3)
					{
						continue;
					}
					foreach (int item2 in value.LineSpawnIDList[num2][value3])
					{
						MonsterUtility.DynamicMonsterSpawn(world, key, 0f, bSpecificTeam: false, ECamp.kNone, item2);
					}
					List<MonsterLineEnhanceBuffData> list2 = subModuleImpl.CheckAndRemoveMonsterLineBuff(world, value.BelongTeam);
					if (list2.Count > 0)
					{
						teamMonsterBuffChange.AddRange(list2);
					}
				}
				else
				{
					Log.Error($"[MonsterLineSpawnSystem] 本质不应该走这里，此处为SpawnID数量小于阶段！eventName:{key} curLevel:{num2}");
				}
			}
			else
			{
				Log.Error($"[MonsterLineSpawnSystem] SceneAILineConfig not Current Level Config，{key} curLevel:{num2}");
				list.Add(key);
			}
		}
		if (list.Count > 0)
		{
			for (int num4 = list.Count - 1; num4 >= 0; num4--)
			{
				subModuleImpl.EventMonsterLineLevel.Remove(list[num4]);
			}
		}
		list.Clear();
		CollectionPool<List<string>, string>.Release(list);
		foreach (KeyValuePair<string, int> item3 in eventLevelDict)
		{
			subModuleImpl.EventMonsterLineLevel[item3.Key] = item3.Value;
		}
		eventLevelDict.Clear();
		if (teamMonsterBuffChange.Count > 0)
		{
			MonsterLineBuffChangeNotifyReliable oneObject = CommonObjectPool.Instance().GetOneObject<MonsterLineBuffChangeNotifyReliable>();
			oneObject.TeamMonsterBuffData = teamMonsterBuffChange;
			ReliableEventUtil.ServerSendReliableEvent(world, oneObject);
			teamMonsterBuffChange.Clear();
		}
	}
}
