using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.client;

public sealed class GameStoreGroup : BeanBase
{
	public readonly int Id;

	public readonly List<int> ItemType;

	public readonly int ItemCount;

	public readonly List<int> BDType;

	public readonly List<int> ReferenceBDMode;

	public readonly int GroupName;

	public readonly short RoundResetType;

	public readonly List<int> BuyLimitArr;

	public readonly List<int> GoodsLst;

	public const int __ID__ = 970544211;

	public GameStoreGroup(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ItemType = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ItemType.Add(item);
		}
		ItemCount = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		BDType = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			BDType.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		ReferenceBDMode = new List<int>(num3);
		for (int k = 0; k < num3; k++)
		{
			int item3 = _buf.ReadInt();
			ReferenceBDMode.Add(item3);
		}
		GroupName = _buf.ReadInt();
		RoundResetType = _buf.ReadShort();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		BuyLimitArr = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			BuyLimitArr.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		GoodsLst = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			GoodsLst.Add(item5);
		}
	}

	public static GameStoreGroup DeserializeGameStoreGroup(ByteBuf _buf)
	{
		return new GameStoreGroup(_buf);
	}

	public override int GetTypeId()
	{
		return 970544211;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ItemType:" + StringUtil.CollectionToString(ItemType) + ",ItemCount:" + ItemCount + ",BDType:" + StringUtil.CollectionToString(BDType) + ",ReferenceBDMode:" + StringUtil.CollectionToString(ReferenceBDMode) + ",GroupName:" + GroupName + ",RoundResetType:" + RoundResetType + ",BuyLimitArr:" + StringUtil.CollectionToString(BuyLimitArr) + ",GoodsLst:" + StringUtil.CollectionToString(GoodsLst) + ",}";
	}
}
