using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class Framework_Vector3Int_Extend
{
	public static void Serialize(this Vector3Int v, ByteBuf _buf)
	{
		_buf.WriteInt(v.x);
		_buf.WriteInt(v.y);
		_buf.WriteInt(v.z);
	}

	public static Vector3Int Deserialize(this Vector3Int _, ByteBuf _buf)
	{
		return new Vector3Int
		{
			x = _buf.ReadInt(),
			y = _buf.ReadInt(),
			z = _buf.ReadInt()
		};
	}

	public static void SerializeList(this IReadOnlyList<Vector3Int> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<Vector3Int> DeserializeList(this IReadOnlyList<Vector3Int> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<Vector3Int> list = new List<Vector3Int>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(Deserialize(default, buf));
		}
		return list;
	}

	public static Vector3Int[] DeserializeArray(this Vector3Int[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		Vector3Int[] array = new Vector3Int[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Deserialize(default, buf);
		}
		return array;
	}
}
