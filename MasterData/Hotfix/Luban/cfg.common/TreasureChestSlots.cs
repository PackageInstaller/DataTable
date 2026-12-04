using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class TreasureChestSlots : BeanBase
{
	public readonly int Id;

	public readonly int[][] Condition;

	public readonly Dictionary<int, int> Cost;

	public const int __ID__ = 49263814;

	public TreasureChestSlots(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			Condition[i] = array;
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		Cost = new Dictionary<int, int>(num4 * 3 / 2);
		for (int k = 0; k < num4; k++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			Cost.Add(key, value);
		}
	}

	public static TreasureChestSlots DeserializeTreasureChestSlots(ByteBuf _buf)
	{
		return new TreasureChestSlots(_buf);
	}

	public override int GetTypeId()
	{
		return 49263814;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Condition:" + StringUtil.CollectionToString(Condition) + ",Cost:" + StringUtil.CollectionToString(Cost) + ",}";
	}
}
