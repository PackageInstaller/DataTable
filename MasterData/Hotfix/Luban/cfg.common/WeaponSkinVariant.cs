using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class WeaponSkinVariant : BeanBase
{
	public readonly int Id;

	public readonly int Type;

	public readonly List<string> Subarea;

	public readonly List<int> VariantPlan;

	public readonly int Icon;

	public readonly int TransformType;

	public readonly int Discount;

	public readonly int ObtainId;

	public const int __ID__ = -1470279895;

	public WeaponSkinVariant(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Type = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Subarea = new List<string>(num);
		for (int i = 0; i < num; i++)
		{
			string item = _buf.ReadString();
			Subarea.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		VariantPlan = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			VariantPlan.Add(item2);
		}
		Icon = _buf.ReadInt();
		TransformType = _buf.ReadInt();
		Discount = _buf.ReadInt();
		ObtainId = _buf.ReadInt();
	}

	public static WeaponSkinVariant DeserializeWeaponSkinVariant(ByteBuf _buf)
	{
		return new WeaponSkinVariant(_buf);
	}

	public override int GetTypeId()
	{
		return -1470279895;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",type:" + Type + ",subarea:" + StringUtil.CollectionToString(Subarea) + ",VariantPlan:" + StringUtil.CollectionToString(VariantPlan) + ",icon:" + Icon + ",TransformType:" + TransformType + ",discount:" + Discount + ",ObtainId:" + ObtainId + ",}";
	}
}
