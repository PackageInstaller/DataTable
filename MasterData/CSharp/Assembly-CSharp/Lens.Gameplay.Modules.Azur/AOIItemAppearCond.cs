using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItemAppearCond : IClass
{
	private AOIItemBase m_ItemBase;

	protected IReadOnlyList<IReadOnlyList<int>> m_AppearCondParamList;

	protected IReadOnlyList<IReadOnlyList<int>> m_DisappearCondParamList;

	protected bool m_HasAppearCond;

	protected bool m_HasDisappearCond;

	protected bool m_CreatedByTime;

	protected HashSet<EAOIItemBlockState> m_BlockStateGroup = new HashSet<EAOIItemBlockState>();

	private WorldInstanceCreationData m_UserData;

	private int m_CondId;

	private bool m_IsCreateCond;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Init(AOIItemBase itemBase)
	{
		m_ItemBase = itemBase;
		m_UserData = itemBase.GetUserData();
		InitAppearCond();
	}

	public void OnReset()
	{
		UnregisterTaskConditionEvents();
		m_BlockStateGroup.Clear();
		m_AppearCondParamList = null;
		m_DisappearCondParamList = null;
		OnClearAllCondition();
	}

	protected virtual void InitAppearCond()
	{
		m_AppearCondParamList = null;
		m_DisappearCondParamList = null;
		m_HasAppearCond = false;
		m_HasDisappearCond = false;
		if (m_UserData.dynamic)
		{
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(m_UserData.guid, AzurWorld.Instance.CurWorldId);
		if (null != data)
		{
			m_AppearCondParamList = data.AppearCondList;
			m_HasAppearCond = m_AppearCondParamList.Count > 0;
			m_DisappearCondParamList = data.DisappearCondList;
			m_HasDisappearCond = m_DisappearCondParamList.Count > 0;
		}
		if (m_HasAppearCond)
		{
			List<int> conditionIds = ConditionHelper.GetConditionIds(m_AppearCondParamList);
			if (conditionIds.Contains(2007) || conditionIds.Contains(12045))
			{
				RegisterTaskConditionEvents(conditionIds);
			}
			ConditionHelper.ReleaseConditionIds(conditionIds);
		}
		if (m_HasDisappearCond)
		{
			List<int> conditionIds2 = ConditionHelper.GetConditionIds(m_DisappearCondParamList);
			if (conditionIds2.Contains(2007) || conditionIds2.Contains(12045))
			{
				RegisterTaskConditionEvents(conditionIds2);
			}
			ConditionHelper.ReleaseConditionIds(conditionIds2);
		}
		OnResetConditionList();
	}

	private void RegisterTaskConditionEvents(List<int> conditionIds)
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		if (conditionIds.Contains(12045))
		{
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
			AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
		}
	}

	private void UnregisterTaskConditionEvents()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.NoneJourneyTaskRefresh, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskAllExecuteOver, OnTaskDataChanged);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskNodeExecuteOver, OnTaskDataChanged);
	}

	private void OnResetConditionList()
	{
		OnClearAllCondition();
		m_IsCreateCond = false;
		if (m_HasAppearCond)
		{
			foreach (IReadOnlyList<int> appearCondParam in m_AppearCondParamList)
			{
				if (!AzurWorld.ConditionMgr.CheckCond(appearCondParam.ToList()))
				{
					m_CondId = AzurWorld.ConditionMgr.CreateCond(appearCondParam.ToList(), OnEventConditionChanged);
					m_IsCreateCond = true;
					break;
				}
			}
		}
		if (!m_HasDisappearCond || m_CondId > 0)
		{
			return;
		}
		foreach (IReadOnlyList<int> disappearCondParam in m_DisappearCondParamList)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(disappearCondParam.ToList()))
			{
				m_CondId = AzurWorld.ConditionMgr.CreateCond(disappearCondParam.ToList(), OnEventConditionChanged);
				m_IsCreateCond = false;
				break;
			}
		}
	}

	public void OnGameTimeChange()
	{
		if (!m_HasAppearCond && !m_HasDisappearCond)
		{
			return;
		}
		bool flag = m_ItemBase.IsAppearCondFit();
		if (AOIHelper.IsItemShouldCreateByLevel(m_ItemBase))
		{
			if (flag)
			{
				m_BlockStateGroup.Remove(EAOIItemBlockState.Time);
				m_CreatedByTime = true;
				m_ItemBase.ShowItemByBusiness(show: true, EAOIItemBusinessShowReason.Time, EAOIOutOfRangeReason.None);
			}
			else
			{
				m_BlockStateGroup.Add(EAOIItemBlockState.Time);
				m_ItemBase.ShowItemByBusiness(show: false, EAOIItemBusinessShowReason.Time, EAOIOutOfRangeReason.DirectRemove);
			}
		}
	}

	private void OnTaskDataChanged(ETaskEvent id, VarList args)
	{
		if (!m_HasAppearCond && !m_HasDisappearCond)
		{
			return;
		}
		bool flag = IsCanCreateCond();
		if (AOIHelper.IsItemShouldCreateByLevel(m_ItemBase))
		{
			if (flag)
			{
				m_BlockStateGroup.Remove(EAOIItemBlockState.Condition);
				m_ItemBase.ShowItemByBusiness(show: true, EAOIItemBusinessShowReason.Task, EAOIOutOfRangeReason.None);
			}
			else
			{
				m_BlockStateGroup.Add(EAOIItemBlockState.Condition);
				m_ItemBase.ShowItemByBusiness(show: false, EAOIItemBusinessShowReason.Task, EAOIOutOfRangeReason.DirectRemove);
			}
		}
	}

	private void OnEventConditionChanged(int conditionId)
	{
		if (m_IsCreateCond)
		{
			if (ConditionHelper.CheckConditions(m_AppearCondParamList))
			{
				OnResetConditionList();
				if (m_CondId > 0 && AOIHelper.IsItemShouldCreateByLevel(m_ItemBase))
				{
					m_BlockStateGroup.Add(EAOIItemBlockState.Condition);
				}
			}
			else
			{
				OnResetConditionList();
			}
		}
		else if (!ConditionHelper.CheckConditions(m_DisappearCondParamList))
		{
			OnResetConditionList();
		}
		else
		{
			OnClearAllCondition();
			if (AOIHelper.IsItemShouldCreateByLevel(m_ItemBase))
			{
				m_BlockStateGroup.Add(EAOIItemBlockState.Condition);
			}
		}
	}

	public bool IsCanCreateCond()
	{
		if (!m_HasAppearCond && !m_HasDisappearCond)
		{
			return true;
		}
		bool flag = ConditionHelper.CheckAllConditions(m_AppearCondParamList, out var failedIds);
		bool flag2 = ConditionHelper.CheckAllConditions(m_DisappearCondParamList, out var _, defaultValue: false);
		bool flag3 = flag && !flag2;
		if (flag3)
		{
			m_BlockStateGroup.Remove(EAOIItemBlockState.Time);
			m_BlockStateGroup.Remove(EAOIItemBlockState.Condition);
		}
		else if (failedIds != null)
		{
			foreach (int item in failedIds)
			{
				if (item == 2010)
				{
					m_BlockStateGroup.Add(EAOIItemBlockState.Time);
				}
				else
				{
					m_BlockStateGroup.Add(EAOIItemBlockState.Condition);
				}
			}
		}
		return flag3;
	}

	private void OnClearAllCondition()
	{
		if (m_CondId > 0)
		{
			AzurWorld.ConditionMgr.Free(m_CondId);
			m_CondId = 0;
		}
	}
}
