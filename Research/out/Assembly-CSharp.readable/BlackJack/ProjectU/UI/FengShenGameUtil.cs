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

	public static bool CanOpen(bool p1 = true)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_FengShen, p1))
		{
			return false;
		}
		ConfigDataFengShenEntryInfo entryInfo = GetEntryInfo(p1);
		return entryInfo != null;
	}

	public static ConfigDataFengShenEntryInfo GetEntryInfo(bool p1 = false)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return null;
		}
		ConfigDataFengShenEntryInfo configDataFengShenEntryInfo = gamePlayer._0024KuD();
		if (configDataFengShenEntryInfo == null && p1)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		return configDataFengShenEntryInfo;
	}

	public static FengShenRoundInfo GetRoundInfo()
	{
		return GameStaticVar.gamePlayer?._0024lxd();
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

	public static int GetBattleDayTimer(int p1 = 0)
	{
		int count = ConfigDataLoader.Instance.GetAllConfigDataFengShenScheduleInfo().Count;
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return 0;
		}
		return count - Mathf.Max(roundInfo.Schedule % count, 0) - p1;
	}

	public static int GetClientLoop(int p1 = 0)
	{
		int count = ConfigDataLoader.Instance.GetAllConfigDataFengShenScheduleInfo().Count;
		int num = Mathf.Max(GetServerTotalDay(), 0) + p1;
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

	public static int GetChiefCompleteRound(int p1)
	{
		return GameStaticVar.gamePlayer?._0024mxd(p1) ?? 0;
	}

	public static bool HaveRedMark()
	{
		if (!CanOpen(p1: false))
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
		if (!CanOpen(p1: false))
		{
			return false;
		}
		return CommonActivityAchievementUITask.HasRedPoint(GetEntryInfo().MissionIds);
	}

	public static bool HaveMapEventRedMark()
	{
		if (!CanOpen(p1: false))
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

	public static int GetFirstUnFinishEventId(int p1 = int.MinValue)
	{
		if (!CanOpen(p1: false))
		{
			return 0;
		}
		FengShenRoundInfo roundInfo = GetRoundInfo();
		for (int i = 0; i < roundInfo.MapEvents.Count; i++)
		{
			if (!roundInfo.MapEvents.get_Item(i).IsFinished && (roundInfo.MapEvents.get_Item(i).Location == p1 || p1 == int.MinValue))
			{
				return roundInfo.MapEvents.get_Item(i).Id;
			}
		}
		return 0;
	}

	public static bool HaveMustHandleMapEvent()
	{
		if (!CanOpen(p1: false))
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
		if (!CanOpen(p1: false))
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
		if (!CanOpen(p1: false))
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
			if (num != 0 && gamePlayer._0024HUD(num, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HavePracticeRedMark()
	{
		if (!CanOpen(p1: false))
		{
			return false;
		}
		ConfigDataFengShenPracticeTree practiceTree = GetPracticeTree();
		if (practiceTree == null)
		{
			return false;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		int p;
		for (int i = 0; i < practiceTree.Line1Nodes.Count; i++)
		{
			int nodeId = practiceTree.Line1Nodes.get_Item(i).NodeId;
			if (gamePlayer._0024NuD(nodeId, out p))
			{
				return true;
			}
		}
		for (int j = 0; j < practiceTree.Line2Nodes.Count; j++)
		{
			int nodeId2 = practiceTree.Line2Nodes.get_Item(j).NodeId;
			if (gamePlayer._0024NuD(nodeId2, out p))
			{
				return true;
			}
		}
		for (int k = 0; k < practiceTree.Line3Nodes.Count; k++)
		{
			int nodeId3 = practiceTree.Line3Nodes.get_Item(k).NodeId;
			if (gamePlayer._0024NuD(nodeId3, out p))
			{
				return true;
			}
		}
		for (int l = 0; l < practiceTree.Line4Nodes.Count; l++)
		{
			int nodeId4 = practiceTree.Line4Nodes.get_Item(l).NodeId;
			if (gamePlayer._0024NuD(nodeId4, out p))
			{
				return true;
			}
		}
		for (int m = 0; m < practiceTree.Line12Nodes.Count; m++)
		{
			int nodeId5 = practiceTree.Line12Nodes.get_Item(m).NodeId;
			if (gamePlayer._0024NuD(nodeId5, out p))
			{
				return true;
			}
		}
		for (int n = 0; n < practiceTree.Line34Nodes.Count; n++)
		{
			int nodeId6 = practiceTree.Line34Nodes.get_Item(n).NodeId;
			if (gamePlayer._0024NuD(nodeId6, out p))
			{
				return true;
			}
		}
		for (int num = 0; num < practiceTree.Line1234Nodes.Count; num++)
		{
			int nodeId7 = practiceTree.Line1234Nodes.get_Item(num).NodeId;
			if (gamePlayer._0024NuD(nodeId7, out p))
			{
				return true;
			}
		}
		return false;
	}

	public static ConfigDataFengShenPracticeTree GetPracticeTree()
	{
		if (!CanOpen(p1: false))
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
		CheckLocalData(p1: true);
	}

	public static void UpdateLocalTargetPracticeNodeId(int p1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer != null)
		{
			CheckLocalData();
			gamePlayer._0024bAD(GameFunctionType.GameFunctionType_FengShen, 2003);
			gamePlayer._0024AAD(GameFunctionType.GameFunctionType_FengShen, 2003, p1);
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
		if (!gamePlayer._0024BAD(GameFunctionType.GameFunctionType_FengShen, 2003, out var p))
		{
			return 0;
		}
		return p;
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
		int p = configDataFengShenRoundChiefRelationInfo.LoopAssistList.get_Item(roundInfo.Loop);
		ConfigDataFengShenAssistListInfo configDataFengShenAssistListInfo = ConfigDataLoader.Instance.GetConfigDataFengShenAssistListInfo(p);
		if (configDataFengShenAssistListInfo == null)
		{
			Debug.Log("FengShenSelectAssist : null AssistListInfo:" + p);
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

	public static IStaticActor GetPreviewStaticActor(int p1)
	{
		int endRoundId = GetEndRoundId();
		if (ConfigDataLoader.Instance.GetConfigDataFengShenRoundInfo(endRoundId) == null)
		{
			return null;
		}
		int maxLevel = ConfigDataFengShenLevelInfo.GetMaxLevel();
		return GameStaticVar.gamePlayer._0024Lxd(p1, endRoundId, maxLevel);
	}

	public static bool IsSkillUnlock(int p1, int p2)
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return true;
		}
		int skillUnlockLevel = GetSkillUnlockLevel(p1, p2);
		return roundInfo.TeamLevel >= skillUnlockLevel;
	}

	public static int GetSkillUnlockLevel(int p1, int p2)
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return 0;
		}
		List<ConfigDataFengShenSkillInfo> skillInfoList = ConfigDataFengShenSkillInfo.GetSkillInfoList(roundInfo.Round, p2);
		for (int num = (skillInfoList?.Count ?? 0) - 1; num >= 0; num--)
		{
			ConfigDataFengShenSkillInfo configDataFengShenSkillInfo = skillInfoList.get_Item(num);
			if (configDataFengShenSkillInfo.PassiveSkills.Contains(p1) || configDataFengShenSkillInfo.Skills.Contains(p1))
			{
				return configDataFengShenSkillInfo.Level;
			}
		}
		return 0;
	}

	public static void GetAllSkillIds(bool p1, int p2, ref List<int> p3)
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return;
		}
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		p3.Clear();
		List<ConfigDataFengShenSkillInfo> skillInfoList = ConfigDataFengShenSkillInfo.GetSkillInfoList(roundInfo.Round, p2);
		for (int num = (skillInfoList?.Count ?? 0) - 1; num >= 0; num--)
		{
			ConfigDataFengShenSkillInfo configDataFengShenSkillInfo = skillInfoList.get_Item(num);
			RepeatedField<int> repeatedField = (p1 ? configDataFengShenSkillInfo.Skills : configDataFengShenSkillInfo.PassiveSkills);
			int num2 = repeatedField?.Count ?? 0;
			for (int i = 0; i < num2; i++)
			{
				if (!p3.Contains(repeatedField.get_Item(i)))
				{
					p3.Add(repeatedField.get_Item(i));
				}
			}
		}
	}

	public static int GetChiefNextRoundId(int p1)
	{
		int chiefCompleteRound = GetChiefCompleteRound(p1);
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

	public static bool CanPracticeTargetNode(int p1)
	{
		int p2;
		return GameStaticVar.gamePlayer._0024NuD(p1, out p2);
	}

	public static bool IsLearnedPracticeNode(int p1)
	{
		return GetRoundInfo()?.LearnedPracticeNodes.Contains(p1) ?? false;
	}

	public static int GetPropertyValueByType(FengShenTrainingPropertyType p1)
	{
		FengShenRoundInfo roundInfo = GetRoundInfo();
		if (roundInfo == null)
		{
			return 0;
		}
		roundInfo.TrainingInfo.Properties.TryGetValue(p1, out var value);
		return value;
	}

	public static ConfigDataSkillInfo GetSkillInfoByFaBaoId(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(p1)?.GetLevelInfo(1).SkillInfo;
	}

	private static void CheckLocalData(bool p1 = false)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		FengShenRoundInfo roundInfo = GetRoundInfo();
		ILBOperationalActivityBase iLBOperationalActivityBase = gamePlayer?._0024WZD(OperationalActivityType.OperationalActivityType_FengShen, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase != null)
		{
			int num = iLBOperationalActivityBase._0024eke();
			int num2 = roundInfo?.Round ?? 0;
			int num3 = roundInfo?.ChiefId ?? 0;
			gamePlayer._0024BAD(GameFunctionType.GameFunctionType_FengShen, 2000, out var p2);
			gamePlayer._0024BAD(GameFunctionType.GameFunctionType_FengShen, 2002, out var p3);
			gamePlayer._0024BAD(GameFunctionType.GameFunctionType_FengShen, 2001, out var p4);
			if ((num != p2 || num3 != p4 || num2 != p3) | p1)
			{
				gamePlayer._0024aAD(GameFunctionType.GameFunctionType_FengShen);
				gamePlayer._0024AAD(GameFunctionType.GameFunctionType_FengShen, 2000, num);
				gamePlayer._0024AAD(GameFunctionType.GameFunctionType_FengShen, 2002, num2);
				gamePlayer._0024AAD(GameFunctionType.GameFunctionType_FengShen, 2001, num3);
				gamePlayer._0024AAD(GameFunctionType.GameFunctionType_FengShen, 2003, 0);
			}
		}
	}
}
