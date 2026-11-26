using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("打开指定UI", 0)]
[Category("世界/通用/表现")]
[Description("打开指定名称的UIPage")]
public class OpenUIPageNode : BasePlayableFlowNode
{
	private ValueInput<string> m_PageName;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		m_PageName = AddValueInput<string>("Page名称");
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	private void OnFlowInput(Flow f)
	{
		m_Out.Call(f);
		if (!string.IsNullOrEmpty(m_PageName?.value))
		{
			UIManager.Open(m_PageName.value);
		}
	}
}
