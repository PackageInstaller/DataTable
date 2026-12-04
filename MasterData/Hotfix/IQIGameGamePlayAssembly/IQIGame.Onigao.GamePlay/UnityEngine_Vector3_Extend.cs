using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class UnityEngine_Vector3_Extend
{
	public static void Serialize(this Vector3 v, ByteBuf _buf)
	{
		_buf.WriteFloat(v.x);
		_buf.WriteFloat(v.y);
		_buf.WriteFloat(v.z);
	}

	public static Vector3 Deserialize(this Vector3 _, ByteBuf _buf)
	{
		return new Vector3
		{
			x = _buf.ReadFloat(),
			y = _buf.ReadFloat(),
			z = _buf.ReadFloat()
		};
	}

	public static void SerializeList(this IReadOnlyList<Vector3> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<Vector3> DeserializeList(this IReadOnlyList<Vector3> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<Vector3> list = new List<Vector3>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(Deserialize(default, buf));
		}
		return list;
	}

	public static Vector3[] DeserializeArray(this Vector3[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		Vector3[] array = new Vector3[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Deserialize(default, buf);
		}
		return array;
	}
}
