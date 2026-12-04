using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SURectified : BeanBase
{
	public readonly int Id;

	public readonly List<float> SizeWeight;

	public const int __ID__ = 909756770;

	public SURectified(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		SizeWeight = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			float item = _buf.ReadFloat();
			SizeWeight.Add(item);
		}
	}

	public static SURectified DeserializeSURectified(ByteBuf _buf)
	{
		return new SURectified(_buf);
	}

	public override int GetTypeId()
	{
		return 909756770;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",SizeWeight:" + StringUtil.CollectionToString(SizeWeight) + ",}";
	}
}
