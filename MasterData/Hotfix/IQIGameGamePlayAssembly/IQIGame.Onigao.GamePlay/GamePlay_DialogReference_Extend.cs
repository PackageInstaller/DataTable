using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class GamePlay_DialogReference_Extend
{
	public static void Serialize(this DialogReference v, ByteBuf _buf)
	{
		_buf.WriteBool(v != null);
		if (v != null)
		{
			_buf.WriteInt(v.activeCondition);
			_buf.WriteInt(v.dialog);
		}
	}

	public static DialogReference Deserialize(this DialogReference _, ByteBuf _buf)
	{
		if (!_buf.ReadBool())
		{
			return null;
		}
		return new DialogReference
		{
			activeCondition = _buf.ReadInt(),
			dialog = _buf.ReadInt()
		};
	}

	public static void SerializeList(this IReadOnlyList<DialogReference> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<DialogReference> DeserializeList(this IReadOnlyList<DialogReference> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<DialogReference> list = new List<DialogReference>(num);
		for (int i = 0; i < num; i++)
		{
			DialogReference _2 = null;
			list.Add(_2.Deserialize(buf));
		}
		return list;
	}

	public static DialogReference[] DeserializeArray(this DialogReference[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		DialogReference[] array = new DialogReference[num];
		for (int i = 0; i < num; i++)
		{
			DialogReference _2 = null;
			array[i] = _2.Deserialize(buf);
		}
		return array;
	}
}
