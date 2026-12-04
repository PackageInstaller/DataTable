using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class PVETowerStageGroupConfig : BeanBase
{
	public readonly int Id;

	public readonly Dictionary<int, int> StageGroup;

	public readonly Dictionary<int, int> StageGroupID;

	public readonly int[][] StageGroupsLobby;

	public readonly List<GroupPairs> StageGroups;

	public readonly int[][] StageScoreRange;

	public readonly float[] StageScoreParam;

	public const int __ID__ = 1589040848;

	public PVETowerStageGroupConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		StageGroup = new Dictionary<int, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			int key = _buf.ReadInt();
			int value = _buf.ReadInt();
			StageGroup.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageGroupID = new Dictionary<int, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			int key2 = _buf.ReadInt();
			int value2 = _buf.ReadInt();
			StageGroupID.Add(key2, value2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageGroupsLobby = new int[num3][];
		for (int k = 0; k < num3; k++)
		{
			int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num4];
			for (int l = 0; l < num4; l++)
			{
				int num5 = _buf.ReadInt();
				array[l] = num5;
			}
			StageGroupsLobby[k] = array;
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageGroups = new List<GroupPairs>(num6);
		for (int m = 0; m < num6; m++)
		{
			GroupPairs item = GroupPairs.DeserializeGroupPairs(_buf);
			StageGroups.Add(item);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageScoreRange = new int[num7][];
		for (int n = 0; n < num7; n++)
		{
			int num8 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array2 = new int[num8];
			for (int num9 = 0; num9 < num8; num9++)
			{
				int num10 = _buf.ReadInt();
				array2[num9] = num10;
			}
			StageScoreRange[n] = array2;
		}
		int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
		StageScoreParam = new float[num11];
		for (int num12 = 0; num12 < num11; num12++)
		{
			float num13 = _buf.ReadFloat();
			StageScoreParam[num12] = num13;
		}
	}

	public static PVETowerStageGroupConfig DeserializePVETowerStageGroupConfig(ByteBuf _buf)
	{
		return new PVETowerStageGroupConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1589040848;
	}

	public void ResolveRef(Tables tables)
	{
		foreach (GroupPairs stageGroup in StageGroups)
		{
			stageGroup?.ResolveRef(tables);
		}
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",stageGroup:" + StringUtil.CollectionToString(StageGroup) + ",stageGroupID:" + StringUtil.CollectionToString(StageGroupID) + ",stageGroupsLobby:" + StringUtil.CollectionToString(StageGroupsLobby) + ",stageGroups:" + StringUtil.CollectionToString(StageGroups) + ",StageScoreRange:" + StringUtil.CollectionToString(StageScoreRange) + ",StageScoreParam:" + StringUtil.CollectionToString(StageScoreParam) + ",}";
	}
}
