using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("Utility")]
[Name("世界/通用/工具", 0)]
[Description("两字符串拼接")]
public class StringContact : WorldFlowNode
{
	private ValueInput<string> m_Input1;

	private ValueInput<string> m_Input2;

	protected override void RegisterPorts()
	{
		m_Input1 = AddValueInput<string>("字符串1");
		m_Input2 = AddValueInput<string>("字符串2");
		AddValueOutput("out", () => m_Input1.value + m_Input2.value);
	}
}
