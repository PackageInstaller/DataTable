using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class GachaBox : BeanBase
{
	public readonly int ID;

	public readonly int Title;

	public readonly string StartTime;

	public readonly string EndTime;

	public readonly bool IsLocalTime;

	public readonly int BoxItemID;

	public readonly int[][] RewardPool;

	public readonly int TicketID;

	public readonly int TicketISingleCost;

	public readonly int TicketTenCost;

	public readonly int[][] TicketCostPrice;

	public readonly List<int> MainReward;

	public readonly int[][] OwnerRelationship;

	public readonly bool IsGuaranteed;

	public readonly int Times;

	public readonly bool MultipleMainRewardGuaranteed;

	public readonly int[][] ExchangeNumber;

	public readonly int ShopId;

	public readonly int Content;

	public readonly int ResourceBarID;

	public readonly int TabResourceID;

	public const int __ID__ = 939267500;

	public GachaBox(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		Title = _buf.ReadInt();
		StartTime = _buf.ReadString();
		EndTime = _buf.ReadString();
		IsLocalTime = _buf.ReadBool();
		BoxItemID = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		RewardPool = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			RewardPool[i] = array;
		}
		TicketID = _buf.ReadInt();
		TicketISingleCost = _buf.ReadInt();
		TicketTenCost = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		TicketCostPrice = new int[num4][];
		for (int k = 0; k < num4; k++)
		{
			int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num5];
			for (int l = 0; l < num5; l++)
			{
				int num6 = _buf.ReadInt();
				array2[l] = num6;
			}
			TicketCostPrice[k] = array2;
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		MainReward = new List<int>(num7);
		for (int m = 0; m < num7; m++)
		{
			int item = _buf.ReadInt();
			MainReward.Add(item);
		}
		int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
		OwnerRelationship = new int[num8][];
		for (int n = 0; n < num8; n++)
		{
			int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array3 = new int[num9];
			for (int num10 = 0; num10 < num9; num10++)
			{
				int num11 = _buf.ReadInt();
				array3[num10] = num11;
			}
			OwnerRelationship[n] = array3;
		}
		IsGuaranteed = _buf.ReadBool();
		Times = _buf.ReadInt();
		MultipleMainRewardGuaranteed = _buf.ReadBool();
		int num12 = Math.Min(_buf.ReadSize(), _buf.Size);
		ExchangeNumber = new int[num12][];
		for (int num13 = 0; num13 < num12; num13++)
		{
			int num14 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array4 = new int[num14];
			for (int num15 = 0; num15 < num14; num15++)
			{
				int num16 = _buf.ReadInt();
				array4[num15] = num16;
			}
			ExchangeNumber[num13] = array4;
		}
		ShopId = _buf.ReadInt();
		Content = _buf.ReadInt();
		ResourceBarID = _buf.ReadInt();
		TabResourceID = _buf.ReadInt();
	}

	public static GachaBox DeserializeGachaBox(ByteBuf _buf)
	{
		return new GachaBox(_buf);
	}

	public override int GetTypeId()
	{
		return 939267500;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",Title:" + Title + ",StartTime:" + StartTime + ",EndTime:" + EndTime + ",IsLocalTime:" + IsLocalTime + ",BoxItemID:" + BoxItemID + ",RewardPool:" + StringUtil.CollectionToString(RewardPool) + ",TicketID:" + TicketID + ",TicketISingleCost:" + TicketISingleCost + ",TicketTenCost:" + TicketTenCost + ",TicketCostPrice:" + StringUtil.CollectionToString(TicketCostPrice) + ",MainReward:" + StringUtil.CollectionToString(MainReward) + ",OwnerRelationship:" + StringUtil.CollectionToString(OwnerRelationship) + ",IsGuaranteed:" + IsGuaranteed + ",Times:" + Times + ",MultipleMainRewardGuaranteed:" + MultipleMainRewardGuaranteed + ",ExchangeNumber:" + StringUtil.CollectionToString(ExchangeNumber) + ",ShopId:" + ShopId + ",content:" + Content + ",ResourceBarID:" + ResourceBarID + ",TabResourceID:" + TabResourceID + ",}";
	}
}
