using System;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InfinityModeLevel : BeanBase
{
	public readonly int Id;

	public readonly int Tower;

	public readonly int FloorNum;

	public readonly int MatchPool;

	public readonly int[][] MapGroup;

	public readonly int[][] Condition;

	public readonly int LevelRewardPool;

	public readonly int BossRewardPool;

	public readonly int BossID;

	public readonly int[][] BossRewardShow;

	public const int __ID__ = 1403463926;

	public InfinityModeLevel(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Tower = _buf.ReadInt();
		FloorNum = _buf.ReadInt();
		MatchPool = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		MapGroup = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			MapGroup[i] = array;
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num4][];
		for (int k = 0; k < num4; k++)
		{
			int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num5];
			for (int l = 0; l < num5; l++)
			{
				int num6 = _buf.ReadInt();
				array2[l] = num6;
			}
			Condition[k] = array2;
		}
		LevelRewardPool = _buf.ReadInt();
		BossRewardPool = _buf.ReadInt();
		BossID = _buf.ReadInt();
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		BossRewardShow = new int[num7][];
		for (int m = 0; m < num7; m++)
		{
			int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array3 = new int[num8];
			for (int n = 0; n < num8; n++)
			{
				int num9 = _buf.ReadInt();
				array3[n] = num9;
			}
			BossRewardShow[m] = array3;
		}
	}

	public static InfinityModeLevel DeserializeInfinityModeLevel(ByteBuf _buf)
	{
		return new InfinityModeLevel(_buf);
	}

	public override int GetTypeId()
	{
		return 1403463926;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Tower:" + Tower + ",FloorNum:" + FloorNum + ",MatchPool:" + MatchPool + ",MapGroup:" + StringUtil.CollectionToString(MapGroup) + ",Condition:" + StringUtil.CollectionToString(Condition) + ",LevelRewardPool:" + LevelRewardPool + ",BossRewardPool:" + BossRewardPool + ",BossID:" + BossID + ",BossRewardShow:" + StringUtil.CollectionToString(BossRewardShow) + ",}";
	}
}
