using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InfinityModeRewardPool : BeanBase
{
	public readonly int Id;

	public readonly List<int> ScoreRange;

	public readonly int[][] GRewardShow;

	public readonly int GuaranteedPool;

	public readonly int DailyRewardPool;

	public readonly int[][] ERewardShow;

	public readonly int ExtraPool;

	public readonly int IsShow;

	public const int __ID__ = 541013433;

	public InfinityModeRewardPool(ByteBuf _buf)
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
		GRewardShow = new int[num2][];
		for (int j = 0; j < num2; j++)
		{
			int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num3];
			for (int k = 0; k < num3; k++)
			{
				int num4 = _buf.ReadInt();
				array[k] = num4;
			}
			GRewardShow[j] = array;
		}
		GuaranteedPool = _buf.ReadInt();
		DailyRewardPool = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ERewardShow = new int[num5][];
		for (int l = 0; l < num5; l++)
		{
			int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num6];
			for (int m = 0; m < num6; m++)
			{
				int num7 = _buf.ReadInt();
				array2[m] = num7;
			}
			ERewardShow[l] = array2;
		}
		ExtraPool = _buf.ReadInt();
		IsShow = _buf.ReadInt();
	}

	public static InfinityModeRewardPool DeserializeInfinityModeRewardPool(ByteBuf _buf)
	{
		return new InfinityModeRewardPool(_buf);
	}

	public override int GetTypeId()
	{
		return 541013433;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",ScoreRange:" + StringUtil.CollectionToString(ScoreRange) + ",GRewardShow:" + StringUtil.CollectionToString(GRewardShow) + ",GuaranteedPool:" + GuaranteedPool + ",DailyRewardPool:" + DailyRewardPool + ",ERewardShow:" + StringUtil.CollectionToString(ERewardShow) + ",ExtraPool:" + ExtraPool + ",IsShow:" + IsShow + ",}";
	}
}
