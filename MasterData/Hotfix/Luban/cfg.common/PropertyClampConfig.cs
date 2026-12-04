using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PropertyClampConfig : BeanBase
{
	public readonly int Id;

	public readonly string Note;

	public readonly int ConstMax;

	public readonly int ConstMin;

	public readonly int BindPropertyMax;

	public readonly int BindPropertyMin;

	public readonly List<int> RelativeProperty;

	public const int __ID__ = -1947601371;

	public PropertyClampConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Note = _buf.ReadString();
		ConstMax = _buf.ReadInt();
		ConstMin = _buf.ReadInt();
		BindPropertyMax = _buf.ReadInt();
		BindPropertyMin = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		RelativeProperty = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			RelativeProperty.Add(item);
		}
	}

	public static PropertyClampConfig DeserializePropertyClampConfig(ByteBuf _buf)
	{
		return new PropertyClampConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -1947601371;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Note:" + Note + ",constMax:" + ConstMax + ",constMin:" + ConstMin + ",bindPropertyMax:" + BindPropertyMax + ",bindPropertyMin:" + BindPropertyMin + ",relativeProperty:" + StringUtil.CollectionToString(RelativeProperty) + ",}";
	}
}
