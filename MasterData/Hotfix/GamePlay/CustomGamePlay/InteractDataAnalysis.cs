using System.Collections.Generic;
using System.Text;

namespace CustomGamePlay;

public class InteractDataAnalysis
{
	private Dictionary<string, List<int>> LevelMission2InteractCountDic = new Dictionary<string, List<int>>();

	private Dictionary<uint, List<int>> IDMS2InteractCountDic = new Dictionary<uint, List<int>>();

	private const string NotLevelMissionStr = "InteractDataAnalysis_NotLevelMission";

	private uint GetIDMSExtend(uint idms, uint extendeModeID)
	{
		return idms * 10 + extendeModeID;
	}

	public override string ToString()
	{
		return InteractTypeDicToString();
	}

	public void Clear()
	{
		LevelMission2InteractCountDic.Clear();
		IDMS2InteractCountDic.Clear();
	}

	public void SpawnInteractCollection(uint idms, uint extendeModeID, int InteractID, string levelMission = "")
	{
		uint iDMSExtend = GetIDMSExtend(idms, extendeModeID);
		if (!IDMS2InteractCountDic.ContainsKey(iDMSExtend))
		{
			IDMS2InteractCountDic.Add(iDMSExtend, new List<int>());
		}
		IDMS2InteractCountDic[iDMSExtend].Add(InteractID);
		if (levelMission != "")
		{
			if (!LevelMission2InteractCountDic.ContainsKey(levelMission))
			{
				LevelMission2InteractCountDic.Add(levelMission, new List<int>());
			}
			LevelMission2InteractCountDic[levelMission].Add(InteractID);
		}
		else
		{
			if (!LevelMission2InteractCountDic.ContainsKey("InteractDataAnalysis_NotLevelMission"))
			{
				LevelMission2InteractCountDic.Add("InteractDataAnalysis_NotLevelMission", new List<int>());
			}
			LevelMission2InteractCountDic["InteractDataAnalysis_NotLevelMission"].Add(InteractID);
		}
	}

	private string InteractTypeDicToString()
	{
		StringBuilder stringBuilder = new StringBuilder(" -----------------------[单POI 总交互物量]:------------------------------------\n ");
		foreach (KeyValuePair<uint, List<int>> item in IDMS2InteractCountDic)
		{
			uint key = item.Key;
			List<int> value = item.Value;
			stringBuilder.Append($"[{key}:Count is {value.Count}] -->");
			for (int i = 0; i < value.Count; i++)
			{
				int num = value[i];
				stringBuilder.Append($"({num}),");
			}
			stringBuilder.Append(" \n ");
		}
		stringBuilder.Append("\n  ----------------------[全部POI 任务交互物量]-------------------------------------\n ");
		foreach (KeyValuePair<string, List<int>> item2 in LevelMission2InteractCountDic)
		{
			string key2 = item2.Key;
			List<int> value2 = item2.Value;
			stringBuilder.Append($"[{key2}:Count is {value2.Count}] -->");
			for (int j = 0; j < value2.Count; j++)
			{
				int num2 = value2[j];
				stringBuilder.Append($"({num2}),");
			}
			stringBuilder.Append(" \n ");
		}
		return stringBuilder.ToString();
	}
}
