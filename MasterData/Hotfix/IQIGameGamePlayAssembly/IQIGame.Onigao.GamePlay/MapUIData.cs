using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class MapUIData : IReusableClass
{
	public uint MaxStore => 1u;

	public List<MapUIEntityData> entities { get; } = new List<MapUIEntityData>();

	public static MapUIData Create()
	{
		return ClassPool<MapUIData>.Get();
	}

	public static MapUIEntityData CreateEntityData()
	{
		return ClassPool<MapUIEntityData>.Get();
	}

	public void Put2Pool()
	{
		ClassPool.Put(this);
	}

	public void OnReset()
	{
		foreach (MapUIEntityData entity in entities)
		{
			ClassPool<MapUIEntityData>.Put(entity);
		}
		entities.Clear();
	}
}
