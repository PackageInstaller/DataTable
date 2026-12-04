using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class LevelPVEMonsterKill : BeanBase
{
	public readonly int MapId;

	public readonly List<long> MissionId;

	public readonly List<int> BattleTimeLimit;

	public readonly List<float> MonsterRefreshInterval;

	public readonly List<int> MonsterPresentMaxCount;

	public readonly List<int> ZakoCount;

	public readonly List<int> NormalCount;

	public readonly List<int> EliteCount;

	public readonly int[][] BossConfig;

	public readonly int RestStageInterval;

	public const int __ID__ = -2120786502;

	public LevelPVEMonsterKill(ByteBuf _buf)
	{
		MapId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		MissionId = new List<long>(num);
		for (int i = 0; i < num; i++)
		{
			long item = _buf.ReadLong();
			MissionId.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		BattleTimeLimit = new List<int>(num2);
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			BattleTimeLimit.Add(item2);
		}
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		MonsterRefreshInterval = new List<float>(num3);
		for (int k = 0; k < num3; k++)
		{
			float item3 = _buf.ReadFloat();
			MonsterRefreshInterval.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		MonsterPresentMaxCount = new List<int>(num4);
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			MonsterPresentMaxCount.Add(item4);
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		ZakoCount = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			ZakoCount.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		NormalCount = new List<int>(num6);
		for (int n = 0; n < num6; n++)
		{
			int item6 = _buf.ReadInt();
			NormalCount.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		EliteCount = new List<int>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			int item7 = _buf.ReadInt();
			EliteCount.Add(item7);
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		BossConfig = new int[num9][];
		for (int num10 = 0; num10 < num9; num10++)
		{
			int num11 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num11];
			for (int num12 = 0; num12 < num11; num12++)
			{
				int num13 = _buf.ReadInt();
				array[num12] = num13;
			}
			BossConfig[num10] = array;
		}
		RestStageInterval = _buf.ReadInt();
	}

	public static LevelPVEMonsterKill DeserializeLevelPVEMonsterKill(ByteBuf _buf)
	{
		return new LevelPVEMonsterKill(_buf);
	}

	public override int GetTypeId()
	{
		return -2120786502;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ mapId:" + MapId + ",MissionId:" + StringUtil.CollectionToString(MissionId) + ",BattleTimeLimit:" + StringUtil.CollectionToString(BattleTimeLimit) + ",MonsterRefreshInterval:" + StringUtil.CollectionToString(MonsterRefreshInterval) + ",MonsterPresentMaxCount:" + StringUtil.CollectionToString(MonsterPresentMaxCount) + ",ZakoCount:" + StringUtil.CollectionToString(ZakoCount) + ",NormalCount:" + StringUtil.CollectionToString(NormalCount) + ",EliteCount:" + StringUtil.CollectionToString(EliteCount) + ",BossConfig:" + StringUtil.CollectionToString(BossConfig) + ",RestStageInterval:" + RestStageInterval + ",}";
	}
}
