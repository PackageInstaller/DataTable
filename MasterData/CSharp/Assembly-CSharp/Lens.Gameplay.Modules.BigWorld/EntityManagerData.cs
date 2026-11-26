using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityManagerData : IEntityDataManager
{
	private Dictionary<Type, IDataOperate> m_DataType;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init()
	{
		m_DataType = AzurCollectionPool<Dictionary<Type, IDataOperate>, KeyValuePair<Type, IDataOperate>>.Get();
	}

	public IDataOperate GetDataOperate<T>() where T : IDataOperate
	{
		if (m_DataType.TryGetValue(typeof(T), out var value))
		{
			return value;
		}
		value = Activator.CreateInstance(typeof(T)) as IDataOperate;
		m_DataType.Add(typeof(T), value);
		return value;
	}

	public void OnReset()
	{
		Stop();
	}

	public void Clear()
	{
		m_DataType.Clear();
	}

	public void Stop()
	{
		AzurCollectionPool<Dictionary<Type, IDataOperate>, KeyValuePair<Type, IDataOperate>>.Release(m_DataType);
	}
}
