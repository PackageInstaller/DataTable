using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.client;

public sealed class GameStoreMode : BeanBase
{
	public readonly int Id;

	public readonly int CurrencyId;

	public readonly int RefreshTimes;

	public readonly int RefreshTimesIsHide;

	public readonly int RefreshInterval;

	public readonly int RefreshCost;

	public readonly List<int> GroupIds;

	public readonly List<int> ExpList;

	public readonly int RefreshExp;

	public readonly short DemotionType;

	public readonly int DemotionFactor;

	public readonly short AutoRefreshType;

	public readonly short RoundResetType;

	public readonly List<int> RefreshArr;

	public readonly List<int> VipRefreshArr;

	public readonly bool IsShow;

	public readonly int AutoOpenStore;

	public const int __ID__ = -1215442609;

	public GameStoreMode(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		CurrencyId = _buf.ReadInt();
		RefreshTimes = _buf.ReadInt();
		RefreshTimesIsHide = _buf.ReadInt();
		RefreshInterval = _buf.ReadInt();
		RefreshCost = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		GroupIds = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			GroupIds.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		ExpList = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			ExpList.Add(item2);
		}
		RefreshExp = _buf.ReadInt();
		DemotionType = _buf.ReadShort();
		DemotionFactor = _buf.ReadInt();
		AutoRefreshType = _buf.ReadShort();
		RoundResetType = _buf.ReadShort();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		RefreshArr = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			RefreshArr.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		VipRefreshArr = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			VipRefreshArr.Add(item4);
		}
		IsShow = _buf.ReadBool();
		AutoOpenStore = _buf.ReadInt();
	}

	public static GameStoreMode DeserializeGameStoreMode(ByteBuf _buf)
	{
		return new GameStoreMode(_buf);
	}

	public override int GetTypeId()
	{
		return -1215442609;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",CurrencyId:" + CurrencyId + ",RefreshTimes:" + RefreshTimes + ",RefreshTimesIsHide:" + RefreshTimesIsHide + ",RefreshInterval:" + RefreshInterval + ",RefreshCost:" + RefreshCost + ",GroupIds:" + StringUtil.CollectionToString(GroupIds) + ",ExpList:" + StringUtil.CollectionToString(ExpList) + ",RefreshExp:" + RefreshExp + ",DemotionType:" + DemotionType + ",DemotionFactor:" + DemotionFactor + ",AutoRefreshType:" + AutoRefreshType + ",RoundResetType:" + RoundResetType + ",RefreshArr:" + StringUtil.CollectionToString(RefreshArr) + ",VipRefreshArr:" + StringUtil.CollectionToString(VipRefreshArr) + ",IsShow:" + IsShow + ",AutoOpenStore:" + AutoOpenStore + ",}";
	}
}
