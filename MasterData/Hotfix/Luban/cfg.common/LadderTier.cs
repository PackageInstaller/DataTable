using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LadderTier : BeanBase
{
	public readonly int ID;

	public readonly int TierResID;

	public readonly int GroupID;

	public readonly int GameModeID;

	public readonly int SeasonID;

	public readonly int TierName;

	public readonly int TierIcon;

	public readonly int TierGName;

	public readonly int TierGIcon;

	public readonly List<int> ScoreRange;

	public readonly int InheritedPoints;

	public readonly Dictionary<int, int> ReachingReward;

	public readonly Dictionary<int, int> SeasonReward;

	public readonly List<int> InactivityPenalty;

	public readonly int[][] GTireJump;

	public readonly int[][] TireJump;

	public readonly List<int> MatchLimit;

	public const int __ID__ = -1938806489;

	public LadderTier(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		TierResID = _buf.ReadInt();
		GroupID = _buf.ReadInt();
		GameModeID = _buf.ReadInt();
		SeasonID = _buf.ReadInt();
		TierName = _buf.ReadInt();
		TierIcon = _buf.ReadInt();
		TierGName = _buf.ReadInt();
		TierGIcon = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		ScoreRange = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			ScoreRange.Add(item);
		}
		InheritedPoints = _buf.ReadInt();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		ReachingReward = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			ReachingReward.Add(key, value);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		SeasonReward = new Dictionary<int, int>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			SeasonReward.Add(key2, value2);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		InactivityPenalty = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item2 = _buf.ReadInt();
			InactivityPenalty.Add(item2);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		GTireJump = new int[num5][];
		for (int m = 0; m < num5; m++)
		{
			int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num6];
			for (int n = 0; n < num6; n++)
			{
				int num7 = _buf.ReadInt();
				array[n] = num7;
			}
			GTireJump[m] = array;
		}
		int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
		TireJump = new int[num8][];
		for (int num9 = 0; num9 < num8; num9++)
		{
			int num10 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num10];
			for (int num11 = 0; num11 < num10; num11++)
			{
				int num12 = _buf.ReadInt();
				array2[num11] = num12;
			}
			TireJump[num9] = array2;
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		MatchLimit = new List<int>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int item3 = _buf.ReadInt();
			MatchLimit.Add(item3);
		}
	}

	public static LadderTier DeserializeLadderTier(ByteBuf _buf)
	{
		return new LadderTier(_buf);
	}

	public override int GetTypeId()
	{
		return -1938806489;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",TierResID:" + TierResID + ",GroupID:" + GroupID + ",GameModeID:" + GameModeID + ",SeasonID:" + SeasonID + ",TierName:" + TierName + ",TierIcon:" + TierIcon + ",TierGName:" + TierGName + ",TierGIcon:" + TierGIcon + ",ScoreRange:" + StringUtil.CollectionToString(ScoreRange) + ",InheritedPoints:" + InheritedPoints + ",ReachingReward:" + StringUtil.CollectionToString(ReachingReward) + ",SeasonReward:" + StringUtil.CollectionToString(SeasonReward) + ",InactivityPenalty:" + StringUtil.CollectionToString(InactivityPenalty) + ",GTireJump:" + StringUtil.CollectionToString(GTireJump) + ",TireJump:" + StringUtil.CollectionToString(TireJump) + ",MatchLimit:" + StringUtil.CollectionToString(MatchLimit) + ",}";
	}
}
