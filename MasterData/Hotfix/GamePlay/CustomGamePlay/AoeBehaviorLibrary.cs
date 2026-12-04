#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Reflection;
using CSnap.Core;

namespace CustomGamePlay;

public class AoeBehaviorLibrary
{
	public static Dictionary<EAoeBehaviorType, Dictionary<int, AoeBehaviorBase>> AoeBehaviorDic = new Dictionary<EAoeBehaviorType, Dictionary<int, AoeBehaviorBase>>();

	public static Dictionary<EAoeBenchMarkBehaviorType, AoeBenchMarkBehavior> AoeBenchMarkBehaviorDic = new Dictionary<EAoeBenchMarkBehaviorType, AoeBenchMarkBehavior>();

	public static List<Dictionary<EAoeBehaviorType, List<AoeBenchMarkBehavior>>> AoeBenchMarkBehaviorPool = new List<Dictionary<EAoeBehaviorType, List<AoeBenchMarkBehavior>>>();

	public static void InitAoeBehaviorLibrary()
	{
		AoeBehaviorDic.Clear();
		AoeBenchMarkBehaviorDic.Clear();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type[] types = assemblies[i].GetTypes();
			foreach (Type type in types)
			{
				if (type.GetCustomAttribute(typeof(AoeBehaviorTypeAttribute), inherit: false) is AoeBehaviorTypeAttribute attribute)
				{
					AddTypeClassToDictionary(type, attribute);
				}
				if (type.GetCustomAttribute(typeof(AoeBenchmarkBehaviorTypeAttribute), inherit: false) is AoeBenchmarkBehaviorTypeAttribute benchAttribute)
				{
					AddBenchTypeClassToDictionary(type, benchAttribute);
				}
			}
		}
	}

	public static Dictionary<EAoeBehaviorType, List<AoeBenchMarkBehavior>> AllocBenchMarkBehavior()
	{
		if (AoeBenchMarkBehaviorPool.Count > 0)
		{
			Dictionary<EAoeBehaviorType, List<AoeBenchMarkBehavior>> result = AoeBenchMarkBehaviorPool[AoeBenchMarkBehaviorPool.Count - 1];
			AoeBenchMarkBehaviorPool.RemoveAt(AoeBenchMarkBehaviorPool.Count - 1);
			return result;
		}
		return new Dictionary<EAoeBehaviorType, List<AoeBenchMarkBehavior>>();
	}

	public static void RecycleBenchMarkBehavior(Dictionary<EAoeBehaviorType, List<AoeBenchMarkBehavior>> behaviorDic)
	{
		foreach (KeyValuePair<EAoeBehaviorType, List<AoeBenchMarkBehavior>> item in behaviorDic)
		{
			if (item.Value != null)
			{
				List<AoeBenchMarkBehavior> value = item.Value;
				CommonObjectPool.Instance().RecycleContainerAllToPool(value);
				CollectionPool<List<AoeBenchMarkBehavior>, AoeBenchMarkBehavior>.Release(value);
			}
		}
		behaviorDic.Clear();
		AoeBenchMarkBehaviorPool.Add(behaviorDic);
	}

	private static void AddTypeClassToDictionary(Type type, AoeBehaviorTypeAttribute attribute)
	{
		int behaviorTypeIndex = attribute.BehaviorTypeIndex;
		EAoeBehaviorType aoeBehaviorType = attribute.AoeBehaviorType;
		AoeBehaviorDic.TryAdd(aoeBehaviorType, new Dictionary<int, AoeBehaviorBase>());
		if (GameConfigManager.TryDelayWrapLoader(type) is AoeBehaviorBase value && !AoeBehaviorDic[aoeBehaviorType].ContainsKey(behaviorTypeIndex))
		{
			AoeBehaviorDic[aoeBehaviorType].Add(behaviorTypeIndex, value);
		}
	}

	private static void AddBenchTypeClassToDictionary(Type type, AoeBenchmarkBehaviorTypeAttribute benchAttribute)
	{
		EAoeBenchMarkBehaviorType aoeBenchMarkBehaviorType = benchAttribute.AoeBenchMarkBehaviorType;
		if (GameConfigManager.TryDelayWrapLoader(type) is AoeBenchMarkBehavior aoeBenchMarkBehavior)
		{
			if (!AoeBenchMarkBehaviorDic.ContainsKey(aoeBenchMarkBehaviorType))
			{
				AoeBenchMarkBehaviorDic.TryAdd(aoeBenchMarkBehaviorType, aoeBenchMarkBehavior);
			}
			else
			{
				Log.Error("[Aoe]Aoe BenchMarkBehavior:" + aoeBenchMarkBehaviorType.ToString() + " Repeat, ClassName:" + aoeBenchMarkBehavior.GetType().Name);
			}
		}
		else
		{
			Log.Error("[Aoe]Aoe BenchMarkBehavior Wrong,Type:" + type.Name);
		}
	}
}
