using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class MajorBattleFieldPresentationResolver
{
	public static MajorBattleFieldPresentationEvaluation Resolve(int p1, MajorBattleFieldPresentationSource p2, MajorBattleFieldOperationResultInfo p3 = null, int p4 = 0, int p5 = 0, int p6 = 0)
	{
		if (!Enum.IsDefined(typeof(MajorBattleFieldPresentationSource), p2) || p4 < 0 || p6 < 0 || p1 <= 0 || p5 < 0 || (p3 != null && p3.EntryId != p1) || GameStaticVar.gamePlayer == null)
		{
			MajorBattleFieldLogUtil.LogRelease("大战场表现入口或操作数据无效：" + p1, LogType.Error);
			return new MajorBattleFieldPresentationEvaluation(p2, p1, 0, p4, 0);
		}
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = GameStaticVar.gamePlayer._0024pDe(p1);
		if (majorBattleFieldRunInfo == null)
		{
			MajorBattleFieldLogUtil.LogRelease("大战场表现缺少当前局：" + p1, LogType.Error);
			return new MajorBattleFieldPresentationEvaluation(p2, p1, 0, p4, 0);
		}
		int p7 = ((p5 > 0 && !MajorBattleFieldLocalRecord.HasVisited(p1, p5)) ? p5 : 0);
		return Collect(majorBattleFieldRunInfo, p2, p3, p4, p7, p6);
	}

	private static MajorBattleFieldPresentationEvaluation Collect(MajorBattleFieldRunInfo p1, MajorBattleFieldPresentationSource p2, MajorBattleFieldOperationResultInfo p3, int p4, int p5, int p6)
	{
		int entryId = p1.EntryId;
		int num = p3?.SupplyAfter ?? p1.Supply;
		if (num < 0)
		{
			MajorBattleFieldLogUtil.LogRelease("大战场表现输入粮草非法", LogType.Error);
			return new MajorBattleFieldPresentationEvaluation(p2, entryId, num, p4, p5);
		}
		List<ConfigDataMajorBattleFieldPresentationTriggerInfo> list = new List<ConfigDataMajorBattleFieldPresentationTriggerInfo>();
		foreach (ConfigDataMajorBattleFieldPresentationTriggerInfo value in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldPresentationTriggerInfo().Values)
		{
			if (value.EntryId == entryId && ValidateRule(value))
			{
				list.Add(value);
			}
		}
		list.Sort(CompareRules);
		MajorBattleFieldPresentationEvaluation majorBattleFieldPresentationEvaluation = new MajorBattleFieldPresentationEvaluation(p2, entryId, num, p4, p5);
		if (p3 != null)
		{
			foreach (int triggeredEventId in p3.TriggeredEventIds)
			{
				foreach (ConfigDataMajorBattleFieldPresentationTriggerInfo item in list)
				{
					if (HasEventCondition(item) && Matches(item, p1, majorBattleFieldPresentationEvaluation, triggeredEventId, p3, p6))
					{
						AddMatchedRule(majorBattleFieldPresentationEvaluation, item, p4);
					}
				}
			}
		}
		foreach (ConfigDataMajorBattleFieldPresentationTriggerInfo item2 in list)
		{
			if (!HasEventCondition(item2) && Matches(item2, p1, majorBattleFieldPresentationEvaluation, 0, p3, p6))
			{
				AddMatchedRule(majorBattleFieldPresentationEvaluation, item2, p4);
			}
		}
		return majorBattleFieldPresentationEvaluation;
	}

	private static bool ValidateRule(ConfigDataMajorBattleFieldPresentationTriggerInfo p1)
	{
		if (p1.ID <= 0 || p1.Conditions.Count == 0 || p1.PresentationIds.Count == 0)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 客户端表现规则为空或ID非法：" + p1.ID, LogType.Error);
			return false;
		}
		int num = 0;
		foreach (MajorBattleFieldPresentationConditionItem condition in p1.Conditions)
		{
			int type = (int)condition.Type;
			if (type < 1 || type > 8 || condition.P1 < 0 || (type == 1 && condition.P2 != -1 && condition.P2 <= condition.P1) || (type != 1 && type != 5 && type != 6 && condition.P2 != 0) || (type == 5 && condition.P2 < 0) || ((type == 2 || type == 7) && condition.P1 == 0) || (type == 6 && (condition.P1 < 1 || (condition.P2 != -1 && condition.P2 < condition.P1))))
			{
				MajorBattleFieldLogUtil.LogRelease("[大战场] 客户端表现条件参数非法：" + p1.ID, LogType.Error);
				return false;
			}
			if (type == 2)
			{
				num++;
			}
		}
		if (num > 1)
		{
			MajorBattleFieldLogUtil.LogRelease($"[大战场] 同条规则不能配置多个事件条件：{p1.ID}", LogType.Error);
			return false;
		}
		return true;
	}

	private static bool Matches(ConfigDataMajorBattleFieldPresentationTriggerInfo p1, MajorBattleFieldRunInfo p2, MajorBattleFieldPresentationEvaluation p3, int p4, MajorBattleFieldOperationResultInfo p5, int p6)
	{
		foreach (MajorBattleFieldPresentationConditionItem condition in p1.Conditions)
		{
			switch (condition.Type)
			{
			case MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_SupplyRange:
				if (p3.CurrentSupply < condition.P1 || (condition.P2 != -1 && p3.CurrentSupply >= condition.P2))
				{
					return false;
				}
				break;
			case MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_MapEvent:
				if (p4 != condition.P1)
				{
					return false;
				}
				break;
			case MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_CaptureGrid:
				if (!HasCapture(p5, condition.P1))
				{
					return false;
				}
				break;
			case MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_ClickMove:
				return false;
			case MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_DayChanged:
				if (p3.Source != MajorBattleFieldPresentationSource.NewRun && p3.Source != MajorBattleFieldPresentationSource.DayEnded)
				{
					return false;
				}
				if (!MatchesDayRange(p2.Day, condition.P1, condition.P2))
				{
					return false;
				}
				break;
			case MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_BeforeBattle:
				if (p3.Source != MajorBattleFieldPresentationSource.BeforeBattle || p6 != condition.P1)
				{
					return false;
				}
				break;
			case MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_MoveSucceeded:
				if (p3.Source != MajorBattleFieldPresentationSource.MoveCompleted || p3.CommanderId <= 0 || (condition.P1 != 0 && p3.CommanderId != condition.P1))
				{
					return false;
				}
				break;
			case MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_FirstArrival:
				if (p3.FirstArrivedGridId <= 0)
				{
					return false;
				}
				if (!IsGridAt(p3.FirstArrivedGridId, condition.P1, condition.P2))
				{
					return false;
				}
				break;
			default:
				return false;
			}
		}
		return true;
	}

	private static bool HasCapture(MajorBattleFieldOperationResultInfo p1, int p2)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (MajorBattleFieldGridOwnerChangeInfo gridOwnerChange in p1.GridOwnerChanges)
		{
			if (gridOwnerChange.EventId == 0 && gridOwnerChange.OldOwner != MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player && gridOwnerChange.NewOwner == MajorBattleFieldInitialOwner.MajorBattleFieldInitialOwner_Player && (p2 == 0 || GetGridKind(gridOwnerChange.GridId) == p2))
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasEventCondition(ConfigDataMajorBattleFieldPresentationTriggerInfo p1)
	{
		foreach (MajorBattleFieldPresentationConditionItem condition in p1.Conditions)
		{
			if (condition.Type == MajorBattleFieldPresentationTriggerType.MajorBattleFieldPresentationTriggerType_MapEvent)
			{
				return true;
			}
		}
		return false;
	}

	private static void AddMatchedRule(MajorBattleFieldPresentationEvaluation p1, ConfigDataMajorBattleFieldPresentationTriggerInfo p2, int p3)
	{
		foreach (int presentationId in p2.PresentationIds)
		{
			ConfigDataMajorBattleFieldPresentationInfo configDataMajorBattleFieldPresentationInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldPresentationInfo(presentationId);
			if (configDataMajorBattleFieldPresentationInfo == null)
			{
				MajorBattleFieldLogUtil.LogRelease("[大战场] 客户端表现不存在：" + presentationId, LogType.Error);
				return;
			}
			if (configDataMajorBattleFieldPresentationInfo.PresentationType == 2 && configDataMajorBattleFieldPresentationInfo.P1 == 1 && p3 <= 0)
			{
				MajorBattleFieldLogUtil.LogRelease("[大战场] 主将旁白缺少成功操作的队伍：" + p2.ID, LogType.Error);
				return;
			}
		}
		p1.AddMatchedRule(p2.ID);
	}

	private static int GetGridKind(int p1)
	{
		return (int)ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(p1).Kind;
	}

	public static bool MatchesDayRange(int p1, int p2, int p3)
	{
		if (p2 >= 1 && p1 >= p2)
		{
			if (p3 != -1)
			{
				if (p3 >= p2)
				{
					return p1 <= p3;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool IsGridAt(int p1, int p2, int p3)
	{
		ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(p1);
		if (configDataMajorBattleFieldMapGridInfo != null && configDataMajorBattleFieldMapGridInfo.X == p2)
		{
			return configDataMajorBattleFieldMapGridInfo.Y == p3;
		}
		return false;
	}

	private static int CompareRules(ConfigDataMajorBattleFieldPresentationTriggerInfo p1, ConfigDataMajorBattleFieldPresentationTriggerInfo p2)
	{
		return p1.ID.CompareTo(p2.ID);
	}
}
