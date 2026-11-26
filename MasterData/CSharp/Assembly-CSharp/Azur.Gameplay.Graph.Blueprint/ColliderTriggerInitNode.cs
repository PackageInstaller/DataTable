using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

public class ColliderTriggerInitNode : WorldFlowNode
{
	private FlowInput m_FlowInput;

	private FlowOutput m_FlowOutput;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_FlowOutput = AddFlowOutput("Out");
	}

	private void OnFlowInput(Flow flow)
	{
		if (aliveEntity != null)
		{
			if (aliveEntity.GetSystem<AliveTriggerSystem>() == null)
			{
				aliveEntity.AddSystem(ClassManager.Get<AliveTriggerSystem>());
			}
			m_FlowOutput.Call(flow);
		}
	}
}
