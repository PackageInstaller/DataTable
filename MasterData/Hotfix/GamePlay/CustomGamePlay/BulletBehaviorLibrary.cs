#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Reflection;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class BulletBehaviorLibrary
{
	public static Dictionary<EBulletBehaviorType, Dictionary<int, BulletBehaviorBase>> BulletBehaviorDic = new Dictionary<EBulletBehaviorType, Dictionary<int, BulletBehaviorBase>>();

	public static Dictionary<EBulletBenchMarkBehaviorType, BulletBenchMarkBehaviorBase> BulletBenchMarkBehaviorDic = new Dictionary<EBulletBenchMarkBehaviorType, BulletBenchMarkBehaviorBase>();

	public static List<Dictionary<EBulletBehaviorType, List<BulletBenchMarkBehaviorBase>>> BulletBenchMarkBehaviorPool = new List<Dictionary<EBulletBehaviorType, List<BulletBenchMarkBehaviorBase>>>();

	public static Dictionary<int, BulletLogicBehaviorGroup> BulletBehaviorGroupDic = new Dictionary<int, BulletLogicBehaviorGroup>();

	public static void InitBulletBehaviorLibrary()
	{
		BulletBehaviorDic.Clear();
		BulletBenchMarkBehaviorDic.Clear();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type[] types = assemblies[i].GetTypes();
			foreach (Type type in types)
			{
				if (type.GetCustomAttribute(typeof(BulletBehaviorTypeAttribute), inherit: false) is BulletBehaviorTypeAttribute attribute)
				{
					AddTypeClassToDictionary(type, attribute);
				}
				if (type.GetCustomAttribute(typeof(BulletBenchMarkBehaviorTypeAttribute), inherit: false) is BulletBenchMarkBehaviorTypeAttribute attribute2)
				{
					AddBenchTypeClassToDictionary(type, attribute2);
				}
			}
		}
	}

	public static void InitBulletBehaviorLibraryWithJson(World world)
	{
		InitBulletBehaviorLibrary();
	}

	public static BulletBehaviorBase? SpawnNewBehaviorClass(EBulletBehaviorType bulletBehaviorType, int behaviorIndex)
	{
		if (BulletBehaviorDic.ContainsKey(bulletBehaviorType) && BulletBehaviorDic[bulletBehaviorType].ContainsKey(behaviorIndex))
		{
			return CommonObjectPool.Instance().GetOneObject(BulletBehaviorDic[bulletBehaviorType][behaviorIndex].GetType()) as BulletBehaviorBase;
		}
		Log.Error("尝试获取行为失败，请检查，枚举:" + bulletBehaviorType.ToString() + " Index：" + behaviorIndex);
		return null;
	}

	public static BulletBehaviorBase? SpawnNewBehaviorClassWithParamAndInit(World world, Entity bulletEntity, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, EBulletBehaviorType bulletBehaviorType, int behaviorIndex, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		BulletBehaviorBase bulletBehaviorBase = SpawnNewBehaviorClass(bulletBehaviorType, behaviorIndex);
		if (bulletBehaviorBase != null)
		{
			bulletBehaviorBase.Init(bulletEntity, bulletModelBehavior.bulletAttribute.BulletTags, ref bulletModel, world);
			bulletBehaviorBase.AnalysisParam(bulletEntity, paramA, paramB, paramC, paramD, bulletModelBehavior, ref bulletModel, ref bulletSpawnParameterStruct);
			return bulletBehaviorBase;
		}
		return null;
	}

	private static void AddTypeClassToDictionary(Type type, BulletBehaviorTypeAttribute attribute)
	{
		int behaviorTypeIndex = attribute.BehaviorTypeIndex;
		EBulletBehaviorType bulletBehaviorType = attribute.BulletBehaviorType;
		BulletBehaviorDic.TryAdd(bulletBehaviorType, new Dictionary<int, BulletBehaviorBase>());
		if (GameConfigManager.TryDelayWrapLoader(type) is BulletBehaviorBase value)
		{
			if (!BulletBehaviorDic[bulletBehaviorType].ContainsKey(behaviorTypeIndex))
			{
				BulletBehaviorDic[bulletBehaviorType].Add(behaviorTypeIndex, value);
				return;
			}
			Log.Error("[Bullet]子弹行为:" + bulletBehaviorType.ToString() + "重复,index:" + behaviorTypeIndex + " ClassName:" + type.Name);
		}
		else
		{
			Log.Error("[Bullet]创建子弹行为时异常,Type类型:" + type.Name);
		}
	}

	private static void AddBenchTypeClassToDictionary(Type type, BulletBenchMarkBehaviorTypeAttribute attribute)
	{
		EBulletBenchMarkBehaviorType bulletBehaviorType = attribute.BulletBehaviorType;
		if (GameConfigManager.TryDelayWrapLoader(type) is BulletBenchMarkBehaviorBase value)
		{
			if (!BulletBenchMarkBehaviorDic.ContainsKey(bulletBehaviorType))
			{
				BulletBenchMarkBehaviorDic.TryAdd(bulletBehaviorType, value);
			}
		}
		else
		{
			Log.Error("[Bullet]Bullet BenchMarkBehavior Wrong,Type:" + type.Name);
		}
	}
}
