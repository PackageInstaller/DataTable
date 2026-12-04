using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PopUpPackage : BeanBase
{
	public readonly int Id;

	public readonly int[][] Condition;

	public readonly int GiftGroup;

	public readonly int Cdtime;

	public readonly int GiftType;

	public readonly string StartTime;

	public readonly string EndTime;

	public readonly bool IsLocalTime;

	public readonly int Duration;

	public readonly int CostType;

	public readonly Dictionary<int, int> PriceCount;

	public readonly int Discount;

	public readonly int RechargeId;

	public readonly int Purchasetimes;

	public readonly Dictionary<int, int> GiftRewards;

	public readonly int ProductName;

	public readonly int Order;

	public readonly int Icon;

	public const int __ID__ = -1112036067;

	public PopUpPackage(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			Condition[i] = array;
		}
		GiftGroup = _buf.ReadInt();
		Cdtime = _buf.ReadInt();
		GiftType = _buf.ReadInt();
		StartTime = _buf.ReadString();
		EndTime = _buf.ReadString();
		IsLocalTime = _buf.ReadBool();
		Duration = _buf.ReadInt();
		CostType = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		PriceCount = new Dictionary<int, int>(num4 * 3 / 2);
		for (int k = 0; k < num4; k++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			PriceCount.Add(key, value);
		}
		Discount = _buf.ReadInt();
		RechargeId = _buf.ReadInt();
		Purchasetimes = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		GiftRewards = new Dictionary<int, int>(num5 * 3 / 2);
		for (int l = 0; l < num5; l++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			GiftRewards.Add(key2, value2);
		}
		ProductName = _buf.ReadInt();
		Order = _buf.ReadInt();
		Icon = _buf.ReadInt();
	}

	public static PopUpPackage DeserializePopUpPackage(ByteBuf _buf)
	{
		return new PopUpPackage(_buf);
	}

	public override int GetTypeId()
	{
		return -1112036067;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ Id:" + Id + ",Condition:" + StringUtil.CollectionToString(Condition) + ",GiftGroup:" + GiftGroup + ",Cdtime:" + Cdtime + ",GiftType:" + GiftType + ",StartTime:" + StartTime + ",EndTime:" + EndTime + ",IsLocalTime:" + IsLocalTime + ",Duration:" + Duration + ",CostType:" + CostType + ",priceCount:" + StringUtil.CollectionToString(PriceCount) + ",discount:" + Discount + ",RechargeId:" + RechargeId + ",Purchasetimes:" + Purchasetimes + ",GiftRewards:" + StringUtil.CollectionToString(GiftRewards) + ",productName:" + ProductName + ",order:" + Order + ",icon:" + Icon + ",}";
	}
}
