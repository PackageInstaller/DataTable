using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class UnityEngine_Vector2Int_Extend
{
	public static void Serialize(this Vector2Int v, ByteBuf _buf)
	{
	}

	public static Vector2Int Deserialize(this Vector2Int _, ByteBuf _buf)
	{
		return default;
	}

	public static void SerializeList(this IReadOnlyList<Vector2Int> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<Vector2Int> DeserializeList(this IReadOnlyList<Vector2Int> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<Vector2Int> list = new List<Vector2Int>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(Deserialize(default, buf));
		}
		return list;
	}

	public static Vector2Int[] DeserializeArray(this Vector2Int[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		Vector2Int[] array = new Vector2Int[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Deserialize(default, buf);
		}
		return array;
	}
}
