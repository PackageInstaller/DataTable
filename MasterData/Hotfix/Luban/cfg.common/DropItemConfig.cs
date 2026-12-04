using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class DropItemConfig : BeanBase
{
	public readonly int Id;

	public readonly EDropItemTypeEnum DropType;

	public readonly int LifeTime;

	public readonly List<int> CanPickType;

	public readonly int CheckRadius;

	public readonly int PopEffectIndex;

	public readonly int EffectIndex;

	public readonly float PickUpCD;

	public readonly float AdsorbAnimTime;

	public readonly List<int> TypeParamA;

	public readonly List<int> TypeParamB;

	public readonly List<int> TypeParamC;

	public readonly EDropItemWayEnum DropWay;

	public readonly List<int> WayParamA;

	public readonly List<int> WayParamB;

	public readonly List<int> ExtraPickUpParam;

	public readonly int Icon;

	public readonly int Name;

	public const int __ID__ = 529187591;

	public DropItemConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		DropType = (EDropItemTypeEnum)_buf.ReadInt();
		LifeTime = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		CanPickType = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			CanPickType.Add(item);
		}
		CheckRadius = _buf.ReadInt();
		PopEffectIndex = _buf.ReadInt();
		EffectIndex = _buf.ReadInt();
		PickUpCD = _buf.ReadFloat();
		AdsorbAnimTime = _buf.ReadFloat();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		TypeParamA = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			TypeParamA.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		TypeParamB = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			TypeParamB.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		TypeParamC = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			TypeParamC.Add(item4);
		}
		DropWay = (EDropItemWayEnum)_buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		WayParamA = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			WayParamA.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		WayParamB = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			WayParamB.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		ExtraPickUpParam = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			ExtraPickUpParam.Add(item7);
		}
		Icon = _buf.ReadInt();
		Name = _buf.ReadInt();
	}

	public static DropItemConfig DeserializeDropItemConfig(ByteBuf _buf)
	{
		return new DropItemConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 529187591;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",dropType:" + DropType.ToString() + ",lifeTime:" + LifeTime + ",canPickType:" + StringUtil.CollectionToString(CanPickType) + ",checkRadius:" + CheckRadius + ",popEffectIndex:" + PopEffectIndex + ",effectIndex:" + EffectIndex + ",pickUpCD:" + PickUpCD + ",adsorbAnimTime:" + AdsorbAnimTime + ",typeParamA:" + StringUtil.CollectionToString(TypeParamA) + ",typeParamB:" + StringUtil.CollectionToString(TypeParamB) + ",typeParamC:" + StringUtil.CollectionToString(TypeParamC) + ",dropWay:" + DropWay.ToString() + ",wayParamA:" + StringUtil.CollectionToString(WayParamA) + ",wayParamB:" + StringUtil.CollectionToString(WayParamB) + ",extraPickUpParam:" + StringUtil.CollectionToString(ExtraPickUpParam) + ",Icon:" + Icon + ",name:" + Name + ",}";
	}
}
