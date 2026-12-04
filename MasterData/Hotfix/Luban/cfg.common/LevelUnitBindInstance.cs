using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LevelUnitBindInstance : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly int LogicBindType;

	public readonly int RendBindType;

	public readonly List<int> EventParam;

	public readonly string RendBindResPath;

	public const int __ID__ = 788455255;

	public LevelUnitBindInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		LogicBindType = _buf.ReadInt();
		RendBindType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		EventParam = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			EventParam.Add(item);
		}
		RendBindResPath = _buf.ReadString();
	}

	public static LevelUnitBindInstance DeserializeLevelUnitBindInstance(ByteBuf _buf)
	{
		return new LevelUnitBindInstance(_buf);
	}

	public override int GetTypeId()
	{
		return 788455255;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",logicBindType:" + LogicBindType + ",rendBindType:" + RendBindType + ",eventParam:" + StringUtil.CollectionToString(EventParam) + ",rendBindResPath:" + RendBindResPath + ",}";
	}
}
