using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class WeaponType : BeanBase
{
	public readonly int Id;

	public readonly Dictionary<int, int> RestraintCoefficient;

	public readonly Dictionary<int, int> OtherRestraints;

	public const int __ID__ = -1331079303;

	public WeaponType(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		RestraintCoefficient = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			RestraintCoefficient.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		OtherRestraints = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			OtherRestraints.Add(key2, value2);
		}
	}

	public static WeaponType DeserializeWeaponType(ByteBuf _buf)
	{
		return new WeaponType(_buf);
	}

	public override int GetTypeId()
	{
		return -1331079303;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",restraintCoefficient:" + StringUtil.CollectionToString(RestraintCoefficient) + ",otherRestraints:" + StringUtil.CollectionToString(OtherRestraints) + ",}";
	}
}
