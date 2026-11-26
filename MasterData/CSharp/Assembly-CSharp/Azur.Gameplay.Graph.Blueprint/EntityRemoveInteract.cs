using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("WorldNodes/Functions/Entity")]
[Name("删除交互（依照交互configId）", 0)]
[Description("指定entity根据交互configId删除交互")]
public class EntityRemoveInteract : WorldFlowNode
{
	private ValueInput<int> m_configId;

	private EntityInput<EntityHandle> m_Entity;

	private ValueInput<int> m_EntityId;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_configId = AddValueInput<int>("ConfigId", "ConfigId");
		m_Entity = AddEntityInput<EntityHandle>("InputEntity", "input");
		m_EntityId = AddValueInput<int>("InputEntityId", "inputId");
		m_Out = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow f)
	{
		EntityHandle value = entity;
		if (m_Entity.value != null)
		{
			value = m_Entity.value;
		}
		if (value != null && m_configId.value > 0)
		{
			AzurWorld.InteractMgr.RemoveMonoInteractByConfigId(value.entity.transform.gameObject, m_configId.value);
		}
		m_Out.Call(f);
	}
}
