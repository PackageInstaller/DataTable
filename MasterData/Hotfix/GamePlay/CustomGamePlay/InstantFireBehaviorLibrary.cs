#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Reflection;
using CSnap.Core;

namespace CustomGamePlay;

public class InstantFireBehaviorLibrary
{
	public static Dictionary<EInstantFireBehaviorType, Dictionary<int, InstantFireBehaviorBase>> InstantFireBehaviorDic = new Dictionary<EInstantFireBehaviorType, Dictionary<int, InstantFireBehaviorBase>>();

	public static void InitInstantFireBehaviorLibrary()
	{
		InstantFireBehaviorDic.Clear();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type[] types = assemblies[i].GetTypes();
			foreach (Type type in types)
			{
				if (type.GetCustomAttribute(typeof(InstantFireBehaviorTypeAttribute), inherit: false) is InstantFireBehaviorTypeAttribute attribute)
				{
					AddTypeClassToDictionary(type, attribute);
				}
			}
		}
	}

	private static InstantFireBehaviorBase? SpawnNewBehaviorClass(EInstantFireBehaviorType instantFireBehaviorType, int behaviorFuncType)
	{
		if (InstantFireBehaviorDic.ContainsKey(instantFireBehaviorType) && InstantFireBehaviorDic[instantFireBehaviorType].ContainsKey(behaviorFuncType))
		{
			return CommonObjectPool.Instance().GetOneObject(InstantFireBehaviorDic[instantFireBehaviorType][behaviorFuncType].GetType()) as InstantFireBehaviorBase;
		}
		Log.Error("[InstantFireBullet] 尝试获取行为失败 请检查枚举:" + instantFireBehaviorType.ToString() + " FuncType：" + behaviorFuncType);
		return null;
	}

	public static InstantFireBehaviorBase? SpawnNewBehaviorClassWithParamAndInit(World world, InstantFireBullet bullet, ref FInstantFireBulletModel fInstantFireBulletModel, EInstantFireBehaviorType behaviorType, int behaviorFuncType, List<int> paramA, List<int> paramB)
	{
		InstantFireBehaviorBase instantFireBehaviorBase = SpawnNewBehaviorClass(behaviorType, behaviorFuncType);
		if (instantFireBehaviorBase != null)
		{
			instantFireBehaviorBase.Init(world, bullet, ref fInstantFireBulletModel);
			instantFireBehaviorBase.AnalysisParam(bullet, paramA, paramB, ref fInstantFireBulletModel);
			instantFireBehaviorBase.InitPostAnalysisParam(world, bullet, ref fInstantFireBulletModel);
			return instantFireBehaviorBase;
		}
		return null;
	}

	public static void RecycleInstantFireBehavior(ref InstantFireBehaviorBase instantFireBehaviorBase)
	{
		CommonObjectPool.Instance().RecycleToPool(ref instantFireBehaviorBase);
	}

	private static void AddTypeClassToDictionary(Type type, InstantFireBehaviorTypeAttribute attribute)
	{
		EInstantFireBehaviorType instantFireBehaviorType = attribute.InstantFireBehaviorType;
		int behaviorFuncType = attribute.BehaviorFuncType;
		InstantFireBehaviorDic.TryAdd(instantFireBehaviorType, new Dictionary<int, InstantFireBehaviorBase>());
		if (GameConfigManager.TryDelayWrapLoader(type) is InstantFireBehaviorBase instantFireBehaviorBase)
		{
			if (!InstantFireBehaviorDic[instantFireBehaviorType].ContainsKey(behaviorFuncType))
			{
				InstantFireBehaviorDic[instantFireBehaviorType].Add(behaviorFuncType, instantFireBehaviorBase);
				return;
			}
			Log.Error("[InstantFireBullet] 添加射线检测子弹行为失败:" + instantFireBehaviorType.ToString() + " FuncType重复:" + behaviorFuncType + " TypeName:" + instantFireBehaviorBase.GetType().Name);
		}
		else
		{
			Log.Error("[InstantFireBullet] 创建射线检测子弹行为失败: TypeName:" + type.Name);
		}
	}
}
