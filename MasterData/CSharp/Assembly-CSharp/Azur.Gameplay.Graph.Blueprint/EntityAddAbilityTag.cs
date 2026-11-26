using Azur.Gameplay.WorldAbility;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("给Entity添加AbilityTag", 0)]
[Category("世界/通用/entity")]
[Description("给Entity添加AbilityTag")]
public class EntityAddAbilityTag : WorldFlowNode
{
	public BBParameter<string> m_AbilityName;

	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		if (entity != null)
		{
			TagAbilityManager.AddTagAbilityToEntity(entity, m_AbilityName.value, ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Graph);
			m_FlowOutput.Call(flow);
		}
	}
}
