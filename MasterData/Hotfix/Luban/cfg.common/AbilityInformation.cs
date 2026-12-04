using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class AbilityInformation : BeanBase
{
	public readonly int Id;

	public readonly int Level;

	public readonly int Name;

	public readonly int Type;

	public readonly int? Explain;

	public readonly List<float> Param;

	public readonly int Icon;

	public readonly string Video;

	public readonly int Photo;

	public const int __ID__ = -1637370203;

	public AbilityInformation(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Level = _buf.ReadInt();
		Name = _buf.ReadInt();
		Type = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Explain = _buf.ReadInt();
		}
		else
		{
			Explain = null;
		}
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Param = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			float item = _buf.ReadFloat();
			Param.Add(item);
		}
		Icon = _buf.ReadInt();
		Video = _buf.ReadString();
		Photo = _buf.ReadInt();
	}

	public static AbilityInformation DeserializeAbilityInformation(ByteBuf _buf)
	{
		return new AbilityInformation(_buf);
	}

	public override int GetTypeId()
	{
		return -1637370203;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",level:" + Level + ",name:" + Name + ",type:" + Type + ",explain:" + Explain + ",param:" + StringUtil.CollectionToString(Param) + ",Icon:" + Icon + ",video:" + Video + ",photo:" + Photo + ",}";
	}
}
