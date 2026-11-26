using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("当Entity进入Trigger(带输出碰撞名)", 0)]
[Category("世界/通用/entity")]
[Description("当Entity进入某个名称对应上的Trigger时")]
public class OnEntityEnterBoxNameTrigger : WorldEventNode
{
	private FlowOutput m_out;

	private EntityHandle triggeredEntity;

	[Name("产生的事件数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public int m_eventCount = 1;

	public ValueInput<string> colliderName;

	[Name("进入的名字输出", 0)]
	public string triggerName;

	[Name("只有产生事件的对象为此类型 才会触发", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public EEntityType entityType;

	protected override void RegisterPorts()
	{
		m_out = AddFlowOutput("EnterColider");
		colliderName = AddValueInput<string>("Include Name");
		AddValueOutput("Entity", () => triggeredEntity);
		AddValueOutput("Trigger Name", () => triggerName);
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
		if (!string.IsNullOrEmpty(text) && text.Contains(colliderName.value))
		{
			triggerName = text;
			if (entityFromCollider.entityHandle != null && entityFromCollider.entityHandle.entity.data != null && entityType == entityFromCollider.entityHandle.entity.data.entityType)
			{
				triggeredEntity = entityFromCollider.entityHandle;
				m_out.Call(default);
			}
		}
	}
}
