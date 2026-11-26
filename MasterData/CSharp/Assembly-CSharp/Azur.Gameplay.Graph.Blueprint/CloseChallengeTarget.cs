using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 关闭挑战目标", 0)]
[Category("WorldNodes/Functions/挑战目标")]
[Description("【挑战目标】 关闭挑战目标")]
public class CloseChallengeTarget : ChallengeTargetFlowNode
{
	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("关闭完成");
	}

	private void OnInput(Flow f)
	{
		ChallengeHandle.CloseChallengeTarget();
		m_Out.Call(f);
	}
}
