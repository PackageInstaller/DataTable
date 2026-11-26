using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TraceInfoCondition : TraceInfoBase
{
	private enum TaskTraceGuideType
	{
		None,
		homeBuilding,
		entrustTask
	}

	private int m_HomeCityId;

	private TDTaskCondition m_TDTaskCondition;

	private IReadOnlyList<int> m_GuideParams;

	private IReadOnlyList<int> m_Conditions;

	public override void Init(int taskId, int nodeId, int index, TaskMapTriggerData triggerData)
	{
		base.Init(taskId, nodeId, index, triggerData);
		m_HomeCityId = TDGameTable.GetDataByDefaultInt("HOME_ID", 700);
		m_TDTaskCondition = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)triggerData.targetId);
		m_GuideParams = m_TDTaskCondition.GetGuideParams();
		if (m_GuideParams == null)
		{
			MJLog.LogError("[TaskExec][Trace] TDTaskCondition表 {0} 找不到", triggerData.targetId, ELogModule.Task);
			return;
		}
		_ = m_GuideParams.Count;
		_ = 1;
		m_Conditions = m_TDTaskCondition.GetConditions();
		if (m_Conditions == null)
		{
			MJLog.LogError("[TaskExec][Trace] TDTaskCondition表 {0} 找不到", triggerData.targetId, ELogModule.Task);
		}
		else if (m_Conditions.Count < 1)
		{
			MJLog.LogError("[TaskExec][Trace] TDTaskCondition表 {0} 的condition列配置为空 让策划检查一下task_condition和任务编辑器配置 符合预期就忽略", triggerData.targetId, ELogModule.Task);
		}
	}

	public override bool CanTrace()
	{
		if (IsWaypointTraceActive)
		{
			return base.CanTrace();
		}
		if (m_GuideParams == null || m_GuideParams.Count < 1)
		{
			return false;
		}
		if (base.CanTrace())
		{
			return m_GuideParams.get_Item(0) == 1;
		}
		return false;
	}

	public IReadOnlyList<int> GetConditions()
	{
		return m_Conditions;
	}

	protected override bool TryGetPositionInternal(bool addHeight, out Vector3 pos)
	{
		pos = default;
		bool result = false;
		if (m_GuideParams != null && m_GuideParams.Count > 0 && m_GuideParams.get_Item(0) == 1)
		{
			result = GetHomeBuildingPosByGroupId(addHeight, out pos);
		}
		pos.y += TraceInfoBase.s_HeightOffset;
		return result;
	}

	private bool GetHomeBuildingPosByGroupId(bool addHeight, out Vector3 pos)
	{
		pos = default;
		if (m_GuideParams == null || m_GuideParams.Count < 2)
		{
			return false;
		}
		if (!AzurWorld.HomeMgr.isInHome)
		{
			return TDWorldBorthposTable.QueryBorthPos(m_HomeCityId, out pos);
		}
		BaseHomeBuild maxLevelHomeBuildByGroup = AzurWorld.HomeMgr.GetMaxLevelHomeBuildByGroup(m_GuideParams.get_Item(1));
		if (maxLevelHomeBuildByGroup == null || maxLevelHomeBuildByGroup.buildEntityHandle == null)
		{
			return false;
		}
		pos = maxLevelHomeBuildByGroup.buildEntityHandle.entity.data.GetPosition();
		if (addHeight)
		{
			float num = 1.7f;
			if (maxLevelHomeBuildByGroup.buildEntityHandle.GetEntity<AliveEntity>().data.unitConfig != null)
			{
				num = maxLevelHomeBuildByGroup.buildEntityHandle.GetEntity<AliveEntity>().data.unitConfig.bloodBarPos.get_Item(2);
			}
			pos.y += num;
		}
		return true;
	}

	protected override void Clear()
	{
		base.Clear();
		m_GuideParams = null;
	}
}
