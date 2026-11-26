using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("获取怪物组内的怪物", 0)]
[Category("世界/通用/怪物组")]
[Description("获取怪物组内怪物的实体ID。Index口径为怪物Index(0~怪物总数-1，含暗雷和补怪，不是明雷槽位Index)。勾选等待加载后，怪物实体未全部创建完成会先挂起等待，完成后再触发Change Over；等待超时或全部获取失败只触发Change Error")]
public class GetGroupEnemy : WorldUpdatableFlowNode
{
	private const float WAIT_LOAD_TIMEOUT_SECONDS = 60f;

	private FlowOutput m_changOver;

	private FlowOutput m_changError;

	private ValueInput<EnemyGroupUnit> m_enemyGroup;

	private ValueInput<List<int>> m_inputIndex;

	private ValueInput<int> m_randomCount;

	private readonly List<int> m_entityIds = new List<int>();

	private readonly List<int> m_indexList = new List<int>();

	private bool m_IsWaiting;

	private float m_WaitPassTime;

	private Flow m_WaitingFlow;

	private EnemyGroupUnit m_WaitingGroup;

	[GatherPortsCallback]
	[InspectorName("非随机选取状态")]
	public bool inputIndex;

	[InspectorName("等待怪物加载完成")]
	public bool waitForLoaded;

	protected override void RegisterPorts()
	{
		m_enemyGroup = AddValueInput<EnemyGroupUnit>("Enemy Group");
		if (inputIndex)
		{
			m_inputIndex = AddValueInput<List<int>>("Enemy Index List");
		}
		else
		{
			m_randomCount = AddValueInput<int>("Enemy Random Count");
		}
		m_changOver = AddFlowOutput("Change Over");
		m_changError = AddFlowOutput("Change Error");
		AddFlowInput("Set Change", ChangeEnemy);
		AddValueOutput("Entity Ids", OnEntityIdsOutput);
	}

	private void ChangeEnemy(Flow flow)
	{
		if (m_IsWaiting)
		{
			StopWait();
		}
		m_entityIds.Clear();
		m_indexList.Clear();
		if (m_enemyGroup == null || !m_enemyGroup.isConnected)
		{
			m_changError.Call(flow);
			return;
		}
		EnemyGroupUnit value = m_enemyGroup.value;
		if (value == null)
		{
			m_changError.Call(flow);
		}
		else if (waitForLoaded && !value.IsAllEnemyEntityCreated())
		{
			StartWait(flow, value);
		}
		else
		{
			ExecuteCollect(flow, value);
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_IsWaiting)
		{
			StopUpdateRunning();
			return;
		}
		m_WaitPassTime += deltaTime;
		if (m_WaitingGroup.IsAllEnemyEntityCreated())
		{
			Flow waitingFlow = m_WaitingFlow;
			EnemyGroupUnit waitingGroup = m_WaitingGroup;
			StopWait();
			ExecuteCollect(waitingFlow, waitingGroup);
		}
		else if (m_WaitPassTime >= 60f)
		{
			Flow waitingFlow2 = m_WaitingFlow;
			_ = m_WaitingGroup;
			StopWait();
			m_changError.Call(waitingFlow2);
		}
	}

	protected override void OnStop()
	{
		if (m_IsWaiting)
		{
			StopWait();
		}
		m_entityIds.Clear();
		m_indexList.Clear();
	}

	private void ExecuteCollect(Flow flow, EnemyGroupUnit group)
	{
		if (!(inputIndex ? CopyInputIndex(flow, group) : RandomSelectIndex(flow, group)))
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < m_indexList.Count; i++)
		{
			int enemyIndex = m_indexList.get_Item(i);
			int entityIDByEnemyIndex = group.GetEntityIDByEnemyIndex(enemyIndex);
			if (entityIDByEnemyIndex <= 0)
			{
				flag = true;
			}
			else if (EntityManager.GetAliveEntity(entityIDByEnemyIndex) == null)
			{
				flag = true;
			}
			else
			{
				m_entityIds.Add(entityIDByEnemyIndex);
			}
		}
		if (m_entityIds.Count == 0)
		{
			m_changError.Call(flow);
			return;
		}
		m_changOver.Call(flow);
		if (flag)
		{
			m_changError.Call(flow);
		}
	}

	public List<int> OnEntityIdsOutput()
	{
		return m_entityIds;
	}

	private bool CopyInputIndex(Flow flow, EnemyGroupUnit group)
	{
		if (m_inputIndex == null)
		{
			m_changError.Call(flow);
			return false;
		}
		List<int> value = m_inputIndex.value;
		if (value == null)
		{
			m_changError.Call(flow);
			return false;
		}
		m_indexList.Clear();
		for (int i = 0; i < value.Count; i++)
		{
			int num = value.get_Item(i);
			if (num < 0 || num >= group.MaxEnemyCount)
			{
				m_changError.Call(flow);
				return false;
			}
			if (!m_indexList.Contains(num))
			{
				m_indexList.Add(num);
			}
		}
		return true;
	}

	private bool RandomSelectIndex(Flow flow, EnemyGroupUnit group)
	{
		if (m_randomCount == null)
		{
			m_changError.Call(flow);
			return false;
		}
		int value = m_randomCount.value;
		if (value <= 0)
		{
			m_changError.Call(flow);
			return false;
		}
		int maxEnemyCount = group.MaxEnemyCount;
		if (value > maxEnemyCount)
		{
			m_changError.Call(flow);
			return false;
		}
		m_indexList.Clear();
		if (value == maxEnemyCount)
		{
			for (int i = 0; i < maxEnemyCount; i++)
			{
				m_indexList.Add(i);
			}
			return true;
		}
		while (m_indexList.Count < value)
		{
			int item = Random.Range(0, maxEnemyCount);
			if (!m_indexList.Contains(item))
			{
				m_indexList.Add(item);
			}
		}
		return true;
	}

	private void StartWait(Flow flow, EnemyGroupUnit group)
	{
		m_IsWaiting = true;
		m_WaitingFlow = flow;
		m_WaitingGroup = group;
		m_WaitPassTime = 0f;
		StartUpdateRunning();
	}

	private void StopWait()
	{
		if (m_IsWaiting)
		{
			m_IsWaiting = false;
			m_WaitingFlow = default;
			m_WaitingGroup = null;
			m_WaitPassTime = 0f;
			StopUpdateRunning();
		}
	}
}
