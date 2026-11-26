using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.Scenario;

public class ScenarioDataHelper
{
	public bool TipShow;

	public int GetFinalRankByScore(ulong inputScore)
	{
		int num = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		if (num <= 0)
		{
			num = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		}
		return GetFinalRankByScore(num, inputScore);
	}

	public int GetFinalRankByScore(int activityId, ulong inputScore)
	{
		return TDBaseTable<TDGameEventsCulFinalrecordTable, TDGameEventsCulFinalrecord, int>.GetInstance().GetRankByScore(activityId, inputScore);
	}

	public int GetConditionId(string conditionStr)
	{
		if (string.IsNullOrEmpty(conditionStr))
		{
			MJLog.LogError("配置输入不对");
			return 0;
		}
		if (!int.TryParse(conditionStr.Split('|')[0], out var result))
		{
			MJLog.LogError("配置输入不对，获取ConditionID失败");
			return 0;
		}
		return result;
	}

	public (int, int) GetRewardProgressByConditionId(string conditionStr)
	{
		if (conditionStr == null)
		{
			MJLog.LogError("配置输入不对");
			return (0, 0);
		}
		string[] array = conditionStr.Split('|');
		if (array.Length < 2)
		{
			MJLog.LogError("配置输入不对");
			return (0, 0);
		}
		if (!int.TryParse(array[0], out var result))
		{
			MJLog.LogError("配置输入不对，获取ConditionID失败");
			return (0, 0);
		}
		if (!int.TryParse(array[1], out var result2))
		{
			MJLog.LogError("配置输入不对，获取ActivityID失败");
			return (0, 0);
		}
		switch (result)
		{
		case 80003:
		{
			if (array.Length < 3)
			{
				MJLog.LogError("配置输入不对，参数不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result14))
			{
				MJLog.LogError("配置输入不对，参数错误");
				return (0, 0);
			}
			int endBookNum = AzurWorld.scenarioManager.GlobalData.GetEndBookNum(result2, GrowUpEndStateType.GrowupEndComplete);
			int num3 = result14;
			return (Math.Clamp(endBookNum, 0, num3), num3);
		}
		case 80004:
		{
			if (array.Length < 3)
			{
				MJLog.LogError("配置输入不对，参数不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result7))
			{
				MJLog.LogError("配置输入不对，参数错误");
				return (0, 0);
			}
			return ((AzurWorld.scenarioManager.GlobalData.GetEndBookDic(result2).get_Item(result7).State == GrowUpEndStateType.GrowupEndComplete) ? 1 : 0, 1);
		}
		case 80006:
		{
			if (array.Length < 3)
			{
				MJLog.LogError("配置输入不对，参数不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result5))
			{
				MJLog.LogError("配置输入不对，参数错误");
				return (0, 0);
			}
			IReadOnlyDictionary<int, EndBookSave> endBookDic = AzurWorld.scenarioManager.GlobalData.GetEndBookDic(result2);
			int num = 0;
			foreach (var (_, endBookSave2) in endBookDic)
			{
				num = (((int)endBookSave2.HistoryTopRating > num) ? ((int)endBookSave2.HistoryTopRating) : num);
			}
			num = Math.Clamp(num, 0, result5);
			return (num, result5);
		}
		case 80007:
		{
			if (array.Length < 3)
			{
				MJLog.LogError("配置输入不对，参数不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result10))
			{
				MJLog.LogError("配置输入不对，参数错误");
				return (0, 0);
			}
			if (!AzurWorld.scenarioManager.EndlessTrial.Data.ScenarioSaves.TryGetValue(result2, out var value))
			{
				return (0, 0);
			}
			return (Math.Clamp(value.EndlessMaxScore, 0, result10), result10);
		}
		case 80008:
		{
			if (array.Length < 3)
			{
				MJLog.LogError("配置输入不对，参数不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result12))
			{
				MJLog.LogError("配置输入不对，参数错误");
				return (0, 0);
			}
			return ((result12 * 100 <= AzurWorld.scenarioManager.EndlessTrial.Data.GetHighestGlobalRank(result2)) ? 1 : 0, 1);
		}
		case 80013:
		{
			if (array.Length < 4)
			{
				MJLog.LogError("参数数量不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result8) || !int.TryParse(array[3], out var result9))
			{
				MJLog.LogError("参数错误");
				return (0, 0);
			}
			return (Math.Clamp(AzurWorld.scenarioManager.GlobalData.GetTrainCount(result2, result8), 0, result9), result9);
		}
		case 80014:
		{
			if (array.Length < 3)
			{
				MJLog.LogError("参数数量不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result13))
			{
				MJLog.LogError("参数错误");
				return (0, 0);
			}
			return (Math.Clamp(AzurWorld.scenarioManager.GlobalData.GetRestCount(result2), 0, result13), result13);
		}
		case 80015:
		{
			if (array.Length < 3)
			{
				MJLog.LogError("参数数量不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result6))
			{
				MJLog.LogError("参数错误");
				return (0, 0);
			}
			return (Math.Clamp(AzurWorld.scenarioManager.GlobalData.GetEventStepCount(result2), 0, result6), result6);
		}
		case 80016:
		{
			if (array.Length < 3)
			{
				MJLog.LogError("参数数量不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result11))
			{
				MJLog.LogError("参数错误");
				return (0, 0);
			}
			return (Math.Clamp(AzurWorld.scenarioManager.GlobalData.GetTrainStamina(result2), 0, result11), result11);
		}
		case 80017:
		{
			if (array.Length < 4)
			{
				MJLog.LogError("参数数量不够");
				return (0, 0);
			}
			if (!int.TryParse(array[2], out var result3) || !int.TryParse(array[3], out var result4))
			{
				MJLog.LogError("参数错误");
				return (0, 0);
			}
			return (Math.Clamp(AzurWorld.scenarioManager.GlobalData.GetTotalMoneyObtained(result2, (EScenarioMoneyObtainType)result3), 0, result4), result4);
		}
		default:
			MJLog.LogError("未实现的内容，ID：{0}", result);
			return (0, 0);
		}
	}

	public float GetPointsRate(bool runtime, int saveIndex)
	{
		int activityId = (runtime ? AzurWorld.scenarioManager.RuntimeData.ActivityID : AzurWorld.scenarioManager.GlobalData.CurSelectionID);
		return GetPointsRate(activityId, runtime, saveIndex);
	}

	public float GetPointsRate(int activityId, bool runtime, int saveIndex)
	{
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		ScenarioEndlessSave data;
		if (runtime)
		{
			dictionary = AzurWorld.scenarioManager.RuntimeData.attributeValue;
		}
		else if (AzurWorld.scenarioManager.EndlessTrial.Data.TryGetEndlessSaveData(activityId, saveIndex, out data))
		{
			dictionary = data.AttributeDic.ToDictionary((KeyValuePair<int, TrainEndlessAttrSave> kv) => kv.Value.ID, (KeyValuePair<int, TrainEndlessAttrSave> kv) => kv.Value.Value);
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			num += item.Value;
		}
		TDGameEventsCulRank dataByTotalAttr = TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance().GetDataByTotalAttr(activityId, num);
		if (!(dataByTotalAttr != null))
		{
			return 1f;
		}
		return (float)dataByTotalAttr.coefficient / 10000f;
	}

	public int GetAttrRank(int attrVal)
	{
		int num = AzurWorld.scenarioManager.RuntimeData.ActivityID;
		if (num <= 0)
		{
			num = AzurWorld.scenarioManager.GlobalData.CurSelectionID;
		}
		return GetAttrRank(num, attrVal);
	}

	public int GetAttrRank(int activityId, int attrVal)
	{
		return AzurWorld.scenarioManager.RuntimeData.GetAttrRankData(activityId, attrVal).rating;
	}

	public bool IsTrueEndingTimeUnlocked(int activityId)
	{
		if (activityId != 60002 && activityId != 60001)
		{
			return false;
		}
		ActivityConf activityConf = AzurWorld.scenarioManager.GlobalData.GetActivityConf(activityId);
		if (activityConf == null)
		{
			return false;
		}
		int num = -1;
		foreach (var (_, tDGameEventsCulStarting2) in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (tDGameEventsCulStarting2.systemId == activityId && tDGameEventsCulStarting2.unlockTime != 0 && tDGameEventsCulStarting2.difficult == 0)
			{
				num = tDGameEventsCulStarting2.unlockTime;
			}
		}
		if (num == -1)
		{
			return false;
		}
		if (TimeUtility.DateTimeToTimestamp(TimeUtility.TimestampToDateTime(activityConf.startTime).Date.AddDays(num).AddHours(4.0)) <= TimeUtility.NowServer)
		{
			return TimeUtility.NowServer <= (double)activityConf.endTime;
		}
		return false;
	}

	public bool IsTrueEndingCondUnlocked(int activityId)
	{
		if (activityId != 60002 && activityId != 60001)
		{
			return false;
		}
		foreach (var (_, tDGameEventsCulStarting2) in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (tDGameEventsCulStarting2.systemId == activityId && tDGameEventsCulStarting2.unlockTime != 0 && tDGameEventsCulStarting2.difficult == 0)
			{
				List<int> resultList = AzurCollectionPool<List<int>, int>.Get();
				tDGameEventsCulStarting2.condition.ToListInt(ref resultList);
				bool result = resultList.Count == 0 || AzurWorld.ConditionMgr.CheckCond(resultList);
				AzurCollectionPool<List<int>, int>.Release(resultList);
				return result;
			}
		}
		return false;
	}

	public bool IsStartingTrueEnding(int activityId, int startingId)
	{
		foreach (var (_, tDGameEventsCulStarting2) in TDBaseTable<TDGameEventsCulStartingTable, TDGameEventsCulStarting, int>.GetInstance())
		{
			if (tDGameEventsCulStarting2.systemId == activityId && tDGameEventsCulStarting2.startingId == startingId && tDGameEventsCulStarting2.difficult == 0)
			{
				return tDGameEventsCulStarting2.unlockTime != 0;
			}
		}
		return false;
	}

	public bool NeedTrueEndingReddot(int activityId)
	{
		GameEventStore store = GameEventStore.GetStore();
		if (store == null || !store.TryGetGameEventData(activityId, out var gameEventData))
		{
			return false;
		}
		if (gameEventData is GameEventData_Scenario gameEventData_Scenario)
		{
			return gameEventData_Scenario.NeedTrueEndingReddot();
		}
		return false;
	}

	public bool NeedTrueEndingStartingReddot(int activityId)
	{
		return NeedTrueEndingReddot(activityId);
	}
}
