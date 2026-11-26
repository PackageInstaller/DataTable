using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("调用指定台词", 0)]
[Category("WorldNodes/Functions/Entity/音效")]
[Description("描述")]
public class PlayVoice : FlowNode
{
	private ValueInput<int> voiceId;

	private FlowInput cast;

	private Flow m_flow;

	private FlowOutput finished;

	protected override void RegisterPorts()
	{
		voiceId = AddValueInput<int>("音效ID", "voiceId");
		cast = AddFlowInput("Cast", OnCast);
		finished = AddFlowOutput("Finished");
	}

	private void OnCast(Flow f)
	{
		m_flow = f;
		AliveVoiceManager.PlayVoice(voiceId.value, entity.entity.transform.gameObject);
		m_flow.Call(finished);
	}
}
