using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class UnityEngine_Vector2_Extend
{
	public static void Serialize(this Vector2 v, ByteBuf _buf)
	{
		_buf.WriteFloat(v.x);
		_buf.WriteFloat(v.y);
	}

	public static Vector2 Deserialize(this Vector2 _, ByteBuf _buf)
	{
		return new Vector2
		{
			x = _buf.ReadFloat(),
			y = _buf.ReadFloat()
		};
	}

	public static void SerializeList(this IReadOnlyList<Vector2> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<Vector2> DeserializeList(this IReadOnlyList<Vector2> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<Vector2> list = new List<Vector2>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(Deserialize(default, buf));
		}
		return list;
	}

	public static Vector2[] DeserializeArray(this Vector2[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		Vector2[] array = new Vector2[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Deserialize(default, buf);
		}
		return array;
	}
}
