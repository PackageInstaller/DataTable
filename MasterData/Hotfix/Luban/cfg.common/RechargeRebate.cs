using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class RechargeRebate : BeanBase
{
	public readonly int Id;

	public readonly int PayPrice;

	public readonly Dictionary<int, int> PaidCurrency;

	public readonly int IconId;

	public readonly Dictionary<int, int> DoubleGiftCurrency;

	public readonly Dictionary<int, int> PermanentGiftCurrency;

	public readonly string RebateRatio;

	public const int __ID__ = 1501273005;

	public RechargeRebate(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		PayPrice = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		PaidCurrency = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			PaidCurrency.Add(key, value);
		}
		IconId = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		DoubleGiftCurrency = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			DoubleGiftCurrency.Add(key2, value2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		PermanentGiftCurrency = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key3 = _buf.ReadInt();
			int value3 = _buf.ReadInt();
			PermanentGiftCurrency.Add(key3, value3);
		}
		RebateRatio = _buf.ReadString();
	}

	public static RechargeRebate DeserializeRechargeRebate(ByteBuf _buf)
	{
		return new RechargeRebate(_buf);
	}

	public override int GetTypeId()
	{
		return 1501273005;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",payPrice:" + PayPrice + ",paidCurrency:" + StringUtil.CollectionToString(PaidCurrency) + ",iconId:" + IconId + ",doubleGiftCurrency:" + StringUtil.CollectionToString(DoubleGiftCurrency) + ",permanentGiftCurrency:" + StringUtil.CollectionToString(PermanentGiftCurrency) + ",rebateRatio:" + RebateRatio + ",}";
	}
}
