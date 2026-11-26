using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;

namespace Lens.Gameplay.UI;

public class JourneyData
{
	private readonly List<int> cachedTargetIds;

	public List<int> sortTargetIds;

	public int journeyTaskId { get; private set; }

	public JourneyTaskState state { get; private set; }

	public JourneyTaskType type { get; private set; }

	public bool isUnlock { get; private set; }

	public int curCompleteNum { get; private set; }

	public int needCompleteNum { get; private set; }

	public int curProgressNum { get; private set; }

	public bool isNecessary { get; private set; }

	public bool isRecommand { get; private set; }

	public JourneyData(int _journeyTaskId, bool _isNecessary, bool _isRecommand)
	{
		journeyTaskId = _journeyTaskId;
		isNecessary = _isNecessary;
		isRecommand = _isRecommand;
		isUnlock = false;
		TDJourneyTask data = TDBaseTable<TDJourneyTaskTable, TDJourneyTask, int>.GetData(journeyTaskId);
		cachedTargetIds = new List<int>(data.param);
		sortTargetIds = new List<int>(cachedTargetIds.Count);
		type = (JourneyTaskType)data.taskType;
		if (type == JourneyTaskType.Parallel)
		{
			needCompleteNum = ((data.needCompleteNum == 0) ? cachedTargetIds.Count : data.needCompleteNum);
			if (needCompleteNum > cachedTargetIds.Count)
			{
				MJLog.LogError("journey_task的id {0}是并列任务 但needCompleteNum的数量大于param  请策划检查一下配置", journeyTaskId, ELogModule.Journey);
			}
		}
		else if (type == JourneyTaskType.Linear)
		{
			curCompleteNum = 0;
		}
		List<int> list = cachedTargetIds;
		for (int i = 0; i < list.Count; i++)
		{
			if (TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetInstance().HasKey(list.get_Item(i)))
			{
				TDBaseTable<TDJourneyTaskTargetTable, TDJourneyTaskTarget, int>.GetData(list.get_Item(i));
			}
			else
			{
				MJLog.LogError("journey_task的id {0}下配置 param参数 里的{1} 不是journey_task_target里的id 请策划检查一下", journeyTaskId, list.get_Item(i), ELogModule.Journey);
			}
		}
	}

	public void UpdateJourneyData(Dictionary<int, JourneyDataTarget> journeyDataTargets, int status, bool _isUnlock)
	{
		try
		{
			UpdateJourneyDataInternal(journeyDataTargets, status, _isUnlock);
		}
		catch (Exception ex)
		{
			LogJourneyDataError(ex.ToString(), status, _isUnlock);
			throw;
		}
	}

	private void UpdateJourneyDataInternal(Dictionary<int, JourneyDataTarget> journeyDataTargets, int status, bool _isUnlock)
	{
		curProgressNum = 0;
		curCompleteNum = 0;
		isUnlock = _isUnlock;
		sortTargetIds.Clear();
		List<int> list = cachedTargetIds;
		for (int i = 0; i < list.Count; i++)
		{
			if (journeyDataTargets.ContainsKey(list.get_Item(i)))
			{
				if (journeyDataTargets.get_Item(list.get_Item(i)).serverJourneyTargetState == JourneyTargetState.COMPLETE)
				{
					if (type == JourneyTaskType.Parallel)
					{
						curProgressNum++;
					}
					else if (type == JourneyTaskType.Linear)
					{
						curCompleteNum++;
					}
				}
				sortTargetIds.Add(list.get_Item(i));
			}
			else
			{
				MJLog.LogError("[Journey] Missing target: taskId={0}, targetId={1}", journeyTaskId, list.get_Item(i), ELogModule.Journey);
				LogJourneyDataError("Missing target", status, _isUnlock);
			}
		}
		if (sortTargetIds.Count == 0)
		{
			LogJourneyDataError("Empty targets", status, _isUnlock);
		}
		else if (type == JourneyTaskType.Parallel)
		{
			curProgressNum = ((curProgressNum > needCompleteNum) ? needCompleteNum : curProgressNum);
			state = JourneyTaskState.EXECUTING;
			switch (status)
			{
			case 2:
				state = JourneyTaskState.GAINED;
				break;
			case 1:
				state = JourneyTaskState.CANREWARD;
				break;
			}
			sortTargetIds.Sort((int targetIdA, int targetIdB) =>
			{
				JourneyTargetState serverJourneyTargetState = journeyDataTargets.get_Item(targetIdA).serverJourneyTargetState;
				JourneyTargetState serverJourneyTargetState2 = journeyDataTargets.get_Item(targetIdB).serverJourneyTargetState;
				bool isTrace = journeyDataTargets.get_Item(targetIdA).isTrace;
				bool isTrace2 = journeyDataTargets.get_Item(targetIdB).isTrace;
				int num = ((serverJourneyTargetState != JourneyTargetState.CANREWARD) ? (((serverJourneyTargetState == JourneyTargetState.PROGRESS) | isTrace) ? 1 : 2) : 0);
				int num2 = ((serverJourneyTargetState2 != JourneyTargetState.CANREWARD) ? (((serverJourneyTargetState2 == JourneyTargetState.PROGRESS) | isTrace2) ? 1 : 2) : 0);
				return (num != num2) ? num.CompareTo(num2) : targetIdA.CompareTo(targetIdB);
			});
		}
		else if (type == JourneyTaskType.Linear)
		{
			switch (journeyDataTargets.get_Item(GetCurTargetId()).serverJourneyTargetState)
			{
			case JourneyTargetState.PROGRESS:
				state = JourneyTaskState.EXECUTING;
				break;
			case JourneyTargetState.CANREWARD:
				state = JourneyTaskState.CANREWARD;
				break;
			case JourneyTargetState.COMPLETE:
				state = JourneyTaskState.GAINED;
				break;
			}
		}
	}

	private void LogJourneyDataError(string reason, int status, bool unlocked)
	{
		MJLog.LogError("[Journey] Task update error: taskId={0}, taskType={1}, serverStatus={2}", journeyTaskId, type, status, ELogModule.Journey);
		MJLog.LogError("[Journey] Task context: taskId={0}, unlocked={1}, localState={2}", journeyTaskId, unlocked, state, ELogModule.Journey);
		MJLog.LogError("[Journey] Task targets: taskId={0}, configured=[{1}], matched=[{2}]", journeyTaskId, string.Join(",", cachedTargetIds), string.Join(",", sortTargetIds), ELogModule.Journey);
		MJLog.LogError("[Journey] Task failure: taskId={0}, reason={1}", journeyTaskId, reason, ELogModule.Journey);
	}

	public int GetCurTargetId()
	{
		if (sortTargetIds.Count == 0)
		{
			return 0;
		}
		if (type == JourneyTaskType.Parallel)
		{
			return sortTargetIds.get_Item(0);
		}
		int index = curCompleteNum;
		if (curCompleteNum >= sortTargetIds.Count)
		{
			index = sortTargetIds.Count - 1;
		}
		return sortTargetIds.get_Item(index);
	}

	public void Dispose()
	{
		journeyTaskId = 0;
		curProgressNum = 0;
		curCompleteNum = 0;
		state = JourneyTaskState.EXECUTING;
		if (sortTargetIds != null)
		{
			sortTargetIds.Clear();
		}
	}
}
