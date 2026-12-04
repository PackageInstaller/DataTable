#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class OriginalSceneConfigRecord_AiSpawnPoint : OriginalSceneConfigBase
{
	private List<SceneSplineDataConfig> splineDataConfigs = new List<SceneSplineDataConfig>();

	public Dictionary<uint, List<int>> GroupSplineDic = new Dictionary<uint, List<int>>(2);

	public Dictionary<int, SceneSplineDataConfig> SplineConfigDic = new Dictionary<int, SceneSplineDataConfig>();

	private Dictionary<string, List<SceneAIConfig>> staticMonsterGroups = new Dictionary<string, List<SceneAIConfig>>();

	private Dictionary<int, List<string>> staticAreaMonsterGroups = new Dictionary<int, List<string>>();

	private Dictionary<string, List<SceneAIConfig>> dynamicMonsterGroups = new Dictionary<string, List<SceneAIConfig>>();

	private Dictionary<string, SceneAIGroupConfig> groupSpawnPointData = new Dictionary<string, SceneAIGroupConfig>();

	private Dictionary<string, SceneAILineConfig> lineSpawnPointData = new Dictionary<string, SceneAILineConfig>();

	private List<SceneAIDodgePointConfig> sceneAIDodgePointConfigs = new List<SceneAIDodgePointConfig>();

	public List<SceneSplineDataConfig> SplineDataConfigs => splineDataConfigs;

	public Dictionary<string, List<SceneAIConfig>> StaticMonsterGroups => staticMonsterGroups;

	public Dictionary<int, List<string>> StaticAreaMonsterGroups => staticAreaMonsterGroups;

	public Dictionary<string, List<SceneAIConfig>> DynamicMonsterGroups => dynamicMonsterGroups;

	public Dictionary<string, SceneAIGroupConfig> GroupSpawnPointData => groupSpawnPointData;

	public Dictionary<string, SceneAILineConfig> LineSpawnPointData => lineSpawnPointData;

	public List<SceneAIDodgePointConfig> SceneAIDodgePointConfigs => sceneAIDodgePointConfigs;

	public void Init(AISpawnConfig? allAISpawnConfig)
	{
		Clear();
		if (allAISpawnConfig == null)
		{
			Log.Error("[AISpawnPoint][Configs]:AddSubModuleConfigInfo allAISpawnConfig NULL");
			return;
		}
		if (allAISpawnConfig.m_GroupSpawnPointData != null)
		{
			for (int i = 0; i < allAISpawnConfig.m_GroupSpawnPointData.Count; i++)
			{
				SceneAIGroupConfig sceneAIGroupConfig = allAISpawnConfig.m_GroupSpawnPointData[i];
				groupSpawnPointData[sceneAIGroupConfig._EventName] = sceneAIGroupConfig;
			}
		}
		if (allAISpawnConfig.m_LineSpawnPointData != null)
		{
			for (int j = 0; j < allAISpawnConfig.m_LineSpawnPointData.Count; j++)
			{
				SceneAILineConfig sceneAILineConfig = allAISpawnConfig.m_LineSpawnPointData[j];
				lineSpawnPointData[sceneAILineConfig.EventName] = sceneAILineConfig;
			}
		}
		if (allAISpawnConfig.m_SplineLineData != null)
		{
			for (int k = 0; k < allAISpawnConfig.m_SplineLineData.Count; k++)
			{
				SceneSplineDataConfig sceneSplineDataConfig = allAISpawnConfig.m_SplineLineData[k];
				splineDataConfigs.Add(sceneSplineDataConfig);
				SplineConfigDic[sceneSplineDataConfig._PatrolLineID] = sceneSplineDataConfig;
				if (sceneSplineDataConfig._Type == SplineType.Bot)
				{
					if (!GroupSplineDic.TryGetValue((uint)sceneSplineDataConfig._IntParam, out List<int> value))
					{
						value = new List<int>();
						GroupSplineDic.Add((uint)sceneSplineDataConfig._IntParam, value);
					}
					value.Add(sceneSplineDataConfig._PatrolLineID);
				}
			}
		}
		if (allAISpawnConfig.m_AIDodgeData != null)
		{
			for (int l = 0; l < allAISpawnConfig.m_AIDodgeData.Count; l++)
			{
				SceneAIDodgePointConfig item = allAISpawnConfig.m_AIDodgeData[l];
				sceneAIDodgePointConfigs.Add(item);
			}
		}
		if (allAISpawnConfig.m_StaticSpawnPoint != null)
		{
			foreach (SceneAIConfig item2 in allAISpawnConfig.m_StaticSpawnPoint)
			{
				if (!staticMonsterGroups.ContainsKey(item2._EventName))
				{
					staticMonsterGroups.Add(item2._EventName, new List<SceneAIConfig>());
				}
				staticMonsterGroups[item2._EventName].Add(item2);
				if (!staticAreaMonsterGroups.ContainsKey(item2._BelongExportAreaId))
				{
					staticAreaMonsterGroups.Add(item2._BelongExportAreaId, new List<string>());
				}
				if (!staticAreaMonsterGroups[item2._BelongExportAreaId].Contains(item2._EventName))
				{
					staticAreaMonsterGroups[item2._BelongExportAreaId].Add(item2._EventName);
				}
			}
		}
		if (allAISpawnConfig.m_DynamicSpawnPoint == null)
		{
			return;
		}
		foreach (SceneAIConfig item3 in allAISpawnConfig.m_DynamicSpawnPoint)
		{
			if (!dynamicMonsterGroups.ContainsKey(item3._EventName))
			{
				dynamicMonsterGroups.Add(item3._EventName, new List<SceneAIConfig>());
			}
			dynamicMonsterGroups[item3._EventName].Add(item3);
		}
	}

	public void Clear()
	{
		splineDataConfigs.Clear();
		staticMonsterGroups.Clear();
		dynamicMonsterGroups.Clear();
		groupSpawnPointData.Clear();
		GroupSplineDic.Clear();
	}

	public (float3, float3) GetEventPosAndRot(string eventName)
	{
		(float3, float3) result = default;
		float3 item = default;
		float3 item2 = default;
		if (dynamicMonsterGroups.ContainsKey(eventName) && dynamicMonsterGroups[eventName].Count > 0)
		{
			foreach (SceneAIConfig item3 in dynamicMonsterGroups[eventName])
			{
				item += item3._Center.ToFloat3();
				item2 += item3._Rotation.ToFloat3();
			}
			item /= (float)dynamicMonsterGroups[eventName].Count;
			item2 /= (float)dynamicMonsterGroups[eventName].Count;
			result.Item1 = item;
			result.Item2 = item2;
		}
		return result;
	}
}
