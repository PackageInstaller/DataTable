using System;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class LODContainer
{
	[SerializeField]
	public SerializableLOD[] SerializableLods;

	public LODContainer(LOD[] source)
	{
		SerializableLods = new SerializableLOD[source.Length];
		for (int i = 0; i < source.Length; i++)
		{
			SerializableLods[i] = new SerializableLOD(source[i]);
		}
	}

	public LOD[] GetLods()
	{
		if (SerializableLods == null)
		{
			return null;
		}
		LOD[] array = new LOD[SerializableLods.Length];
		for (int i = 0; i < SerializableLods.Length; i++)
		{
			if (i == SerializableLods.Length - 1)
			{
				SerializableLods[i].screenRelativeTransitionHeight = 0f;
			}
			array[i] = SerializableLods[i].ToLOD();
		}
		return array;
	}
}
