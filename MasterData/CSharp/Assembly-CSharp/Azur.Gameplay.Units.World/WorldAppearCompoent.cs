using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Units.World;

public class WorldAppearCompoent : AzurUnitComponent
{
	protected IReadOnlyList<IReadOnlyList<int>> m_AppearCondParamList;

	protected IReadOnlyList<IReadOnlyList<int>> m_DisappearCondParamList;

	protected bool m_HasAppearCond;

	protected bool m_HasDisappearCond;

	protected bool m_CanAppear;

	protected HashSet<EAOIItemBlockState> m_BlockStateGroup = new HashSet<EAOIItemBlockState>();

	public WorldUnit TargetUnit => m_Target as WorldUnit;

	public EntityHandle TargetEntity => TargetUnit?.GetInstance<WorldEntity>()?.BindHandle;

	public bool HaveTimeCondition { get; protected set; }

	public bool IsRandomBorn { get; protected set; }

	protected override void OnCreate()
	{
		InitAppearCond();
	}

	protected override void OnDispose()
	{
		UnregisterAllEvents();
		HaveTimeCondition = false;
		IsRandomBorn = false;
		m_AppearCondParamList = null;
		m_DisappearCondParamList = null;
		m_HasAppearCond = false;
		m_HasDisappearCond = false;
	}

	public virtual void OnEntityCreated()
	{
	}

	public virtual void OnEntityDestroyed()
	{
	}

	protected virtual void RefreshAppearState()
	{
		m_CanAppear = IsCanCreateCond();
	}

	private void InitAppearCond()
	{
		m_AppearCondParamList = null;
		m_DisappearCondParamList = null;
		m_HasAppearCond = false;
		m_HasDisappearCond = false;
		if (TargetUnit.Dynamic)
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(TargetUnit.WorldMapId, AzurWorld.Instance.CurWorldId);
		if (null != data)
		{
			m_AppearCondParamList = data.AppearCondList;
			m_HasAppearCond = m_AppearCondParamList.Count > 0;
			m_DisappearCondParamList = data.DisappearCondList;
			m_HasDisappearCond = m_DisappearCondParamList.Count > 0;
			if (data.GetCommonTagList.Contains(9999))
			{
				IsRandomBorn = true;
			}
		}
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
