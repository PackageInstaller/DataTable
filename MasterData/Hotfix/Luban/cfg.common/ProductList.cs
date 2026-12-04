using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class ProductList : BeanBase
{
	public readonly int Id;

	public readonly int ShopId;

	public readonly Dictionary<int, int> ItemId;

	public readonly List<int> Suitpackage;

	public readonly int RechargeId;

	public readonly int[][] PriceCount;

	public readonly int BuyTime;

	public readonly int Refresh;

	public readonly int[][] ConditionOnly;

	public readonly int Time;

	public readonly int[][] Discount;

	public readonly int[][] BlackDiscount;

	public readonly bool IsLocalTime;

	public readonly string DiscountStartTime;

	public readonly string DiscountEndTime;

	public readonly int Quality;

	public readonly int ProductName;

	public readonly int ProductDesc;

	public readonly string ListeningStartTime;

	public readonly string ListeningEndTime;

	public readonly int Preview;

	public readonly int PreviewTime;

	public readonly int[][] ShowCondition;

	public readonly int Order;

	public readonly int Icon;

	public readonly int Hightlight;

	public readonly int HightlightColor;

	public readonly bool ResourceCheckSwitch;

	public const int __ID__ = 595190410;

	public ProductList(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		ShopId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ItemId = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			ItemId.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Suitpackage = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item = _buf.ReadInt();
			Suitpackage.Add(item);
		}
		RechargeId = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		PriceCount = new int[num3][];
		for (int k = 0; k < num3; k++)
		{
			int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num4];
			for (int l = 0; l < num4; l++)
			{
				int num5 = _buf.ReadInt();
				array[l] = num5;
			}
			PriceCount[k] = array;
		}
		BuyTime = _buf.ReadInt();
		Refresh = _buf.ReadInt();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		ConditionOnly = new int[num6][];
		for (int m = 0; m < num6; m++)
		{
			int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num7];
			for (int n = 0; n < num7; n++)
			{
				int num8 = _buf.ReadInt();
				array2[n] = num8;
			}
			ConditionOnly[m] = array2;
		}
		Time = _buf.ReadInt();
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		Discount = new int[num9][];
		for (int num10 = 0; num10 < num9; num10++)
		{
			int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array3 = new int[num11];
			for (int num12 = 0; num12 < num11; num12++)
			{
				int num13 = _buf.ReadInt();
				array3[num12] = num13;
			}
			Discount[num10] = array3;
		}
		int num14 = Math.Min(_buf.ReadSize(), _buf.Size);
		BlackDiscount = new int[num14][];
		for (int num15 = 0; num15 < num14; num15++)
		{
			int num16 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array4 = new int[num16];
			for (int num17 = 0; num17 < num16; num17++)
			{
				int num18 = _buf.ReadInt();
				array4[num17] = num18;
			}
			BlackDiscount[num15] = array4;
		}
		IsLocalTime = _buf.ReadBool();
		DiscountStartTime = _buf.ReadString();
		DiscountEndTime = _buf.ReadString();
		Quality = _buf.ReadInt();
		ProductName = _buf.ReadInt();
		ProductDesc = _buf.ReadInt();
		ListeningStartTime = _buf.ReadString();
		ListeningEndTime = _buf.ReadString();
		Preview = _buf.ReadInt();
		PreviewTime = _buf.ReadInt();
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		ShowCondition = new int[num19][];
		for (int num20 = 0; num20 < num19; num20++)
		{
			int num21 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array5 = new int[num21];
			for (int num22 = 0; num22 < num21; num22++)
			{
				int num23 = _buf.ReadInt();
				array5[num22] = num23;
			}
			ShowCondition[num20] = array5;
		}
		Order = _buf.ReadInt();
		Icon = _buf.ReadInt();
		Hightlight = _buf.ReadInt();
		HightlightColor = _buf.ReadInt();
		ResourceCheckSwitch = _buf.ReadBool();
	}

	public static ProductList DeserializeProductList(ByteBuf _buf)
	{
		return new ProductList(_buf);
	}

	public override int GetTypeId()
	{
		return 595190410;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",shopId:" + ShopId + ",itemId:" + StringUtil.CollectionToString(ItemId) + ",suitpackage:" + StringUtil.CollectionToString(Suitpackage) + ",RechargeId:" + RechargeId + ",priceCount:" + StringUtil.CollectionToString(PriceCount) + ",buyTime:" + BuyTime + ",refresh:" + Refresh + ",conditionOnly:" + StringUtil.CollectionToString(ConditionOnly) + ",time:" + Time + ",discount:" + StringUtil.CollectionToString(Discount) + ",blackDiscount:" + StringUtil.CollectionToString(BlackDiscount) + ",isLocalTime:" + IsLocalTime + ",discountStartTime:" + DiscountStartTime + ",discountEndTime:" + DiscountEndTime + ",quality:" + Quality + ",productName:" + ProductName + ",productDesc:" + ProductDesc + ",listeningStartTime:" + ListeningStartTime + ",listeningEndTime:" + ListeningEndTime + ",preview:" + Preview + ",previewTime:" + PreviewTime + ",showCondition:" + StringUtil.CollectionToString(ShowCondition) + ",order:" + Order + ",icon:" + Icon + ",hightlight:" + Hightlight + ",hightlightColor:" + HightlightColor + ",ResourceCheckSwitch:" + ResourceCheckSwitch + ",}";
	}
}
