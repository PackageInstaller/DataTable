using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class TowerRewardPool : BeanBase
{
	public readonly int Id;

	public readonly List<int> ScoreRange;

	public readonly Dictionary<int, int> BRewardShow;

	public readonly Dictionary<int, int> BossPool;

	public readonly int[][] GRewardShow;

	public readonly int GuaranteedPool;

	public readonly int[][] ERewardShow;

	public readonly int ExtraPool;

	public readonly int IsShow;

	public const int __ID__ = -1769012815;

	public TowerRewardPool(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ScoreRange = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ScoreRange.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		BRewardShow = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			BRewardShow.Add(key, value);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		BossPool = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			BossPool.Add(key2, value2);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		GRewardShow = new int[num4][];
		for (int l = 0; l < num4; l++)
		{
			int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num5];
			for (int m = 0; m < num5; m++)
			{
				int num6 = _buf.ReadInt();
				array[m] = num6;
			}
			GRewardShow[l] = array;
		}
		GuaranteedPool = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		ERewardShow = new int[num7][];
		for (int n = 0; n < num7; n++)
		{
			int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num8];
			for (int num9 = 0; num9 < num8; num9++)
			{
				int num10 = _buf.ReadInt();
				array2[num9] = num10;
			}
			ERewardShow[n] = array2;
		}
		ExtraPool = _buf.ReadInt();
		IsShow = _buf.ReadInt();
	}

	public static TowerRewardPool DeserializeTowerRewardPool(ByteBuf _buf)
	{
		return new TowerRewardPool(_buf);
	}

	public override int GetTypeId()
	{
		return -1769012815;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ScoreRange:" + StringUtil.CollectionToString(ScoreRange) + ",BRewardShow:" + StringUtil.CollectionToString(BRewardShow) + ",BossPool:" + StringUtil.CollectionToString(BossPool) + ",GRewardShow:" + StringUtil.CollectionToString(GRewardShow) + ",GuaranteedPool:" + GuaranteedPool + ",ERewardShow:" + StringUtil.CollectionToString(ERewardShow) + ",ExtraPool:" + ExtraPool + ",IsShow:" + IsShow + ",}";
	}
}
