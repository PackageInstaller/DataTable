using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("开关单位碰撞", 0)]
[Category("WorldNodes/Functions")]
[Description("开关目标Entity的碰撞")]
public class SetEntityColliderActive : FlowNode
{
	private EntityInput<EntityHandle> inputEntity;

	public bool active;

	public List<string> colliderName = new List<string>();

	private FlowInput m_flowInput;

	private FlowOutput m_flowOutput;

	protected override void RegisterPorts()
	{
		m_flowOutput = AddFlowOutput(" ");
		inputEntity = AddEntityInput<EntityHandle>("Entity");
		m_flowInput = AddFlowInput(" ", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		EntityHandle value = inputEntity.value;
		if (value == null)
		{
			value = graph.entity;
		}
		if (!(value.entity is AliveEntity aliveEntity))
		{
			m_flowOutput?.Call(flow);
			return;
		}
		if (aliveEntity.model is ICollider collider)
		{
			if (colliderName.Count > 0)
			{
				foreach (string item in colliderName)
				{
					Collider collider2 = collider.GetCollider(item);
					if (collider2 != null)
					{
						collider2.enabled = active;
					}
				}
			}
			else
			{
				collider.GetAllCollider((Collider collider3) =>
				{
					collider3.enabled = active;
				});
			}
		}
		m_flowOutput?.Call(flow);
	}

	public override void OnGraphStarted()
	{
		base.OnGraphStarted();
	}
}
