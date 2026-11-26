using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.Physics;

[Name("添加刚体", 0)]
[Category("Functions/Physics")]
[Description("")]
public class AddRigidBody : FlowNode
{
	[ExposeField]
	public bool IsKinematic;

	[ExposeField]
	public float mass = 1f;

	[ExposeField]
	public float drag;

	[ExposeField]
	public bool useGravity;

	private ValueInput<List<int>> m_EntityIds;

	private FlowOutput m_flowOutput;

	protected override void RegisterPorts()
	{
		m_EntityIds = AddValueInput<List<int>>("EntityIds");
		m_flowOutput = AddFlowOutput(" ");
		AddFlowInput(" ", (Flow flow) =>
		{
			ValueInput<List<int>> entityIds = m_EntityIds;
			if (entityIds != null && entityIds.value != null)
			{
				AddEntities(m_EntityIds.value);
				m_flowOutput.Call(flow);
			}
			else
			{
				Rigidbody rigidbody = flowGraph.entity.GetEntity<AliveEntity>().transform.rigidbody;
				if (rigidbody == null)
				{
					rigidbody = flowGraph.entity.GetEntity<AliveEntity>().transform.gameObject.AddComponent<Rigidbody>();
				}
				rigidbody.isKinematic = IsKinematic;
				rigidbody.mass = mass;
				rigidbody.drag = drag;
				rigidbody.useGravity = useGravity;
				m_flowOutput.Call(flow);
			}
		});
	}

	private void AddEntities(List<int> entityIds)
	{
		foreach (int entityId in entityIds)
		{
			Entity entity = EntityManager.GetEntity(entityId)?.entity;
			if (entity != null)
			{
				if (entity.transform.rigidbody == null)
				{
					entity.transform.gameObject.AddComponent<Rigidbody>();
				}
				entity.transform.rigidbody.isKinematic = IsKinematic;
				entity.transform.rigidbody.mass = mass;
				entity.transform.rigidbody.drag = drag;
				entity.transform.rigidbody.useGravity = useGravity;
			}
		}
	}
}
