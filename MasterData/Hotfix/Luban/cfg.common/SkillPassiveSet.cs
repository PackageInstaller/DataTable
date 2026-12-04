using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class SkillPassiveSet : BeanBase
{
	public readonly int Id;

	public readonly int? Name;

	public readonly int Icon;

	public readonly List<int> BdGroupList;

	public readonly bool IsSet;

	public readonly int? Des;

	public const int __ID__ = 860057289;

	public SkillPassiveSet(ByteBuf _buf)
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
		Icon = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		BdGroupList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			BdGroupList.Add(item);
		}
		IsSet = _buf.ReadBool();
		if (_buf.ReadBool())
		{
			Des = _buf.ReadInt();
		}
		else
		{
			Des = null;
		}
	}

	public static SkillPassiveSet DeserializeSkillPassiveSet(ByteBuf _buf)
	{
		return new SkillPassiveSet(_buf);
	}

	public override int GetTypeId()
	{
		return 860057289;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",icon:" + Icon + ",bdGroupList:" + StringUtil.CollectionToString(BdGroupList) + ",isSet:" + IsSet + ",des:" + Des + ",}";
	}
}
