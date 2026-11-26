using System;
using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class WorldAreaCreationConditionComponent : AzurUnitComponent
{
	private IReadOnlyList<IReadOnlyList<int>> m_AppearCondParamList;

	private IReadOnlyList<IReadOnlyList<int>> m_DisappearCondParamList;

	private bool m_HasAppearCond;

	private bool m_HasDisappearCond;

	private bool m_CanCreate = true;

	private Action<bool> m_CanCreateChangedCb;

	public bool CanCreate => m_CanCreate;

	public bool HaveTimeCondition { get; private set; }

	private WorldAreaUnit TargetUnit => m_Target as WorldAreaUnit;

	protected override void OnCreate()
	{
		InitAppearCond();
		RefreshCreateState(notify: false);
	}

	protected override void OnDispose()
	{
		UnregisterAllEvents();
		HaveTimeCondition = false;
		m_AppearCondParamList = null;
		m_DisappearCondParamList = null;
		m_HasAppearCond = false;
		m_HasDisappearCond = false;
		m_CanCreate = true;
		m_CanCreateChangedCb = null;
	}

	public void InitCanCreateChangedCallback(Action<bool> canCreateChangedCb, bool invokeImmediately = true)
	{
		m_CanCreateChangedCb = canCreateChangedCb;
		if (invokeImmediately)
		{
			m_CanCreateChangedCb?.Invoke(m_CanCreate);
		}
	}

	private void InitAppearCond()
	{
		m_AppearCondParamList = null;
		m_DisappearCondParamList = null;
		m_HasAppearCond = false;
		m_HasDisappearCond = false;
		if (TargetUnit == null || TargetUnit.Dynamic)
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(TargetUnit.GetWorldMapQueryId(), AzurWorld.Instance.CurWorldId);
		if (!(data == null))
		{
			m_AppearCondParamList = data.AppearCondList;
			m_HasAppearCond = m_AppearCondParamList != null && m_AppearCondParamList.Count > 0;
			m_DisappearCondParamList = data.DisappearCondList;
			m_HasDisappearCond = m_DisappearCondParamList != null && m_DisappearCondParamList.Count > 0;
			if (m_HasAppearCond)
			{
				List<int> conditionIds = ConditionHelper.GetConditionIds(m_AppearCondParamList);
				RegisterEvents(conditionIds);
				ConditionHelper.ReleaseConditionIds(conditionIds);
			}
			if (m_HasDisappearCond)
			{
				List<int> conditionIds2 = ConditionHelper.GetConditionIds(m_DisappearCondParamList);
				RegisterEvents(conditionIds2);
				ConditionHelper.ReleaseConditionIds(conditionIds2);
			}
		}
	}

	private void RegisterEvents(List<int> conditionIds)
	{
		if (conditionIds.Contains(2007) || conditionIds.Contains(12045))
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		}
		if (conditionIds.Contains(12045))
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
		}
		if (conditionIds.Contains(2010))
		{
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTimeHourChange, OnGameTimeChange);
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTimeHourChange, OnGameTimeChange);
			HaveTimeCondition = true;
		}
	}

	private void UnregisterAllEvents()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTimeHourChange, OnGameTimeChange);
	}

	private void RefreshCreateState(bool notify = true)
	{
		bool flag = IsCanCreateCond();
		if (m_CanCreate != flag)
		{
			m_CanCreate = flag;
			if (notify)
			{
				m_CanCreateChangedCb?.Invoke(m_CanCreate);
			}
		}
	}

	private bool IsCanCreateCond()
	{
		if (!m_HasAppearCond && !m_HasDisappearCond)
		{
			return true;
		}
		bool flag = ConditionHelper.CheckAllConditions(m_AppearCondParamList, out var failedIds);
		bool flag2 = ConditionHelper.CheckAllConditions(m_DisappearCondParamList, out failedIds, defaultValue: false);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	private void OnTaskDataChanged(ETaskEvent id, VarList args)
	{
		RefreshCreateState();
	}

	private void OnGameTimeChange(EWorldEvent id, VarList args)
	{
		RefreshCreateState();
	}
}
