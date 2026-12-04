using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PVEPOIStageGroupConfig : BeanBase
{
	public readonly int Id;

	public readonly int StageLaunchIDMS;

	public readonly int StageLaunchExtendModeID;

	public readonly int[][] StageGroupsPOI;

	public readonly List<List<int>> DegreeDifficultyPOI;

	public readonly int[][] StageScoreRange;

	public readonly float[] StageScoreParam;

	public readonly int[] StageLevelPOIProgress;

	public readonly int[] StageLevelPOIProgressRatio;

	public readonly float[] CoinScoreParam;

	public const int __ID__ = 171828497;

	public PVEPOIStageGroupConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		StageLaunchIDMS = _buf.ReadInt();
		StageLaunchExtendModeID = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		StageGroupsPOI = new int[num][];
		for (int i = 0; i < num; i++)
		{
			int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num2];
			for (int j = 0; j < num2; j++)
			{
				int num3 = _buf.ReadInt();
				array[j] = num3;
			}
			StageGroupsPOI[i] = array;
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		DegreeDifficultyPOI = new List<List<int>>(num4);
		for (int k = 0; k < num4; k++)
		{
			int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<int> list = new List<int>(num5);
			for (int l = 0; l < num5; l++)
			{
				int item = _buf.ReadInt();
				list.Add(item);
			}
			DegreeDifficultyPOI.Add(list);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageScoreRange = new int[num6][];
		for (int m = 0; m < num6; m++)
		{
			int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num7];
			for (int n = 0; n < num7; n++)
			{
				int num8 = _buf.ReadInt();
				array2[n] = num8;
			}
			StageScoreRange[m] = array2;
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageScoreParam = new float[num9];
		for (int num10 = 0; num10 < num9; num10++)
		{
			float num11 = _buf.ReadFloat();
			StageScoreParam[num10] = num11;
		}
		int num12 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageLevelPOIProgress = new int[num12];
		for (int num13 = 0; num13 < num12; num13++)
		{
			int num14 = _buf.ReadInt();
			StageLevelPOIProgress[num13] = num14;
		}
		int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageLevelPOIProgressRatio = new int[num15];
		for (int num16 = 0; num16 < num15; num16++)
		{
			int num17 = _buf.ReadInt();
			StageLevelPOIProgressRatio[num16] = num17;
		}
		int num18 = Math.Min(_buf.ReadSize(), _buf.Size);
		CoinScoreParam = new float[num18];
		for (int num19 = 0; num19 < num18; num19++)
		{
			float num20 = _buf.ReadFloat();
			CoinScoreParam[num19] = num20;
		}
	}

	public static PVEPOIStageGroupConfig DeserializePVEPOIStageGroupConfig(ByteBuf _buf)
	{
		return new PVEPOIStageGroupConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 171828497;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",stageLaunchIDMS:" + StageLaunchIDMS + ",stageLaunchExtendModeID:" + StageLaunchExtendModeID + ",stageGroupsPOI:" + StringUtil.CollectionToString(StageGroupsPOI) + ",degreeDifficultyPOI:" + StringUtil.CollectionToString(DegreeDifficultyPOI) + ",StageScoreRange:" + StringUtil.CollectionToString(StageScoreRange) + ",StageScoreParam:" + StringUtil.CollectionToString(StageScoreParam) + ",stageLevelPOIProgress:" + StringUtil.CollectionToString(StageLevelPOIProgress) + ",stageLevelPOIProgressRatio:" + StringUtil.CollectionToString(StageLevelPOIProgressRatio) + ",coinScoreParam:" + StringUtil.CollectionToString(CoinScoreParam) + ",}";
	}
}
