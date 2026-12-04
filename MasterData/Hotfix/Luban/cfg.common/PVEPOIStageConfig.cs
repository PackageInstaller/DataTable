using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using cfg.AI;

namespace cfg.common;

public sealed class PVEPOIStageConfig : BeanBase
{
	public readonly int Id;

	public readonly List<int> GroupList;

	public readonly List<int> Weights;

	public readonly Dictionary<LevelType, List<int>> CommonMonsterConfig;

	public readonly Dictionary<LevelType, int> CommonMonsterAttrConfig;

	public readonly Dictionary<LevelType, List<int>> CommonMonsterDropConfig;

	public readonly Dictionary<LevelType, int> CommonMonsterPassiveSkillConfig;

	public readonly List<float> StaticMonsterDensity;

	public readonly List<Dictionary<int, int>> StaticInteractConfig;

	public readonly int[][] StageScoreRange;

	public readonly float[] StageScoreParam;

	public readonly Dictionary<int, float[]> InGameScoreParam;

	public readonly Dictionary<int, float[]> DifficultyAddBuff;

	public const int __ID__ = 1121133266;

	public PVEPOIStageConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		GroupList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			GroupList.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Weights = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			Weights.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		CommonMonsterConfig = new Dictionary<LevelType, List<int>>(num3 * 3 / 2);
		for (int k = 0; k < num3; k++)
		{
			LevelType key = (LevelType)_buf.ReadInt();
			int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<int> list = new List<int>(num4);
			for (int l = 0; l < num4; l++)
			{
				int item3 = _buf.ReadInt();
				list.Add(item3);
			}
			CommonMonsterConfig.Add(key, list);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		CommonMonsterAttrConfig = new Dictionary<LevelType, int>(num5 * 3 / 2);
		for (int m = 0; m < num5; m++)
		{
			LevelType key2 = (LevelType)_buf.ReadInt();
			int value = _buf.ReadInt();
			CommonMonsterAttrConfig.Add(key2, value);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		CommonMonsterDropConfig = new Dictionary<LevelType, List<int>>(num6 * 3 / 2);
		for (int n = 0; n < num6; n++)
		{
			LevelType key3 = (LevelType)_buf.ReadInt();
			int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
			List<int> list2 = new List<int>(num7);
			for (int num8 = 0; num8 < num7; num8++)
			{
				int item4 = _buf.ReadInt();
				list2.Add(item4);
			}
			CommonMonsterDropConfig.Add(key3, list2);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		CommonMonsterPassiveSkillConfig = new Dictionary<LevelType, int>(num9 * 3 / 2);
		for (int num10 = 0; num10 < num9; num10++)
		{
			LevelType key4 = (LevelType)_buf.ReadInt();
			int value2 = _buf.ReadInt();
			CommonMonsterPassiveSkillConfig.Add(key4, value2);
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		StaticMonsterDensity = new List<float>(num11);
		for (int num12 = 0; num12 < num11; num12++)
		{
			float item5 = _buf.ReadFloat();
			StaticMonsterDensity.Add(item5);
		}
		int num13 = Math.Min(_buf.ReadSize(), _buf.Size);
		StaticInteractConfig = new List<Dictionary<int, int>>(num13);
		for (int num14 = 0; num14 < num13; num14++)
		{
			int num15 = Math.Min(_buf.ReadSize(), _buf.Size);
			Dictionary<int, int> dictionary = new Dictionary<int, int>(num15 * 3 / 2);
			for (int num16 = 0; num16 < num15; num16++)
			{
				int key5 = _buf.ReadInt();
				int value3 = _buf.ReadInt();
				dictionary.Add(key5, value3);
			}
			StaticInteractConfig.Add(dictionary);
		}
		int num17 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageScoreRange = new int[num17][];
		for (int num18 = 0; num18 < num17; num18++)
		{
			int num19 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num19];
			for (int num20 = 0; num20 < num19; num20++)
			{
				int num21 = _buf.ReadInt();
				array[num20] = num21;
			}
			StageScoreRange[num18] = array;
		}
		int num22 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageScoreParam = new float[num22];
		for (int num23 = 0; num23 < num22; num23++)
		{
			float num24 = _buf.ReadFloat();
			StageScoreParam[num23] = num24;
		}
		int num25 = Math.Min(_buf.ReadSize(), _buf.Size);
		InGameScoreParam = new Dictionary<int, float[]>(num25 * 3 / 2);
		for (int num26 = 0; num26 < num25; num26++)
		{
			int key6 = _buf.ReadInt();
			int num27 = Math.Min(_buf.ReadSize(), _buf.Size);
			float[] array2 = new float[num27];
			for (int num28 = 0; num28 < num27; num28++)
			{
				float num29 = _buf.ReadFloat();
				array2[num28] = num29;
			}
			InGameScoreParam.Add(key6, array2);
		}
		int num30 = Math.Min(_buf.ReadSize(), _buf.Size);
		DifficultyAddBuff = new Dictionary<int, float[]>(num30 * 3 / 2);
		for (int num31 = 0; num31 < num30; num31++)
		{
			int key7 = _buf.ReadInt();
			int num32 = Math.Min(_buf.ReadSize(), _buf.Size);
			float[] array3 = new float[num32];
			for (int num33 = 0; num33 < num32; num33++)
			{
				float num34 = _buf.ReadFloat();
				array3[num33] = num34;
			}
			DifficultyAddBuff.Add(key7, array3);
		}
	}

	public static PVEPOIStageConfig DeserializePVEPOIStageConfig(ByteBuf _buf)
	{
		return new PVEPOIStageConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1121133266;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",groupList:" + StringUtil.CollectionToString(GroupList) + ",weights:" + StringUtil.CollectionToString(Weights) + ",commonMonsterConfig:" + StringUtil.CollectionToString(CommonMonsterConfig) + ",commonMonsterAttrConfig:" + StringUtil.CollectionToString(CommonMonsterAttrConfig) + ",commonMonsterDropConfig:" + StringUtil.CollectionToString(CommonMonsterDropConfig) + ",commonMonsterPassiveSkillConfig:" + StringUtil.CollectionToString(CommonMonsterPassiveSkillConfig) + ",staticMonsterDensity:" + StringUtil.CollectionToString(StaticMonsterDensity) + ",staticInteractConfig:" + StringUtil.CollectionToString(StaticInteractConfig) + ",StageScoreRange:" + StringUtil.CollectionToString(StageScoreRange) + ",StageScoreParam:" + StringUtil.CollectionToString(StageScoreParam) + ",InGameScoreParam:" + StringUtil.CollectionToString(InGameScoreParam) + ",DifficultyAddBuff:" + StringUtil.CollectionToString(DifficultyAddBuff) + ",}";
	}
}
