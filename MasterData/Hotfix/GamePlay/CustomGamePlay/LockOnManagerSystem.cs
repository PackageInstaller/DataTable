using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class LockOnManagerSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem
{
	public LockOnManagerSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOf(ComponentIndex<Game, LockOnComponent>.value);
	}

	public void Initialize()
	{
		InitLockOnPrototypeDict();
	}

	public override void Execute()
	{
		base.Execute();
		World world = GetWorld();
		if (world.IsRunningDedicatedServer() || world.IsStandalone)
		{
			ExecuteServer();
		}
		else
		{
			ExecuteClient();
		}
	}

	private void ExecuteServer()
	{
		World world = GetWorld();
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		Dictionary<ELockOnExecuteType, ILockOnBase> lockOnPrototypeDict = world.GetSingletonComponent<LockOnPrototypeComponent>().LockOnPrototypeDict;
		Entity[] array = entities;
		foreach (Entity entity in array)
		{
			LockOnComponent component = entity.GetComponent<LockOnComponent, Game>();
			if (component == null)
			{
				continue;
			}
			foreach (LockOnData lockOnData in component.LockOnDataList)
			{
				HandleSingleLockOn(entity, lockOnData, lockOnPrototypeDict);
			}
		}
		array = entities;
		foreach (Entity entity2 in array)
		{
			LockOnComponent component2 = entity2.GetComponent<LockOnComponent, Game>();
			if (component2 == null)
			{
				continue;
			}
			int num = 0;
			while (num < component2.LockOnDataList.Count)
			{
				LockOnData obj = component2.LockOnDataList[num];
				if (obj.IsMarkRemove)
				{
					HandleRemoveSingleLockOn(entity2, obj, lockOnPrototypeDict);
					component2.LockOnDataList.RemoveAt(num);
					CommonObjectPool.Instance().RecycleToPool(ref obj);
				}
				else
				{
					num++;
				}
			}
		}
	}

	private void ExecuteClient()
	{
		World world = GetWorld();
		LockOnPrototypeComponent singletonComponent = world.GetSingletonComponent<LockOnPrototypeComponent>();
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity == null)
		{
			return;
		}
		LockOnComponent component = entity.GetComponent<LockOnComponent, Game>();
		if (component == null)
		{
			return;
		}
		foreach (LockOnData lockOnData in component.LockOnDataList)
		{
			HandleSingleLockOn(entity, lockOnData, singletonComponent.LockOnPrototypeDict);
		}
		Entity[] entities = m_Context.GetEntities(m_Matcher);
		foreach (Entity entity2 in entities)
		{
			LockOnComponent component2 = entity2.GetComponent<LockOnComponent, Game>();
			if (component2 == null)
			{
				continue;
			}
			int num = 0;
			while (num < component2.LockOnDataList.Count)
			{
				LockOnData obj = component2.LockOnDataList[num];
				if (obj.IsMarkRemove)
				{
					HandleRemoveSingleLockOn(entity2, obj, singletonComponent.LockOnPrototypeDict);
					component2.LockOnDataList.RemoveAt(num);
					CommonObjectPool.Instance().RecycleToPool(ref obj);
				}
				else
				{
					num++;
				}
			}
		}
	}

	private void HandleSingleLockOn(Entity entity, LockOnData lockOnData, Dictionary<ELockOnExecuteType, ILockOnBase> LockOnPrototypeDict)
	{
		if (!lockOnData.IsPaused && !lockOnData.IsMarkRemove)
		{
			int lockOnType = lockOnData.LockOnConfig.LockOnType;
			if (LockOnPrototypeDict.TryGetValue((ELockOnExecuteType)lockOnType, out ILockOnBase value))
			{
				value.OnExecute(GetWorld(), entity, lockOnData);
			}
		}
	}

	private void HandleRemoveSingleLockOn(Entity entity, LockOnData lockOnData, Dictionary<ELockOnExecuteType, ILockOnBase> LockOnPrototypeDict)
	{
		int lockOnType = lockOnData.LockOnConfig.LockOnType;
		if (LockOnPrototypeDict.TryGetValue((ELockOnExecuteType)lockOnType, out ILockOnBase value))
		{
			value.OnRemove(GetWorld(), entity, lockOnData);
		}
	}

	private void InitLockOnPrototypeDict()
	{
		Dictionary<ELockOnExecuteType, ILockOnBase> lockOnPrototypeDict = GetWorld().GetSingletonComponent<LockOnPrototypeComponent>().LockOnPrototypeDict;
		if (lockOnPrototypeDict.Count > 0)
		{
			return;
		}
		Type baseTyper = typeof(LockOnBase);
		foreach (Type item in from p in AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly s) => s.GetTypes())
			where p.IsClass && p.IsPublic && !p.IsAbstract && baseTyper.IsAssignableFrom(p)
			select p)
		{
			LockOnBase value = (LockOnBase)GameConfigManager.TryDelayWrapLoader(item);
			if (item.GetCustomAttribute(typeof(LockOnExecuteAttribute)) is LockOnExecuteAttribute { LockOnExecuteType: var lockOnExecuteType })
			{
				lockOnPrototypeDict[lockOnExecuteType] = value;
			}
		}
	}
}
