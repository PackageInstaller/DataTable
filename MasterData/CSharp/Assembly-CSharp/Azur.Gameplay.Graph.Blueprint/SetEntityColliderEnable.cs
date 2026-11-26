using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("根据名称开关单位碰撞", 0)]
[Category("世界/通用/entity")]
[Description("开关目标Entity的碰撞")]
public class SetEntityColliderEnable : WorldFlowNode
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
		if (value == null)
		{
			m_flowOutput?.Call(flow);
			return;
		}
		if (!(value.entity is AliveEntity { model: var model }))
		{
			m_flowOutput?.Call(flow);
			return;
		}
		if (model != null && colliderName.Count > 0)
		{
			foreach (string item in colliderName)
			{
				Transform transform = model.GetTransform(item);
				if (transform != null)
				{
					transform.gameObject.SetActive(active);
				}
			}
		}
		m_flowOutput?.Call(flow);
	}
}
