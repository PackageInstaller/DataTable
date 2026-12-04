using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class GamePlay_ItemCidNumPair_Extend
{
	public static void Serialize(this ItemCidNumPair v, ByteBuf _buf)
	{
		_buf.WriteInt(v.cid);
		_buf.WriteInt(v.num);
	}

	public static ItemCidNumPair Deserialize(this ItemCidNumPair _, ByteBuf _buf)
	{
		return new ItemCidNumPair
		{
			cid = _buf.ReadInt(),
			num = _buf.ReadInt()
		};
	}

	public static void SerializeList(this IReadOnlyList<ItemCidNumPair> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<ItemCidNumPair> DeserializeList(this IReadOnlyList<ItemCidNumPair> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<ItemCidNumPair> list = new List<ItemCidNumPair>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(Deserialize(default, buf));
		}
		return list;
	}

	public static ItemCidNumPair[] DeserializeArray(this ItemCidNumPair[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		ItemCidNumPair[] array = new ItemCidNumPair[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Deserialize(default, buf);
		}
		return array;
	}
}
