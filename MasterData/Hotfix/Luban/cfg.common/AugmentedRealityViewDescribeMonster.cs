using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AugmentedRealityViewDescribeMonster : BeanBase
{
	public readonly long MonsterId;

	public readonly int? Name;

	public readonly int? Describe;

	public readonly List<int> WeakDescribeIcon;

	public readonly int? WeakDescribe;

	public const int __ID__ = -1387346649;

	public AugmentedRealityViewDescribeMonster(ByteBuf _buf)
	{
		MonsterId = _buf.ReadLong();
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
			Describe = _buf.ReadInt();
		}
		else
		{
			Describe = null;
		}
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		WeakDescribeIcon = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			WeakDescribeIcon.Add(item);
		}
		if (_buf.ReadBool())
		{
			WeakDescribe = _buf.ReadInt();
		}
		else
		{
			WeakDescribe = null;
		}
	}

	public static AugmentedRealityViewDescribeMonster DeserializeAugmentedRealityViewDescribeMonster(ByteBuf _buf)
	{
		return new AugmentedRealityViewDescribeMonster(_buf);
	}

	public override int GetTypeId()
	{
		return -1387346649;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ monsterId:" + MonsterId + ",name:" + Name + ",describe:" + Describe + ",weakDescribeIcon:" + StringUtil.CollectionToString(WeakDescribeIcon) + ",weakDescribe:" + WeakDescribe + ",}";
	}
}
