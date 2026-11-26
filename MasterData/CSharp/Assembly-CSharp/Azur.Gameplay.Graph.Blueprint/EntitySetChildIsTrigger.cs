using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[HasRefreshButton]
[Color("00EAFF")]
[Name("设置Entity子节点isTrigger", 0)]
[Category("世界/通用/entity")]
[Description("从特定entity按名称获取某个子节点,并且设置其isTrigger")]
public class EntitySetChildIsTrigger : WorldFlowNode
{
	private FlowOutput m_Success;

	private FlowOutput m_Failure;

	private ValueInput<string> m_ObjectName;

	private EntityInput<EntityHandle> m_Entity;

	private ValueInput<bool> m_IsTrigger;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Entity = AddEntityInput<EntityHandle>("目标Entity");
		m_Success = AddFlowOutput("Success");
		m_Failure = AddFlowOutput("Failure");
		m_ObjectName = AddValueInput<string>("Child Name");
		m_IsTrigger = AddValueInput<bool>("IsTrigger");
	}

	private void OnInput(Flow f)
	{
		if (TrySetIsTrigger())
		{
			m_Success.Call(default);
		}
		else
		{
			m_Failure.Call(default);
		}
	}

	private bool TrySetIsTrigger()
	{
		if (string.IsNullOrEmpty(m_ObjectName.value) || string.IsNullOrWhiteSpace(m_ObjectName.value))
		{
			return false;
		}
		if (!(m_Entity.value.entity is AliveEntity { model: var model }))
		{
			return false;
		}
		if (model == null)
		{
			return false;
		}
		Transform transform = model.gameObject.transform.FindInChildrenTransform(m_ObjectName.value, includeHidden: true);
		if (transform == null)
		{
			return false;
		}
		if (transform.TryGetComponent<BoxCollider>(out var component))
		{
			component.isTrigger = m_IsTrigger.value;
			return true;
		}
		return false;
	}
}
