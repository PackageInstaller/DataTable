using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public static class Game_RectInt_Extend
{
	public static void Serialize(this RectInt v, ByteBuf _buf)
	{
		_buf.WriteInt(v.X);
		_buf.WriteInt(v.Y);
		_buf.WriteInt(v.Width);
		_buf.WriteInt(v.Height);
	}

	public static RectInt Deserialize(this RectInt _, ByteBuf _buf)
	{
		return new RectInt
		{
			X = _buf.ReadInt(),
			Y = _buf.ReadInt(),
			Width = _buf.ReadInt(),
			Height = _buf.ReadInt()
		};
	}

	public static void SerializeList(this IReadOnlyList<RectInt> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<RectInt> DeserializeList(this IReadOnlyList<RectInt> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<RectInt> list = new List<RectInt>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(Deserialize(default, buf));
		}
		return list;
	}

	public static RectInt[] DeserializeArray(this RectInt[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		RectInt[] array = new RectInt[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Deserialize(default, buf);
		}
		return array;
	}
}
