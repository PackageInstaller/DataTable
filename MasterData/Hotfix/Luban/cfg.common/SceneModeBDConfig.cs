using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SceneModeBDConfig : BeanBase
{
	public readonly int Id;

	public readonly int AllocateValueType;

	public readonly List<int> BDAllocateValue;

	public const int __ID__ = 2062689808;

	public SceneModeBDConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		AllocateValueType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BDAllocateValue = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			BDAllocateValue.Add(item);
		}
	}

	public static SceneModeBDConfig DeserializeSceneModeBDConfig(ByteBuf _buf)
	{
		return new SceneModeBDConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 2062689808;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",AllocateValueType:" + AllocateValueType + ",BDAllocateValue:" + StringUtil.CollectionToString(BDAllocateValue) + ",}";
	}
}
