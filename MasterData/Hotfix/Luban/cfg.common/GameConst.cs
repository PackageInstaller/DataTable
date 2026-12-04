using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class GameConst : BeanBase
{
	public readonly int Id;

	public readonly int IntData;

	public readonly string StringData;

	public readonly List<int> IntArray;

	public readonly float FloatData;

	public readonly List<float> FloatArray;

	public readonly Dictionary<int, int> MapData;

	public readonly int[][] IntGroup;

	public const int __ID__ = -774629842;

	public GameConst(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		IntData = _buf.ReadInt();
		StringData = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		IntArray = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			IntArray.Add(item);
		}
		FloatData = _buf.ReadFloat();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		FloatArray = new List<float>(num2);
		for (int j = 0; j < num2; j++)
		{
			float item2 = _buf.ReadFloat();
			FloatArray.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		MapData = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			MapData.Add(key, value);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		IntGroup = new int[num4][];
		for (int l = 0; l < num4; l++)
		{
			int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num5];
			for (int m = 0; m < num5; m++)
			{
				int num6 = _buf.ReadInt();
				array[m] = num6;
			}
			IntGroup[l] = array;
		}
	}

	public static GameConst DeserializeGameConst(ByteBuf _buf)
	{
		return new GameConst(_buf);
	}

	public override int GetTypeId()
	{
		return -774629842;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",intData:" + IntData + ",stringData:" + StringData + ",intArray:" + StringUtil.CollectionToString(IntArray) + ",floatData:" + FloatData + ",floatArray:" + StringUtil.CollectionToString(FloatArray) + ",mapData:" + StringUtil.CollectionToString(MapData) + ",intGroup:" + StringUtil.CollectionToString(IntGroup) + ",}";
	}
}
