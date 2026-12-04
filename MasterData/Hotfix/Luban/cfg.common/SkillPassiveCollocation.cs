using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SkillPassiveCollocation : BeanBase
{
	public readonly int Id;

	public readonly int? Name;

	public readonly int? Des;

	public readonly List<int> BdGroupList;

	public const int __ID__ = 493878428;

	public SkillPassiveCollocation(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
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
			Des = _buf.ReadInt();
		}
		else
		{
			Des = null;
		}
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BdGroupList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			BdGroupList.Add(item);
		}
	}

	public static SkillPassiveCollocation DeserializeSkillPassiveCollocation(ByteBuf _buf)
	{
		return new SkillPassiveCollocation(_buf);
	}

	public override int GetTypeId()
	{
		return 493878428;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",des:" + Des + ",bdGroupList:" + StringUtil.CollectionToString(BdGroupList) + ",}";
	}
}
