using System.Collections.Generic;
using System.Text;

namespace CustomGamePlay;

public class MonsterDataAnalysis
{
	public int TotalCounts;

	public int IgnoreCullingCounts;

	private Dictionary<string, List<int>> LevelMission2MonsterCountDic = new Dictionary<string, List<int>>();

	private Dictionary<uint, List<int>> IDMS2MonsterCountDic = new Dictionary<uint, List<int>>();

	private Dictionary<uint, List<int>> IDMS2DynamicMonsterCountDic = new Dictionary<uint, List<int>>();

	private Dictionary<uint, List<int>> IDMS2StaticMonsterCountDic = new Dictionary<uint, List<int>>();

	private Dictionary<uint, List<int>> IDMS2RecycleMonsterCountDic = new Dictionary<uint, List<int>>();

	private Dictionary<uint, int> IDMS2MaxMonsterEntityCountDic = new Dictionary<uint, int>();

	private const string NotMonsterMissionStr = "MonsterDataAnalysis_NotLevelMission";

	public float CullingRatio
	{
		get
		{
			if (TotalCounts == 0 || IgnoreCullingCounts == 0)
			{
				return 1f;
			}
			return (float)(TotalCounts - IgnoreCullingCounts) / (float)TotalCounts;
		}
	}

	public void Clear()
	{
		TotalCounts = 0;
		IgnoreCullingCounts = 0;
		LevelMission2MonsterCountDic.Clear();
		IDMS2MonsterCountDic.Clear();
		IDMS2DynamicMonsterCountDic.Clear();
		IDMS2StaticMonsterCountDic.Clear();
		IDMS2RecycleMonsterCountDic.Clear();
		IDMS2MaxMonsterEntityCountDic.Clear();
	}

	private uint GetIDMSExtend(uint idms, uint extendeModeID)
	{
		return idms * 10 + extendeModeID;
	}

	public void SpawnMonsterCollection(uint idms, uint extendeModeID, int monsterID, bool isDymanicMonster, string levelMission = "")
	{
		uint iDMSExtend = GetIDMSExtend(idms, extendeModeID);
		if (!IDMS2MonsterCountDic.ContainsKey(iDMSExtend))
		{
			IDMS2MonsterCountDic.Add(iDMSExtend, new List<int>());
		}
		IDMS2MonsterCountDic[iDMSExtend].Add(monsterID);
		if (isDymanicMonster)
		{
			if (!IDMS2DynamicMonsterCountDic.ContainsKey(iDMSExtend))
			{
				IDMS2DynamicMonsterCountDic.Add(iDMSExtend, new List<int>());
			}
			IDMS2DynamicMonsterCountDic[iDMSExtend].Add(monsterID);
		}
		else
		{
			if (!IDMS2StaticMonsterCountDic.ContainsKey(iDMSExtend))
			{
				IDMS2StaticMonsterCountDic.Add(iDMSExtend, new List<int>());
			}
			IDMS2StaticMonsterCountDic[iDMSExtend].Add(monsterID);
		}
		if (levelMission == "" || string.IsNullOrEmpty(levelMission))
		{
			levelMission = "MonsterDataAnalysis_NotLevelMission";
		}
		if (!LevelMission2MonsterCountDic.ContainsKey(levelMission))
		{
			LevelMission2MonsterCountDic.Add(levelMission, new List<int>());
		}
		LevelMission2MonsterCountDic[levelMission].Add(monsterID);
	}

	public void MonsterCountCollection(uint idms, uint extendeModeID, int entityCount)
	{
		uint iDMSExtend = GetIDMSExtend(idms, extendeModeID);
		if (!IDMS2MaxMonsterEntityCountDic.ContainsKey(iDMSExtend))
		{
			IDMS2MaxMonsterEntityCountDic.Add(iDMSExtend, 0);
		}
		IDMS2MaxMonsterEntityCountDic[iDMSExtend] = entityCount;
	}

	public void DeSpawnMonsterCollection(uint idms, uint extendeModeID, int monsterID)
	{
		uint iDMSExtend = GetIDMSExtend(idms, extendeModeID);
		if (!IDMS2RecycleMonsterCountDic.ContainsKey(iDMSExtend))
		{
			IDMS2RecycleMonsterCountDic.Add(iDMSExtend, new List<int>());
		}
		IDMS2RecycleMonsterCountDic[iDMSExtend].Add(monsterID);
	}

	public override string ToString()
	{
		return MonsterTypeDicToString();
	}

	private string MonsterTypeDicToString()
	{
		StringBuilder stringBuilder = new StringBuilder($" -----------------------剔除率:({TotalCounts} - {IgnoreCullingCounts}) / {TotalCounts} = {CullingRatio} | [单POI 总刷怪量]:------------------------------------ \n");
		foreach (KeyValuePair<uint, List<int>> item in IDMS2MonsterCountDic)
		{
			uint key = item.Key;
			List<int> value = item.Value;
			stringBuilder.Append($"[{key}:Count  is {value.Count}] -->  ");
			for (int i = 0; i < value.Count; i++)
			{
				int num = value[i];
				stringBuilder.Append($"({num}),");
			}
			stringBuilder.Append(" \n ");
		}
		stringBuilder.Append(" \n ----------------------[单POI 总动态刷怪量]------------------------------------- \n");
		foreach (KeyValuePair<uint, List<int>> item2 in IDMS2DynamicMonsterCountDic)
		{
			uint key2 = item2.Key;
			List<int> value2 = item2.Value;
			stringBuilder.Append($"[{key2}:Count is {value2.Count}] -->");
			for (int j = 0; j < value2.Count; j++)
			{
				int num2 = value2[j];
				stringBuilder.Append($"({num2}),");
			}
			stringBuilder.Append(" \n ");
		}
		stringBuilder.Append("\n  ----------------------[单POI 总静态刷怪量]------------------------------------- \n");
		foreach (KeyValuePair<uint, List<int>> item3 in IDMS2StaticMonsterCountDic)
		{
			uint key3 = item3.Key;
			List<int> value3 = item3.Value;
			stringBuilder.Append($"[{key3}:Count is {value3.Count}] -->");
			for (int k = 0; k < value3.Count; k++)
			{
				int num3 = value3[k];
				stringBuilder.Append($"({num3}),");
			}
			stringBuilder.Append(" \n ");
		}
		stringBuilder.Append(" \n ----------------------[所有POI 刷怪来自任务ID]------------------------------------- \n");
		foreach (KeyValuePair<string, List<int>> item4 in LevelMission2MonsterCountDic)
		{
			string key4 = item4.Key;
			List<int> value4 = item4.Value;
			stringBuilder.Append($"[{key4}:Count is {value4.Count}] -->");
			for (int l = 0; l < value4.Count; l++)
			{
				int num4 = value4[l];
				stringBuilder.Append($"({num4}),");
			}
			stringBuilder.Append(" \n ");
		}
		stringBuilder.Append(" \n ----------------------[单POI 总回收怪量]------------------------------------- \n");
		foreach (KeyValuePair<uint, List<int>> item5 in IDMS2RecycleMonsterCountDic)
		{
			uint key5 = item5.Key;
			List<int> value5 = item5.Value;
			stringBuilder.Append($"[{key5}:Count is {value5.Count}] -->");
			for (int m = 0; m < value5.Count; m++)
			{
				int num5 = value5[m];
				stringBuilder.Append($"({num5}),");
			}
			stringBuilder.Append(" \n ");
		}
		stringBuilder.Append(" \n ----------------------[单POI 最大怪物同时存在数量]------------------------------------- \n");
		foreach (KeyValuePair<uint, int> item6 in IDMS2MaxMonsterEntityCountDic)
		{
			uint key6 = item6.Key;
			int value6 = item6.Value;
			stringBuilder.Append($"[{key6}:MaxCount is  :{value6}] ");
			stringBuilder.Append(" | ");
		}
		return stringBuilder.ToString();
	}
}
