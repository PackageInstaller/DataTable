using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint.NestCoop;

[Name("巢穴检测胜利失败", 0)]
[Category("世界/巢穴")]
[Description("巢穴检测胜利失败")]
public class NestCoopCheckEnd : WorldEventNode
{
	private FlowOutput m_FlowSuccess;

	private FlowOutput m_FlowFail;

	protected override void RegisterPorts()
	{
		m_FlowSuccess = AddFlowOutput("成功");
		m_FlowFail = AddFlowOutput("失败");
	}
}
