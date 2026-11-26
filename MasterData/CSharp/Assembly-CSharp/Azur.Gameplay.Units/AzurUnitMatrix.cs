using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units;

public class AzurUnitMatrix : BasePlay
{
	private Dictionary<EWorldBasicType, Dictionary<EWorldObjectType, QueueMatrix<WorldUnit>>> m_WorldUnitPool;

	private Dictionary<Type, QueueMatrix<AzurUnit>> m_AzurUnitPool;

	protected override void OnCreate()
	{
		CommonPool<WorldUnit>.CreateInstance();
		m_WorldUnitPool = new Dictionary<EWorldBasicType, Dictionary<EWorldObjectType, QueueMatrix<WorldUnit>>>();
		m_AzurUnitPool = new Dictionary<Type, QueueMatrix<AzurUnit>>();
	}

	protected override void OnDispose()
	{
	}

	public void RemovePlayerUnit(AzurUnit unit)
	{
		unit.Dispose();
	}

	public WorldUnit ProduceWorldUnit(EWorldBasicType basicType, EWorldObjectType objectType)
	{
		if (m_WorldUnitPool.TryGetValue(basicType, out var value) && value.TryGetValue(objectType, out var value2) && value2.Count > 0 && value2.Count > 0)
		{
			return value2.Dequeue();
		}
		Type type = typeof(WorldUnit);
		if (WorldObjectDefine.worldUnitDict.ContainsKey(objectType))
		{
			type = WorldObjectDefine.worldUnitDict.get_Item(objectType);
		}
		else
		{
			switch (basicType)
			{
			case EWorldBasicType.None:
				type = typeof(WorldGoItem);
				break;
			case EWorldBasicType.Item:
				type = typeof(Azur.Gameplay.Units.World.WorldItem);
				break;
			case EWorldBasicType.NPC:
				type = typeof(WorldNpc);
				break;
			}
		}
		return Activator.CreateInstance(type) as WorldUnit;
	}

	public T ProduceWorldUnit<T>(EWorldBasicType basicType, EWorldObjectType objectType) where T : WorldUnit
	{
		if (m_WorldUnitPool.TryGetValue(basicType, out var value) && value.TryGetValue(objectType, out var value2) && value2.Count > 0)
		{
			return value2.Dequeue() as T;
		}
		return Activator.CreateInstance(typeof(T)) as T;
	}

	public void RecycleWorldUnit(WorldUnit unit)
	{
		if (!m_WorldUnitPool.TryGetValue(unit.BasicType, out var value))
		{
			value = new Dictionary<EWorldObjectType, QueueMatrix<WorldUnit>>();
			m_WorldUnitPool.Add(unit.BasicType, value);
		}
		if (!value.TryGetValue(unit.ObjectType, out var value2))
		{
			value2 = new QueueMatrix<WorldUnit>(2048);
			value.Add(unit.ObjectType, value2);
		}
		unit.Dispose();
		value2.Enqueue(unit);
	}

	public T ProduceAzurUnit<T>() where T : AzurUnit
	{
		if (m_AzurUnitPool.TryGetValue(typeof(T), out var value) && value.Count > 0)
		{
			return value.Dequeue() as T;
		}
		return Activator.CreateInstance(typeof(T)) as T;
	}

	public void RecycleAzurUnit(AzurUnit unit)
	{
		if (!m_AzurUnitPool.TryGetValue(unit.GetType(), out var value))
		{
			value = new QueueMatrix<AzurUnit>();
			m_AzurUnitPool.Add(unit.GetType(), value);
		}
		unit.Dispose();
		value.Enqueue(unit);
	}

	[Obsolete("GM清理临时使用的，外部逻辑不要调用")]
	public void ClearPool()
	{
		foreach (QueueMatrix<AzurUnit> value in m_AzurUnitPool.Values)
		{
			value.Clear();
		}
	}
}
