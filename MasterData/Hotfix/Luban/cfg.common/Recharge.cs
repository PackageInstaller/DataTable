using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class Recharge : BeanBase
{
	public readonly int Id;

	public readonly string ProductId;

	public readonly int PayPrice;

	public readonly string PayPriceUs;

	public readonly string DiscountDisplay;

	public readonly string OriginalPriceUs;

	public readonly int GamePrice;

	public readonly int Type;

	public readonly string Param;

	public readonly int IsAdd;

	public readonly Dictionary<int, int> PayGoods;

	public readonly Dictionary<int, int> Transform;

	public readonly int? ProductName;

	public readonly int? ProductDesc;

	public const int __ID__ = -2109562006;

	public Recharge(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ProductId = _buf.ReadString();
		PayPrice = _buf.ReadInt();
		PayPriceUs = _buf.ReadString();
		DiscountDisplay = _buf.ReadString();
		OriginalPriceUs = _buf.ReadString();
		GamePrice = _buf.ReadInt();
		Type = _buf.ReadInt();
		Param = _buf.ReadString();
		IsAdd = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		PayGoods = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			PayGoods.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Transform = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			Transform.Add(key2, value2);
		}
		if (_buf.ReadBool())
		{
			ProductName = _buf.ReadInt();
		}
		else
		{
			ProductName = null;
		}
		if (_buf.ReadBool())
		{
			ProductDesc = _buf.ReadInt();
		}
		else
		{
			ProductDesc = null;
		}
	}

	public static Recharge DeserializeRecharge(ByteBuf _buf)
	{
		return new Recharge(_buf);
	}

	public override int GetTypeId()
	{
		return -2109562006;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",productId:" + ProductId + ",payPrice:" + PayPrice + ",payPriceUs:" + PayPriceUs + ",discountDisplay:" + DiscountDisplay + ",originalPriceUs:" + OriginalPriceUs + ",gamePrice:" + GamePrice + ",type:" + Type + ",param:" + Param + ",isAdd:" + IsAdd + ",payGoods:" + StringUtil.CollectionToString(PayGoods) + ",transform:" + StringUtil.CollectionToString(Transform) + ",productName:" + ProductName + ",productDesc:" + ProductDesc + ",}";
	}
}
