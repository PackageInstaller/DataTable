using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置玩法无视AOI", 0)]
[Category("世界/玩法")]
[Description("特殊节点，用于在玩法开始前或结束后仍要无视AOI")]
public class PlayableSetIgnoreAOINode : BasePlayableFlowNode
{
	private ValueInput<bool> m_IsIgnore;

	private bool m_HasSet;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowIn);
		m_Out = AddFlowOutput("Out");
		m_IsIgnore = AddValueInput<bool>("是否无视AOI").SetDefaultAndSerializedValue(v: false);
	}

	protected override void OnStop()
	{
		if (m_HasSet)
		{
			Playable.SetIgnoreAoi(ignore: false);
		}
	}

	private void OnFlowIn(Flow f)
	{
		m_HasSet |= m_IsIgnore.value;
		Playable.SetIgnoreAoi(m_IsIgnore.value);
		m_Out.Call(f);
	}
}
