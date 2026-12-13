using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class FengShenGameUtil
{
	public const int DefaultFaBaoLevel = 1;

	public static bool CanOpen(bool _1 = true)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FengShen, _1))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo entryInfo = GetEntryInfo(_1);
		return entryInfo != null;
	}

	public static ConfigDataFengShenEntryInfo GetEntryInfo(bool _1 = false)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return null;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = gamePlayer._0024ItD();
		if (configDataFengShenEntryInfo == null && _1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		return configDataFengShenEntryInfo;
	}

	public static FengShenRoundInfo GetRoundInfo()
	{
		return GameStaticVar.gamePlayer?._0024jwd();
	}

	public static int GetServerTotalDay()
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		int count = ConfigDataLoader.Instance.GetAllConfigDataFengShenScheduleInfo().Count;
		if (roundInfo == null)
		{
			return 0;
		}
		return roundInfo.Loop * count + roundInfo.Schedule;
	}

	public static bool IsBattleDay()
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return false;
		}
		return ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(roundInfo.Schedule)?.IsBattleSchedule ?? false;
	}

	public static bool IsNextDayBattleDay()
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		int num = ((roundInfo != null) ? (roundInfo.Schedule + 1) : 0);
		return ((num > 0) ? ConfigDataLoader.Instance.GetConfigDataFengShenScheduleInfo(num) : null)?.IsBattleSchedule ?? false;
	}

	public static int GetBattleDayTimer(int _1 = 0)
	{
		int count = ConfigDataLoader.Instance.GetAllConfigDataFengShenScheduleInfo().Count;
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return 0;
		}
		return count - Mathf.Max(roundInfo.Schedule % count, 0) - _1;
	}

	public static int GetClientLoop(int _1 = 0)
	{
		int count = ConfigDataLoader.Instance.GetAllConfigDataFengShenScheduleInfo().Count;
		int num = Mathf.Max(GetServerTotalDay(), 0) + _1;
		return num / count + ((num % count > 0) ? 1 : 0);
	}

	public static int GetBattleSceneId()
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return 0;
		}
		ConfigDataFengShenRoundChiefRelationInfo relationInfo = ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(roundInfo.Round, roundInfo.ChiefId);
		if (relationInfo.LoopBattleScenes.Count <= roundInfo.Loop)
		{
			return 0;
		}
		return relationInfo.LoopBattleScenes.get_Item(roundInfo.Loop);
	}

	public static int GetChiefCompleteRound(int _1)
	{
		return GameStaticVar.gamePlayer?._0024kwd(_1) ?? 0;
	}

	public static bool HaveRedMark()
	{
		if (!CanOpen(_1: false))
		{
			return false;
		}
		if (HaveMapEventRedMark())
		{
			return true;
		}
		if (HaveMissionRedMark())
		{
			return true;
		}
		if (HaveJunXieRedMark())
		{
			return true;
		}
		if (HaveLianBingRedMark())
		{
			return true;
		}
		if (HavePracticeRedMark())
		{
			return true;
		}
		return false;
	}

	public static bool HaveMissionRedMark()
	{
		if (!CanOpen(_1: false))
		{
			return false;
		}
		return CommonActivityAchievementUITask.HasRedPoint(GetEntryInfo().MissionIds);
	}

	public static bool HaveMapEventRedMark()
	{
		if (!CanOpen(_1: false))
		{
			return false;
		}
		FengShenRoundInfo roundInfo = GetRoundInfo();
		for (int i = 0; i < roundInfo.MapEvents.Count; i++)
		{
			if (!roundInfo.MapEvents.get_Item(i).IsFinished)
			{
				return true;
			}
		}
		return false;
	}

	public static int GetFirstUnFinishEventId(int _1 = int.MinValue)
	{
		if (!CanOpen(_1: false))
		{
			return 0;
		}
		FengShenRoundInfo roundInfo = GetRoundInfo();
		for (int i = 0; i < roundInfo.MapEvents.Count; i++)
		{
			if (!roundInfo.MapEvents.get_Item(i).IsFinished && (roundInfo.MapEvents.get_Item(i).Location == _1 || _1 == int.MinValue))
			{
				return roundInfo.MapEvents.get_Item(i).Id;
			}
		}
		return 0;
	}

	public static bool HaveMustHandleMapEvent()
	{
		if (!CanOpen(_1: false))
		{
			return false;
		}
		foreach (FengShenMapEventInfo mapEvent in GetRoundInfo().MapEvents)
		{
			ConfigDataFengShenMapEventInfo configDataFengShenMapEventInfo = ConfigDataLoader.Instance.GetConfigDataFengShenMapEventInfo(mapEvent.Id);
			if (configDataFengShenMapEventInfo != null && configDataFengShenMapEventInfo.MustHandle)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HaveLianBingRedMark()
	{
		if (!CanOpen(_1: false))
		{
			return false;
		}
		if (GetRoundInfo().TrainingInfo.ExecInstructionInfos.Count > 0)
		{
			return false;
		}
		return true;
	}

	public static bool HaveJunXieRedMark()
	{
		if (!CanOpen(_1: false))
		{
			return false;
		}
		FengShenRoundInfo roundInfo = GetRoundInfo();
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(roundInfo.Round);
		if (configDataFengShenRoundInfo == null)
		{
			return false;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		for (int i = 0; i < configDataFengShenRoundInfo.InitTrainingInstructions.Count; i++)
		{
			int num = ((roundInfo.TrainingInfo.InstructionInfos.Count > i) ? roundInfo.TrainingInfo.InstructionInfos.get_Item(i).Id : 0);
			if (num != 0 && gamePlayer._0024FTD(num, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HavePracticeRedMark()
	{
		if (!CanOpen(_1: false))
		{
			return false;
		}
		ConfigDataFengShenPracticeTree practiceTree = GetPracticeTree();
		if (practiceTree == null)
		{
			return false;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		int ;
		for (int i = 0; i < practiceTree.Line1Nodes.Count; i++)
		{
			int nodeId = practiceTree.Line1Nodes.get_Item(i).NodeId;
			if (gamePlayer._0024LtD(nodeId, out ))
			{
				return true;
			}
		}
		for (int j = 0; j < practiceTree.Line2Nodes.Count; j++)
		{
			int nodeId2 = practiceTree.Line2Nodes.get_Item(j).NodeId;
			if (gamePlayer._0024LtD(nodeId2, out ))
			{
				return true;
			}
		}
		for (int k = 0; k < practiceTree.Line3Nodes.Count; k++)
		{
			int nodeId3 = practiceTree.Line3Nodes.get_Item(k).NodeId;
			if (gamePlayer._0024LtD(nodeId3, out ))
			{
				return true;
			}
		}
		for (int l = 0; l < practiceTree.Line4Nodes.Count; l++)
		{
			int nodeId4 = practiceTree.Line4Nodes.get_Item(l).NodeId;
			if (gamePlayer._0024LtD(nodeId4, out ))
			{
				return true;
			}
		}
		for (int m = 0; m < practiceTree.Line12Nodes.Count; m++)
		{
			int nodeId5 = practiceTree.Line12Nodes.get_Item(m).NodeId;
			if (gamePlayer._0024LtD(nodeId5, out ))
			{
				return true;
			}
		}
		for (int n = 0; n < practiceTree.Line34Nodes.Count; n++)
		{
			int nodeId6 = practiceTree.Line34Nodes.get_Item(n).NodeId;
			if (gamePlayer._0024LtD(nodeId6, out ))
			{
				return true;
			}
		}
		for (int num = 0; num < practiceTree.Line1234Nodes.Count; num++)
		{
			int nodeId7 = practiceTree.Line1234Nodes.get_Item(num).NodeId;
			if (gamePlayer._0024LtD(nodeId7, out ))
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataFengShenPracticeTree GetPracticeTree()
	{
		if (!CanOpen(_1: false))
		{
			return null;
		}
		FengShenRoundInfo roundInfo = GetRoundInfo();
		foreach (KeyValuePair<int, ConfigDataFengShenPracticeTree> item in ConfigDataLoader.Instance.GetAllConfigDataFengShenPracticeTree())
		{
			if (item.Value.CharId == roundInfo.ChiefId && item.Value.RoundId == roundInfo.Round)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static void ClearLocalData()
	{
		CheckLocalData(_1: true);
	}

	public static void UpdateLocalTargetPracticeNodeId(int _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			CheckLocalData();
			gamePlayer._0024zzd(GameFunctionType.GameFunctionType_FengShen, 2003);
			gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_FengShen, 2003, _1);
		}
	}

	public static int GetLocalTargetPracticeNodeId()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return 0;
		}
		CheckLocalData();
		if (!gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_FengShen, 2003, out var ))
		{
			return 0;
		}
		return ;
	}

	public static ConfigDataFengShenAssistListInfo GetAssistListConfig()
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		ConfigDataFengShenRoundChiefRelationInfo configDataFengShenRoundChiefRelationInfo = ((roundInfo == null) ? null : ConfigDataFengShenRoundChiefRelationInfo.GetRelationInfo(roundInfo.Round, roundInfo.ChiefId));
		if (configDataFengShenRoundChiefRelationInfo == null)
		{
			Debug.Log("FengShenSelectAssist : null roundinfo or chiefRelationCnf");
			return null;
		}
		if (roundInfo.Loop < 0 || roundInfo.Loop >= configDataFengShenRoundChiefRelationInfo.LoopAssistList.Count)
		{
			Debug.LogError("FengShenSelectAssist error: loop:" + roundInfo.Loop);
			return null;
		}
		int num = configDataFengShenRoundChiefRelationInfo.LoopAssistList.get_Item(roundInfo.Loop);
		ConfigDataFengShenAssistListInfo configDataFengShenAssistListInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistListInfo(num);
		if (configDataFengShenAssistListInfo == null)
		{
			Debug.Log("FengShenSelectAssist : null AssistListInfo:" + num);
			return null;
		}
		return configDataFengShenAssistListInfo;
	}

	public static int GetEndRoundId()
	{
		ConfigDataFengShenEntryInfo entryInfo = GetEntryInfo();
		if (entryInfo == null)
		{
			return 0;
		}
		int startRoundId = entryInfo.StartRoundId;
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(startRoundId);
		while (configDataFengShenRoundInfo.NextRoundId != 0)
		{
			configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(configDataFengShenRoundInfo.NextRoundId);
		}
		return configDataFengShenRoundInfo.ID;
	}

	public static IStaticActor GetPreviewStaticActor(int _1)
	{
		int endRoundId = GetEndRoundId();
		if (ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(endRoundId) == null)
		{
			return null;
		}
		int maxLevel = ConfigDataFengShenLevelInfo.GetMaxLevel();
		return GameStaticVar.gamePlayer._0024Jwd(_1, endRoundId, maxLevel);
	}

	public static bool IsSkillUnlock(int _1, int _1)
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return true;
		}
		int skillUnlockLevel = GetSkillUnlockLevel(_1, _1);
		return roundInfo.TeamLevel >= skillUnlockLevel;
	}

	public static int GetSkillUnlockLevel(int _1, int _1)
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return 0;
		}
		List<ConfigDataFengShenSkillInfo> skillInfoList = ConfigDataFengShenSkillInfo.GetSkillInfoList(roundInfo.Round, _1);
		for (int num = (skillInfoList?.Count ?? 0) - 1; num >= 0; num--)
		{
			ConfigDataFengShenSkillInfo configDataFengShenSkillInfo = skillInfoList.get_Item(num);
			if (configDataFengShenSkillInfo.PassiveSkills.Contains(_1) || configDataFengShenSkillInfo.Skills.Contains(_1))
			{
				return configDataFengShenSkillInfo.Level;
			}
		}
		return 0;
	}

	public static void GetAllSkillIds(bool _1, int _1, ref List<int> _1)
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return;
		}
		if (_1 == null)
		{
			_1 = new List<int>();
		}
		_1.Clear();
		List<ConfigDataFengShenSkillInfo> skillInfoList = ConfigDataFengShenSkillInfo.GetSkillInfoList(roundInfo.Round, _1);
		for (int num = (skillInfoList?.Count ?? 0) - 1; num >= 0; num--)
		{
			ConfigDataFengShenSkillInfo configDataFengShenSkillInfo = skillInfoList.get_Item(num);
			RepeatedField<int> repeatedField = (_1 ? configDataFengShenSkillInfo.Skills : configDataFengShenSkillInfo.PassiveSkills);
			int num2 = repeatedField?.Count ?? 0;
			for (int i = 0; i < num2; i++)
			{
				if (!_1.Contains(repeatedField.get_Item(i)))
				{
					_1.Add(repeatedField.get_Item(i));
				}
			}
		}
	}

	public static int GetChiefNextRoundId(int _1)
	{
		int chiefCompleteRound = GetChiefCompleteRound(_1);
		ConfigDataFengShenRoundInfo configDataFengShenRoundInfo = ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(chiefCompleteRound);
		if (configDataFengShenRoundInfo == null)
		{
			return GetEntryInfo()?.StartRoundId ?? 0;
		}
		int nextRoundId = configDataFengShenRoundInfo.NextRoundId;
		if (nextRoundId != 0)
		{
			return nextRoundId;
		}
		return chiefCompleteRound;
	}

	public static bool CanPracticeTargetNode(int _1)
	{
		int _2;
		return GameStaticVar.gamePlayer._0024LtD(_1, out _2);
	}

	public static bool IsLearnedPracticeNode(int _1)
	{
		return GetRoundInfo()?.LearnedPracticeNodes.Contains(_1) ?? false;
	}

	public static int GetPropertyValueByType(FengShenTrainingPropertyType _1)
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return 0;
		}
		roundInfo.TrainingInfo.Properties.TryGetValue(_1, out var value);
		return value;
	}

	public static ConfigDataSkillInfo GetSkillInfoByFaBaoId(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(_1)?.GetLevelInfo(1).SkillInfo;
	}

	private static void CheckLocalData(bool _1 = false)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		FengShenRoundInfo roundInfo = GetRoundInfo();
		ILBOperationalActivityBase iLBOperationalActivityBase = gamePlayer?._0024UYD(OperationalActivityType.OperationalActivityType_FengShen, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase != null)
		{
			int num = iLBOperationalActivityBase._0024pIe();
			int num2 = roundInfo?.Round ?? 0;
			int num3 = roundInfo?.ChiefId ?? 0;
			gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_FengShen, 2000, out var _2);
			gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_FengShen, 2002, out var _3);
			gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_FengShen, 2001, out var _4);
			if ((num != _2 || num3 != _4 || num2 != _3) | _1)
			{
				gamePlayer._0024yzd(GameFunctionType.GameFunctionType_FengShen);
				gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_FengShen, 2000, num);
				gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_FengShen, 2002, num2);
				gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_FengShen, 2001, num3);
				gamePlayer._0024Yzd(GameFunctionType.GameFunctionType_FengShen, 2003, 0);
			}
		}
	}
}
