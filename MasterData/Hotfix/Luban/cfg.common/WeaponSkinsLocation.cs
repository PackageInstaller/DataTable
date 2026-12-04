using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class WeaponSkinsLocation : BeanBase
{
	public readonly int Id;

	public readonly List<float> DefaultLocation;

	public readonly List<float> DefaultRotary;

	public readonly List<float> SecondLocation;

	public readonly List<float> SecondRotary;

	public readonly List<float> ThirdLocation;

	public readonly List<float> ThirdRotary;

	public readonly List<float> FourthLocation;

	public readonly List<float> FifthLocation;

	public readonly List<float> ShopGiftSecondLocation;

	public readonly List<float> ShopGiftSecondRotary;

	public readonly List<float> ShopLocation;

	public readonly List<float> ShopRotary;

	public readonly List<float> BPLocation;

	public readonly List<float> BPRotary;

	public readonly List<float> LotteryTableLocation;

	public readonly List<float> LotteryTableRotary;

	public readonly List<float> ShopgiftLocation;

	public readonly List<float> ShopgiftRotary;

	public readonly List<float> BPPreviewLocation;

	public readonly List<float> BPPreviewRotary;

	public readonly List<float> BPMainLocation;

	public readonly List<float> BPMainRotary;

	public readonly List<float> ActivityLocation;

	public readonly List<float> ActivityRotary;

	public const int __ID__ = -1549736180;

	public WeaponSkinsLocation(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		DefaultLocation = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			float item = _buf.ReadFloat();
			DefaultLocation.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		DefaultRotary = new List<float>(num2);
		for (int j = 0; j < num2; j++)
		{
			float item2 = _buf.ReadFloat();
			DefaultRotary.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		SecondLocation = new List<float>(num3);
		for (int k = 0; k < num3; k++)
		{
			float item3 = _buf.ReadFloat();
			SecondLocation.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		SecondRotary = new List<float>(num4);
		for (int l = 0; l < num4; l++)
		{
			float item4 = _buf.ReadFloat();
			SecondRotary.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ThirdLocation = new List<float>(num5);
		for (int m = 0; m < num5; m++)
		{
			float item5 = _buf.ReadFloat();
			ThirdLocation.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		ThirdRotary = new List<float>(num6);
		for (int n = 0; n < num6; n++)
		{
			float item6 = _buf.ReadFloat();
			ThirdRotary.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		FourthLocation = new List<float>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			float item7 = _buf.ReadFloat();
			FourthLocation.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		FifthLocation = new List<float>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			float item8 = _buf.ReadFloat();
			FifthLocation.Add(item8);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		ShopGiftSecondLocation = new List<float>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			float item9 = _buf.ReadFloat();
			ShopGiftSecondLocation.Add(item9);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		ShopGiftSecondRotary = new List<float>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			float item10 = _buf.ReadFloat();
			ShopGiftSecondRotary.Add(item10);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		ShopLocation = new List<float>(num15);
		for (int num16 = 0; num16 < num15; num16++)
		{
			float item11 = _buf.ReadFloat();
			ShopLocation.Add(item11);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		ShopRotary = new List<float>(num17);
		for (int num18 = 0; num18 < num17; num18++)
		{
			float item12 = _buf.ReadFloat();
			ShopRotary.Add(item12);
		}
		int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
		BPLocation = new List<float>(num19);
		for (int num20 = 0; num20 < num19; num20++)
		{
			float item13 = _buf.ReadFloat();
			BPLocation.Add(item13);
		}
		int num21 = Math.Min(_buf.ReadSize(), _buf.Size);
		BPRotary = new List<float>(num21);
		for (int num22 = 0; num22 < num21; num22++)
		{
			float item14 = _buf.ReadFloat();
			BPRotary.Add(item14);
		}
		int num23 = Math.Min(_buf.ReadSize(), _buf.Size);
		LotteryTableLocation = new List<float>(num23);
		for (int num24 = 0; num24 < num23; num24++)
		{
			float item15 = _buf.ReadFloat();
			LotteryTableLocation.Add(item15);
		}
		int num25 = Math.Min(_buf.ReadSize(), _buf.Size);
		LotteryTableRotary = new List<float>(num25);
		for (int num26 = 0; num26 < num25; num26++)
		{
			float item16 = _buf.ReadFloat();
			LotteryTableRotary.Add(item16);
		}
		int num27 = Math.Min(_buf.ReadSize(), _buf.Size);
		ShopgiftLocation = new List<float>(num27);
		for (int num28 = 0; num28 < num27; num28++)
		{
			float item17 = _buf.ReadFloat();
			ShopgiftLocation.Add(item17);
		}
		int num29 = Math.Min(_buf.ReadSize(), _buf.Size);
		ShopgiftRotary = new List<float>(num29);
		for (int num30 = 0; num30 < num29; num30++)
		{
			float item18 = _buf.ReadFloat();
			ShopgiftRotary.Add(item18);
		}
		int num31 = Math.Min(_buf.ReadSize(), _buf.Size);
		BPPreviewLocation = new List<float>(num31);
		for (int num32 = 0; num32 < num31; num32++)
		{
			float item19 = _buf.ReadFloat();
			BPPreviewLocation.Add(item19);
		}
		int num33 = Math.Min(_buf.ReadSize(), _buf.Size);
		BPPreviewRotary = new List<float>(num33);
		for (int num34 = 0; num34 < num33; num34++)
		{
			float item20 = _buf.ReadFloat();
			BPPreviewRotary.Add(item20);
		}
		int num35 = Math.Min(_buf.ReadSize(), _buf.Size);
		BPMainLocation = new List<float>(num35);
		for (int num36 = 0; num36 < num35; num36++)
		{
			float item21 = _buf.ReadFloat();
			BPMainLocation.Add(item21);
		}
		int num37 = Math.Min(_buf.ReadSize(), _buf.Size);
		BPMainRotary = new List<float>(num37);
		for (int num38 = 0; num38 < num37; num38++)
		{
			float item22 = _buf.ReadFloat();
			BPMainRotary.Add(item22);
		}
		int num39 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActivityLocation = new List<float>(num39);
		for (int num40 = 0; num40 < num39; num40++)
		{
			float item23 = _buf.ReadFloat();
			ActivityLocation.Add(item23);
		}
		int num41 = Math.Min(_buf.ReadSize(), _buf.Size);
		ActivityRotary = new List<float>(num41);
		for (int num42 = 0; num42 < num41; num42++)
		{
			float item24 = _buf.ReadFloat();
			ActivityRotary.Add(item24);
		}
	}

	public static WeaponSkinsLocation DeserializeWeaponSkinsLocation(ByteBuf _buf)
	{
		return new WeaponSkinsLocation(_buf);
	}

	public override int GetTypeId()
	{
		return -1549736180;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",DefaultLocation:" + StringUtil.CollectionToString(DefaultLocation) + ",DefaultRotary:" + StringUtil.CollectionToString(DefaultRotary) + ",SecondLocation:" + StringUtil.CollectionToString(SecondLocation) + ",SecondRotary:" + StringUtil.CollectionToString(SecondRotary) + ",ThirdLocation:" + StringUtil.CollectionToString(ThirdLocation) + ",ThirdRotary:" + StringUtil.CollectionToString(ThirdRotary) + ",FourthLocation:" + StringUtil.CollectionToString(FourthLocation) + ",FifthLocation:" + StringUtil.CollectionToString(FifthLocation) + ",ShopGiftSecondLocation:" + StringUtil.CollectionToString(ShopGiftSecondLocation) + ",ShopGiftSecondRotary:" + StringUtil.CollectionToString(ShopGiftSecondRotary) + ",shopLocation:" + StringUtil.CollectionToString(ShopLocation) + ",shopRotary:" + StringUtil.CollectionToString(ShopRotary) + ",BPLocation:" + StringUtil.CollectionToString(BPLocation) + ",BPRotary:" + StringUtil.CollectionToString(BPRotary) + ",LotteryTableLocation:" + StringUtil.CollectionToString(LotteryTableLocation) + ",LotteryTableRotary:" + StringUtil.CollectionToString(LotteryTableRotary) + ",shopgiftLocation:" + StringUtil.CollectionToString(ShopgiftLocation) + ",shopgiftRotary:" + StringUtil.CollectionToString(ShopgiftRotary) + ",BPPreviewLocation:" + StringUtil.CollectionToString(BPPreviewLocation) + ",BPPreviewRotary:" + StringUtil.CollectionToString(BPPreviewRotary) + ",BPMainLocation:" + StringUtil.CollectionToString(BPMainLocation) + ",BPMainRotary:" + StringUtil.CollectionToString(BPMainRotary) + ",ActivityLocation:" + StringUtil.CollectionToString(ActivityLocation) + ",ActivityRotary:" + StringUtil.CollectionToString(ActivityRotary) + ",}";
	}
}
