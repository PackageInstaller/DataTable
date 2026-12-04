using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class GamePlayTagConfig : BeanBase
{
	public readonly int Id;

	public readonly List<int> ChildTagList;

	public readonly int Icon;

	public const int __ID__ = 140666483;

	public GamePlayTagConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ChildTagList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ChildTagList.Add(item);
		}
		Icon = _buf.ReadInt();
	}

	public static GamePlayTagConfig DeserializeGamePlayTagConfig(ByteBuf _buf)
	{
		return new GamePlayTagConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 140666483;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",childTagList:" + StringUtil.CollectionToString(ChildTagList) + ",icon:" + Icon + ",}";
	}
}
