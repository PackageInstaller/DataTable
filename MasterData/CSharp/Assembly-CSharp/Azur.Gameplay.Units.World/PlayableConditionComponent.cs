using System;
using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class PlayableConditionComponent : AzurUnitComponent
{
	protected IReadOnlyList<IReadOnlyList<int>> m_AppearCondParamList;

	protected IReadOnlyList<IReadOnlyList<int>> m_DisappearCondParamList;

	protected bool m_HasAppearCond;

	protected bool m_HasDisappearCond;

	protected bool m_CanAppear;

	private bool m_IsAppearStateInitialized;

	protected Action m_CanShowCb;

	protected Action m_NeedHideCb;

	public bool HaveTimeCondition { get; protected set; }

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		UnregisterAllEvents();
		HaveTimeCondition = false;
		m_AppearCondParamList = null;
		m_DisappearCondParamList = null;
		m_HasAppearCond = false;
		m_HasDisappearCond = false;
		m_CanAppear = false;
		m_IsAppearStateInitialized = false;
		m_CanShowCb = null;
		m_NeedHideCb = null;
	}

	public virtual void OnEntityCreated()
	{
	}

	public virtual void OnEntityDestroyed()
	{
	}

	protected virtual void RefreshAppearState()
	{
		bool flag = IsCanCreateCond();
		if (!m_IsAppearStateInitialized || flag != m_CanAppear)
		{
			m_CanAppear = flag;
			if (m_CanAppear)
			{
				m_CanShowCb?.Invoke();
			}
			else
			{
				m_NeedHideCb?.Invoke();
			}
		}
	}

	public void InitCallback(Action canShowCb, Action needHideCb)
	{
		m_CanShowCb = (Action)Delegate.Remove(m_CanShowCb, canShowCb);
		m_CanShowCb = (Action)Delegate.Combine(m_CanShowCb, canShowCb);
		m_NeedHideCb = (Action)Delegate.Remove(m_NeedHideCb, needHideCb);
		m_NeedHideCb = (Action)Delegate.Combine(m_NeedHideCb, needHideCb);
	}

	public void RemoveCallback(Action canShowCb, Action needHideCb)
	{
		m_CanShowCb = (Action)Delegate.Remove(m_CanShowCb, canShowCb);
		m_NeedHideCb = (Action)Delegate.Remove(m_NeedHideCb, needHideCb);
	}

	public bool TryGetCurrentAppearState(out bool canAppear)
	{
		canAppear = m_CanAppear;
		return m_IsAppearStateInitialized;
	}

	public void InitAppearCond(IReadOnlyList<IReadOnlyList<int>> appearCond, IReadOnlyList<IReadOnlyList<int>> disappearCond)
	{
		m_AppearCondParamList = appearCond;
		m_DisappearCondParamList = disappearCond;
		m_HasAppearCond = m_AppearCondParamList != null && m_AppearCondParamList.Count > 0;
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
		RefreshAppearState();
		m_IsAppearStateInitialized = true;
	}

	private void RegisterEvents(List<int> conditionIds)
	{
		if (conditionIds.Contains(2007) || conditionIds.Contains(12045))
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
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
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTimeHourChange, OnGameTimeChange);
	}

	private bool IsCanCreateCond()
	{
		if (!m_HasAppearCond && !m_HasDisappearCond)
		{
			return true;
		}
		bool flag = ConditionHelper.CheckAllConditions(m_AppearCondParamList, out var _);
		bool flag2 = ConditionHelper.CheckAllConditions(m_DisappearCondParamList, out var _, defaultValue: false);
		if (flag)
		{
			return !flag2;
		}
		return false;
	}

	private void OnTaskDataChanged(ETaskEvent id, VarList args)
	{
		RefreshAppearState();
	}

	private void OnGameTimeChange(EWorldEvent id, VarList args)
	{
		RefreshAppearState();
	}
}
