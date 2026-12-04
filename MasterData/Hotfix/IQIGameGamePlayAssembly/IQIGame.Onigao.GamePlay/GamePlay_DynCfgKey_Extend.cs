using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class GamePlay_DynCfgKey_Extend
{
	public static void Serialize(this DynCfgKey v, ByteBuf _buf)
	{
		_buf.WriteBool(v.isDynamic);
		_buf.WriteInt(v.fixedKey);
		_buf.WriteString(v.dynamicKey);
	}

	public static DynCfgKey Deserialize(this DynCfgKey _, ByteBuf _buf)
	{
		return new DynCfgKey
		{
			isDynamic = _buf.ReadBool(),
			fixedKey = _buf.ReadInt(),
			dynamicKey = _buf.ReadString()
		};
	}

	public static void SerializeList(this IReadOnlyList<DynCfgKey> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<DynCfgKey> DeserializeList(this IReadOnlyList<DynCfgKey> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<DynCfgKey> list = new List<DynCfgKey>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(Deserialize(default, buf));
		}
		return list;
	}

	public static DynCfgKey[] DeserializeArray(this DynCfgKey[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		DynCfgKey[] array = new DynCfgKey[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Deserialize(default, buf);
		}
		return array;
	}
}
