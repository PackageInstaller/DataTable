using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("保龄球 击倒判断", 0)]
[Category("世界/玩法")]
[Description("保龄球 击倒判断")]
public class PlayableBowlingHitDetect : WorldEventNode
{
	private Flow m_Flow;

	private FlowOutput m_FlowOutput;

	private ValueInput<List<int>> m_EntityIds;

	private ValueInput<float> m_MinKnockDownAngle;

	private ValueInput<float> m_MinKnockDownDuration;

	private List<EntityHandle> m_Entities = new List<EntityHandle>();

	private Dictionary<int, float> m_DownTime = new Dictionary<int, float>();

	private int m_ValidCount;

	private int m_InvalidCount;

	protected override void RegisterPorts()
	{
		AddFlowInput("初始化", Init);
		AddFlowInput("每帧检测", Update);
		AddFlowInput("最终判定", Stop);
		AddFlowInput("当前Entity直接判定击倒", MarkCurrentEntityHit);
		m_FlowOutput = AddFlowOutput("判定完成");
		m_EntityIds = AddValueInput<List<int>>("EntityIds");
		m_MinKnockDownAngle = AddValueInput<float>("最小倾斜角度");
		m_MinKnockDownDuration = AddValueInput<float>("最小连续击倒持续时间");
		AddValueOutput("击倒数量", () => m_ValidCount);
		AddValueOutput("未击倒数量", () => m_InvalidCount);
	}

	private void Init(Flow flow)
	{
		m_ValidCount = 0;
		m_InvalidCount = 0;
		m_Entities.Clear();
		m_DownTime.Clear();
		ValueInput<List<int>> entityIds = m_EntityIds;
		if (entityIds != null && entityIds.value == null)
		{
			m_Entities.Add(graph.entity);
			m_DownTime.Add(graph.entity.entity.data.entityId, 0f);
			return;
		}
		foreach (int item in m_EntityIds.value)
		{
			EntityHandle entityHandle = EntityManager.GetEntity(item);
			if (entityHandle == null)
			{
				Debug.LogError($"保龄球玩法 球瓶查找失败 检查传入的 EntityId: {item}");
			}
			if (entityHandle.entity != null)
			{
				m_Entities.Add(entityHandle);
				m_DownTime.Add(item, 0f);
			}
		}
	}

	private void Update(Flow flow)
	{
		foreach (EntityHandle entity in m_Entities)
		{
			if (CheckAngles(entity))
			{
				m_DownTime.get_Item(entity.entity.data.entityId) += graph.deltaTime;
			}
		}
	}

	private void Stop(Flow flow)
	{
		m_Flow = flow;
		foreach (EntityHandle entity in m_Entities)
		{
			if (entity.entity.transform.rigidbody.velocity.magnitude < 0.1f && CheckAngles(entity))
			{
				m_ValidCount++;
			}
			else if (m_DownTime.get_Item(entity.entity.data.entityId) >= m_MinKnockDownDuration.value)
			{
				m_ValidCount++;
			}
			else
			{
				m_InvalidCount++;
			}
		}
		m_FlowOutput.Call(m_Flow);
	}

	private void MarkCurrentEntityHit(Flow flow)
	{
		m_Flow = flow;
		m_ValidCount = 1;
		m_InvalidCount = 0;
		m_FlowOutput.Call(m_Flow);
	}

	private bool CheckAngles(EntityHandle bottle)
	{
		if (Vector3.Angle(bottle.entity.transform.up, Vector3.up) > m_MinKnockDownAngle.value)
		{
			return true;
		}
		return false;
	}

	protected override void OnStop()
	{
		m_Entities.Clear();
	}
}
