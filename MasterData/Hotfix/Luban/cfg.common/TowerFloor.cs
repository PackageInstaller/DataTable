using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class TowerFloor : BeanBase
{
	public readonly int Id;

	public readonly int Tower;

	public readonly int FloorNum;

	public readonly int FloorType;

	public readonly int MatchPool;

	public readonly int Name;

	public readonly int Detail;

	public readonly int[][] MonsterIcon;

	public readonly int[] MonsterShow;

	public readonly int MapGroup;

	public readonly int[][] Condition;

	public readonly int LimitLv;

	public readonly List<int> ScoreRange;

	public readonly Dictionary<int, float[]> InGameScoreParam;

	public readonly Dictionary<int, int> RewardPool;

	public readonly int[][] LimitRank;

	public readonly int[][] BossRewardPool;

	public readonly Dictionary<int, int> BossRewardShow;

	public readonly int[][] GRewardShow;

	public readonly Dictionary<int, int> FFirstCompReward;

	public readonly Dictionary<int, int> DailyReward;

	public readonly int Icon;

	public readonly int[] CollectionProgress;

	public const int __ID__ = 1222920838;

	public TowerFloor(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Tower = _buf.ReadInt();
		FloorNum = _buf.ReadInt();
		FloorType = _buf.ReadInt();
		MatchPool = _buf.ReadInt();
		Name = _buf.ReadInt();
		Detail = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		MonsterIcon = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			MonsterIcon[i] = array;
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		MonsterShow = new int[num4];
		for (int k = 0; k < num4; k++)
		{
			int num5 = _buf.ReadInt();
			MonsterShow[k] = num5;
		}
		MapGroup = _buf.ReadInt();
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num6][];
		for (int l = 0; l < num6; l++)
		{
			int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num7];
			for (int m = 0; m < num7; m++)
			{
				int num8 = _buf.ReadInt();
				array2[m] = num8;
			}
			Condition[l] = array2;
		}
		LimitLv = _buf.ReadInt();
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		ScoreRange = new List<int>(num9);
		for (int n = 0; n < num9; n++)
		{
			int item = _buf.ReadInt();
			ScoreRange.Add(item);
		}
		int num10 = Math.Min(_buf.ReadSize(), _buf.Size);
		InGameScoreParam = new Dictionary<int, float[]>(num10 * 3 / 2);
		for (int num11 = 0; num11 < num10; num11++)
		{
			int key = _buf.ReadInt();
			int num12 = Math.Min(_buf.ReadSize(), _buf.Size);
			float[] array3 = new float[num12];
			for (int num13 = 0; num13 < num12; num13++)
			{
				float num14 = _buf.ReadFloat();
				array3[num13] = num14;
			}
			InGameScoreParam.Add(key, array3);
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		RewardPool = new Dictionary<int, int>(num15 * 3 / 2);
		for (int num16 = 0; num16 < num15; num16++)
		{
			int key2 = _buf.ReadInt();
			int value = _buf.ReadInt();
			RewardPool.Add(key2, value);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		LimitRank = new int[num17][];
		for (int num18 = 0; num18 < num17; num18++)
		{
			int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array4 = new int[num19];
			for (int num20 = 0; num20 < num19; num20++)
			{
				int num21 = _buf.ReadInt();
				array4[num20] = num21;
			}
			LimitRank[num18] = array4;
		}
		int num22 = Math.Min(_buf.ReadSize(), _buf.Size);
		BossRewardPool = new int[num22][];
		for (int num23 = 0; num23 < num22; num23++)
		{
			int num24 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array5 = new int[num24];
			for (int num25 = 0; num25 < num24; num25++)
			{
				int num26 = _buf.ReadInt();
				array5[num25] = num26;
			}
			BossRewardPool[num23] = array5;
		}
		int num27 = Math.Min(_buf.ReadSize(), _buf.Size);
		BossRewardShow = new Dictionary<int, int>(num27 * 3 / 2);
		for (int num28 = 0; num28 < num27; num28++)
		{
			int key3 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			BossRewardShow.Add(key3, value2);
		}
		int num29 = Math.Min(_buf.ReadSize(), _buf.Size);
		GRewardShow = new int[num29][];
		for (int num30 = 0; num30 < num29; num30++)
		{
			int num31 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array6 = new int[num31];
			for (int num32 = 0; num32 < num31; num32++)
			{
				int num33 = _buf.ReadInt();
				array6[num32] = num33;
			}
			GRewardShow[num30] = array6;
		}
		int num34 = Math.Min(_buf.ReadSize(), _buf.Size);
		FFirstCompReward = new Dictionary<int, int>(num34 * 3 / 2);
		for (int num35 = 0; num35 < num34; num35++)
		{
			int key4 = _buf.ReadInt();
			int value3 = _buf.ReadInt();
			FFirstCompReward.Add(key4, value3);
		}
		int num36 = Math.Min(_buf.ReadSize(), _buf.Size);
		DailyReward = new Dictionary<int, int>(num36 * 3 / 2);
		for (int num37 = 0; num37 < num36; num37++)
		{
			int key5 = _buf.ReadInt();
			int value4 = _buf.ReadInt();
			DailyReward.Add(key5, value4);
		}
		Icon = _buf.ReadInt();
		int num38 = Math.Min(_buf.ReadSize(), _buf.Size);
		CollectionProgress = new int[num38];
		for (int num39 = 0; num39 < num38; num39++)
		{
			int num40 = _buf.ReadInt();
			CollectionProgress[num39] = num40;
		}
	}

	public static TowerFloor DeserializeTowerFloor(ByteBuf _buf)
	{
		return new TowerFloor(_buf);
	}

	public override int GetTypeId()
	{
		return 1222920838;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Tower:" + Tower + ",FloorNum:" + FloorNum + ",FloorType:" + FloorType + ",MatchPool:" + MatchPool + ",Name:" + Name + ",Detail:" + Detail + ",MonsterIcon:" + StringUtil.CollectionToString(MonsterIcon) + ",MonsterShow:" + StringUtil.CollectionToString(MonsterShow) + ",MapGroup:" + MapGroup + ",Condition:" + StringUtil.CollectionToString(Condition) + ",LimitLv:" + LimitLv + ",ScoreRange:" + StringUtil.CollectionToString(ScoreRange) + ",InGameScoreParam:" + StringUtil.CollectionToString(InGameScoreParam) + ",RewardPool:" + StringUtil.CollectionToString(RewardPool) + ",LimitRank:" + StringUtil.CollectionToString(LimitRank) + ",BossRewardPool:" + StringUtil.CollectionToString(BossRewardPool) + ",BossRewardShow:" + StringUtil.CollectionToString(BossRewardShow) + ",GRewardShow:" + StringUtil.CollectionToString(GRewardShow) + ",FFirstCompReward:" + StringUtil.CollectionToString(FFirstCompReward) + ",DailyReward:" + StringUtil.CollectionToString(DailyReward) + ",icon:" + Icon + ",CollectionProgress:" + StringUtil.CollectionToString(CollectionProgress) + ",}";
	}
}
