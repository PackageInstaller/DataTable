using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public static class Math_LVector2_Extend
{
	public static void Serialize(this LVector2 v, ByteBuf _buf)
	{
		_buf.WriteLong(v._x);
		_buf.WriteLong(v._y);
	}

	public static LVector2 Deserialize(this LVector2 _, ByteBuf _buf)
	{
		return new LVector2
		{
			_x = _buf.ReadLong(),
			_y = _buf.ReadLong()
		};
	}

	public static void SerializeList(this IReadOnlyList<LVector2> list, ByteBuf buf)
	{
		int num = list?.Count ?? 0;
		buf.WriteInt(num);
		for (int i = 0; i < num; i++)
		{
			list.get_Item(i).Serialize(buf);
		}
	}

	public static List<LVector2> DeserializeList(this IReadOnlyList<LVector2> _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		List<LVector2> list = new List<LVector2>(num);
		for (int i = 0; i < num; i++)
		{
			list.Add(Deserialize(default, buf));
		}
		return list;
	}

	public static LVector2[] DeserializeArray(this LVector2[] _, ByteBuf buf)
	{
		int num = buf.ReadInt();
		LVector2[] array = new LVector2[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Deserialize(default, buf);
		}
		return array;
	}
}
