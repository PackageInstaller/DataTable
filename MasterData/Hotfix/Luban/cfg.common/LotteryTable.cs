using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LotteryTable : BeanBase
{
	public readonly int ID;

	public readonly int Typ;

	public readonly bool IsLocalTime;

	public readonly string StartTime;

	public readonly string EndTime;

	public readonly bool IsOpen;

	public readonly int[][] RewardPool;

	public readonly int[][] TicketCost;

	public readonly int[][] TicketCostPrice;

	public readonly int[][] StageReward;

	public readonly int GuaranteedPrizePool;

	public readonly bool GuaranteedPrizeIsContinue;

	public readonly bool FirstDrawFree;

	public readonly bool GetAll;

	public readonly List<int> MainRewardID;

	public readonly int Tittle;

	public readonly int SubTittle;

	public readonly string TitleIcon;

	public readonly string EnterTab;

	public readonly string Prefab;

	public readonly int Content;

	public readonly int ExchangeItemID;

	public readonly int Navigate;

	public readonly int[][] CollectReward;

	public readonly List<int> FirstGift;

	public readonly int ImageLocalization;

	public readonly int BackgroundImg;

	public readonly List<int> SpecailDisplaymg;

	public readonly string SkinDisplayContronller;

	public readonly int SkinDisplayTransform;

	public const int __ID__ = 476292424;

	public LotteryTable(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		Typ = _buf.ReadInt();
		IsLocalTime = _buf.ReadBool();
		StartTime = _buf.ReadString();
		EndTime = _buf.ReadString();
		IsOpen = _buf.ReadBool();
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
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		TicketCost = new int[num4][];
		for (int k = 0; k < num4; k++)
		{
			int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num5];
			for (int l = 0; l < num5; l++)
			{
				int num6 = _buf.ReadInt();
				array2[l] = num6;
			}
			TicketCost[k] = array2;
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		TicketCostPrice = new int[num7][];
		for (int m = 0; m < num7; m++)
		{
			int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array3 = new int[num8];
			for (int n = 0; n < num8; n++)
			{
				int num9 = _buf.ReadInt();
				array3[n] = num9;
			}
			TicketCostPrice[m] = array3;
		}
		int num10 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageReward = new int[num10][];
		for (int num11 = 0; num11 < num10; num11++)
		{
			int num12 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array4 = new int[num12];
			for (int num13 = 0; num13 < num12; num13++)
			{
				int num14 = _buf.ReadInt();
				array4[num13] = num14;
			}
			StageReward[num11] = array4;
		}
		GuaranteedPrizePool = _buf.ReadInt();
		GuaranteedPrizeIsContinue = _buf.ReadBool();
		FirstDrawFree = _buf.ReadBool();
		GetAll = _buf.ReadBool();
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		MainRewardID = new List<int>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int item = _buf.ReadInt();
			MainRewardID.Add(item);
		}
		Tittle = _buf.ReadInt();
		SubTittle = _buf.ReadInt();
		TitleIcon = _buf.ReadString();
		EnterTab = _buf.ReadString();
		Prefab = _buf.ReadString();
		Content = _buf.ReadInt();
		ExchangeItemID = _buf.ReadInt();
		Navigate = _buf.ReadInt();
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		CollectReward = new int[num17][];
		for (int num18 = 0; num18 < num17; num18++)
		{
			int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array5 = new int[num19];
			for (int num20 = 0; num20 < num19; num20++)
			{
				int num21 = _buf.ReadInt();
				array5[num20] = num21;
			}
			CollectReward[num18] = array5;
		}
		int num22 = Math.Min(_buf.ReadSize(), _buf.Size);
		FirstGift = new List<int>(num22);
		for (int num23 = 0; num23 < num22; num23++)
		{
			int item2 = _buf.ReadInt();
			FirstGift.Add(item2);
		}
		ImageLocalization = _buf.ReadInt();
		BackgroundImg = _buf.ReadInt();
		int num24 = Math.Min(_buf.ReadSize(), _buf.Size);
		SpecailDisplaymg = new List<int>(num24);
		for (int num25 = 0; num25 < num24; num25++)
		{
			int item3 = _buf.ReadInt();
			SpecailDisplaymg.Add(item3);
		}
		SkinDisplayContronller = _buf.ReadString();
		SkinDisplayTransform = _buf.ReadInt();
	}

	public static LotteryTable DeserializeLotteryTable(ByteBuf _buf)
	{
		return new LotteryTable(_buf);
	}

	public override int GetTypeId()
	{
		return 476292424;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",Typ:" + Typ + ",isLocalTime:" + IsLocalTime + ",StartTime:" + StartTime + ",EndTime:" + EndTime + ",IsOpen:" + IsOpen + ",RewardPool:" + StringUtil.CollectionToString(RewardPool) + ",TicketCost:" + StringUtil.CollectionToString(TicketCost) + ",TicketCostPrice:" + StringUtil.CollectionToString(TicketCostPrice) + ",StageReward:" + StringUtil.CollectionToString(StageReward) + ",GuaranteedPrizePool:" + GuaranteedPrizePool + ",GuaranteedPrizeIsContinue:" + GuaranteedPrizeIsContinue + ",FirstDrawFree:" + FirstDrawFree + ",GetAll:" + GetAll + ",MainRewardID:" + StringUtil.CollectionToString(MainRewardID) + ",Tittle:" + Tittle + ",SubTittle:" + SubTittle + ",TitleIcon:" + TitleIcon + ",EnterTab:" + EnterTab + ",Prefab:" + Prefab + ",content:" + Content + ",exchangeItemID:" + ExchangeItemID + ",navigate:" + Navigate + ",collectReward:" + StringUtil.CollectionToString(CollectReward) + ",FirstGift:" + StringUtil.CollectionToString(FirstGift) + ",ImageLocalization:" + ImageLocalization + ",BackgroundImg:" + BackgroundImg + ",SpecailDisplaymg:" + StringUtil.CollectionToString(SpecailDisplaymg) + ",SkinDisplayContronller:" + SkinDisplayContronller + ",SkinDisplayTransform:" + SkinDisplayTransform + ",}";
	}
}
