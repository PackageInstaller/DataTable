#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Reflection;
using CSnap.Core;

namespace CustomGamePlay;

public static class LaserBehaviorLibrary
{
	public static Dictionary<ELaserBehaviorType, Dictionary<int, List<LaserBehaviorBase>>> LaserBehaviorPool = new Dictionary<ELaserBehaviorType, Dictionary<int, List<LaserBehaviorBase>>>();

	public static T? AllocLaserBehavior<T>(ELaserBehaviorType behaviorType, int behaviorIndex) where T : LaserBehaviorBase
	{
		if (!LaserBehaviorPool.ContainsKey(behaviorType))
		{
			Log.Error("Laser行为池中不包含类型" + behaviorType);
			return null;
		}
		Dictionary<int, List<LaserBehaviorBase>> dictionary = LaserBehaviorPool[behaviorType];
		if (!dictionary.ContainsKey(behaviorIndex))
		{
			Log.Error("Laser行为" + behaviorType.ToString() + " 不包含实现类型 index:" + behaviorIndex);
			return null;
		}
		List<LaserBehaviorBase> list = dictionary[behaviorIndex];
		if (list.Count <= 1)
		{
			Type type = list[0].GetType();
			for (int i = 0; i < 10; i++)
			{
				LaserBehaviorBase item = (LaserBehaviorBase)GameConfigManager.TryDelayWrapLoader(type);
				list.Add(item);
			}
		}
		int index = list.Count - 1;
		LaserBehaviorBase laserBehaviorBase = list[index];
		list.RemoveAt(index);
		laserBehaviorBase.LaserBehaviorType = behaviorType;
		laserBehaviorBase.LaserBehaviorIndex = behaviorIndex;
		return (T)laserBehaviorBase;
	}

	public static void RecycleLaserBehavior(LaserBehaviorBase laserBehaviorBase)
	{
		ELaserBehaviorType laserBehaviorType = laserBehaviorBase.LaserBehaviorType;
		int laserBehaviorIndex = laserBehaviorBase.LaserBehaviorIndex;
		List<LaserBehaviorBase> list = LaserBehaviorPool[laserBehaviorType][laserBehaviorIndex];
		laserBehaviorBase.LaserBehaviorIndex = 0;
		laserBehaviorBase.LaserBehaviorType = ELaserBehaviorType.None;
		list.Add(laserBehaviorBase);
	}

	public static void InitLaserBehaviorLibrary()
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		List<Type> list = new List<Type>();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type[] types = assemblies[i].GetTypes();
			foreach (Type type in types)
			{
				if (type.GetCustomAttributes(typeof(LaserBehaviorTypeAttribute), inherit: false).Length != 0)
				{
					list.Add(type);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			Type type2 = list[k];
			if (type2.GetCustomAttribute(typeof(LaserBehaviorTypeAttribute)) is LaserBehaviorTypeAttribute { LaserBehaviorType: var laserBehaviorType, BehaviorTypeIndex: var behaviorTypeIndex })
			{
				List<LaserBehaviorBase> list2 = new List<LaserBehaviorBase>();
				Dictionary<int, List<LaserBehaviorBase>> dictionary = new Dictionary<int, List<LaserBehaviorBase>>();
				for (int l = 0; l < 20; l++)
				{
					LaserBehaviorBase item = (LaserBehaviorBase)GameConfigManager.TryDelayWrapLoader(type2);
					list2.Add(item);
				}
				dictionary.TryAdd(behaviorTypeIndex, list2);
				LaserBehaviorPool.TryAdd(laserBehaviorType, dictionary);
			}
		}
	}
}
