using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LoadTipSet : BeanBase
{
	public readonly int Id;

	public readonly string Enum;

	public readonly int RefreshType;

	public readonly List<int> RefreshParam;

	public readonly int RefreshOrder;

	public readonly int TipSubject;

	public const int __ID__ = 1393944144;

	public LoadTipSet(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Enum = _buf.ReadString();
		RefreshType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		RefreshParam = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			RefreshParam.Add(item);
		}
		RefreshOrder = _buf.ReadInt();
		TipSubject = _buf.ReadInt();
	}

	public static LoadTipSet DeserializeLoadTipSet(ByteBuf _buf)
	{
		return new LoadTipSet(_buf);
	}

	public override int GetTypeId()
	{
		return 1393944144;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",enum:" + Enum + ",RefreshType:" + RefreshType + ",RefreshParam:" + StringUtil.CollectionToString(RefreshParam) + ",RefreshOrder:" + RefreshOrder + ",TipSubject:" + TipSubject + ",}";
	}
}
