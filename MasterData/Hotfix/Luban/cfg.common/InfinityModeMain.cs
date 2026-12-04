using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InfinityModeMain : BeanBase
{
	public readonly int Id;

	public readonly int Model;

	public readonly int[][] Condition;

	public readonly bool IfOnce;

	public readonly int Sort;

	public readonly List<int> OpenCycle;

	public readonly int FunSwitch;

	public readonly int Name;

	public readonly string ImageResource;

	public readonly int RankRuleId;

	public readonly int[][] LimitRank;

	public readonly List<int> ScoreRange;

	public readonly List<int> StageBaseScore;

	public const int __ID__ = -370343417;

	public InfinityModeMain(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Model = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			Condition[i] = array;
		}
		IfOnce = _buf.ReadBool();
		Sort = _buf.ReadInt();
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		OpenCycle = new List<int>(num4);
		for (int k = 0; k < num4; k++)
		{
			int item = _buf.ReadInt();
			OpenCycle.Add(item);
		}
		FunSwitch = _buf.ReadInt();
		Name = _buf.ReadInt();
		ImageResource = _buf.ReadString();
		RankRuleId = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		LimitRank = new int[num5][];
		for (int l = 0; l < num5; l++)
		{
			int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num6];
			for (int m = 0; m < num6; m++)
			{
				int num7 = _buf.ReadInt();
				array2[m] = num7;
			}
			LimitRank[l] = array2;
		}
		int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
		ScoreRange = new List<int>(num8);
		for (int n = 0; n < num8; n++)
		{
			int item2 = _buf.ReadInt();
			ScoreRange.Add(item2);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageBaseScore = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item3 = _buf.ReadInt();
			StageBaseScore.Add(item3);
		}
	}

	public static InfinityModeMain DeserializeInfinityModeMain(ByteBuf _buf)
	{
		return new InfinityModeMain(_buf);
	}

	public override int GetTypeId()
	{
		return -370343417;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",Model:" + Model + ",Condition:" + StringUtil.CollectionToString(Condition) + ",IfOnce:" + IfOnce + ",Sort:" + Sort + ",OpenCycle:" + StringUtil.CollectionToString(OpenCycle) + ",FunSwitch:" + FunSwitch + ",Name:" + Name + ",ImageResource:" + ImageResource + ",RankRuleId:" + RankRuleId + ",LimitRank:" + StringUtil.CollectionToString(LimitRank) + ",ScoreRange:" + StringUtil.CollectionToString(ScoreRange) + ",StageBaseScore:" + StringUtil.CollectionToString(StageBaseScore) + ",}";
	}
}
