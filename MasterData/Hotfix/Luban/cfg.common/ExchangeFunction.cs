using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ExchangeFunction : BeanBase
{
	public readonly int ID;

	public readonly List<int> ConsumedItems;

	public readonly List<int> ConsumptionRatio;

	public readonly List<int> RedeemQuantities;

	public const int __ID__ = 1354581214;

	public ExchangeFunction(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ConsumedItems = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ConsumedItems.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		ConsumptionRatio = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			ConsumptionRatio.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		RedeemQuantities = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			RedeemQuantities.Add(item3);
		}
	}

	public static ExchangeFunction DeserializeExchangeFunction(ByteBuf _buf)
	{
		return new ExchangeFunction(_buf);
	}

	public override int GetTypeId()
	{
		return 1354581214;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",ConsumedItems:" + StringUtil.CollectionToString(ConsumedItems) + ",ConsumptionRatio:" + StringUtil.CollectionToString(ConsumptionRatio) + ",RedeemQuantities:" + StringUtil.CollectionToString(RedeemQuantities) + ",}";
	}
}
