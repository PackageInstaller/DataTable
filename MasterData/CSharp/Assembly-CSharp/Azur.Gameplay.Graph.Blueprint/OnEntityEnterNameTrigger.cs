using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("当Entity进入Trigger(带名称处理)", 0)]
[Category("世界/通用/entity")]
[Description("当Entity进入某个名称对应上的Trigger时")]
public class OnEntityEnterNameTrigger : WorldEventNode
{
	private List<FlowOutput> m_outLists = new List<FlowOutput>(8);

	private EntityHandle triggeredEntity;

	[Name("产生的事件数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public int m_eventCount = 1;

	[Name("进入某个模块的名字", 0)]
	public List<string> colliderName = new List<string>();

	[Name("只有产生事件的对象为此类型 才会触发", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public EEntityType entityType;

	protected override void RegisterPorts()
	{
		m_outLists.Clear();
		m_eventCount = ((colliderName.Count < m_eventCount) ? colliderName.Count : m_eventCount);
		for (int i = 0; i < m_eventCount; i++)
		{
			m_outLists.Add(AddFlowOutput($"Out Event Name {colliderName.get_Item(i)}"));
		}
		AddValueOutput("Entity", () => triggeredEntity);
	}

	protected override void OnStop()
	{
		if (graph.entity.GetEntity<AliveEntity>().model is ICollider collider)
		{
			collider.RemoveTriggerEnterHandler(null, OnTriggerCollider);
		}
	}

	protected override void OnStart()
	{
		if (graph.entity.GetEntity<AliveEntity>().model is ICollider collider)
		{
			collider.AddTriggerEnterHandler(null, OnTriggerCollider);
		}
	}

	private void OnTriggerCollider(Collider collider)
	{
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collider);
		string text = collider.name;
		if (!string.IsNullOrEmpty(text) && colliderName.Count > 0 && m_outLists.Count > 0)
		{
			int num = colliderName.IndexOf(text);
			if (num >= 0 && num < m_outLists.Count && entityFromCollider.entityHandle != null && entityFromCollider.entityHandle.entity.data != null && entityType == entityFromCollider.entityHandle.entity.data.entityType)
			{
				triggeredEntity = entityFromCollider.entityHandle;
				m_outLists.get_Item(num).Call(default);
			}
		}
	}
}
