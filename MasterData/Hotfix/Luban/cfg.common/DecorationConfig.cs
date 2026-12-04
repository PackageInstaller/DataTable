using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class DecorationConfig : BeanBase
{
	public readonly int Id;

	public readonly int Type;

	public readonly int Icon;

	public readonly string Prefab;

	public readonly int? Title;

	public readonly int RelevanceId;

	public readonly int Order;

	public readonly int Quality;

	public readonly int? Name;

	public readonly int? Explain;

	public readonly int[][] Condition;

	public readonly List<int> Item;

	public const int __ID__ = -578972203;

	public DecorationConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		Icon = _buf.ReadInt();
		Prefab = _buf.ReadString();
		if (_buf.ReadBool())
		{
			Title = _buf.ReadInt();
		}
		else
		{
			Title = null;
		}
		RelevanceId = _buf.ReadInt();
		Order = _buf.ReadInt();
		Quality = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Name = _buf.ReadInt();
		}
		else
		{
			Name = null;
		}
		if (_buf.ReadBool())
		{
			Explain = _buf.ReadInt();
		}
		else
		{
			Explain = null;
		}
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
		Item = new List<int>(num4);
		for (int k = 0; k < num4; k++)
		{
			int item = _buf.ReadInt();
			Item.Add(item);
		}
	}

	public static DecorationConfig DeserializeDecorationConfig(ByteBuf _buf)
	{
		return new DecorationConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -578972203;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",type:" + Type + ",icon:" + Icon + ",prefab:" + Prefab + ",title:" + Title + ",relevanceId:" + RelevanceId + ",order:" + Order + ",quality:" + Quality + ",name:" + Name + ",explain:" + Explain + ",condition:" + StringUtil.CollectionToString(Condition) + ",item:" + StringUtil.CollectionToString(Item) + ",}";
	}
}
