using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【通用玩法】 交互UI", 0)]
[Category("世界/玩法")]
[Description("开启 关闭交互UI")]
public class PlayablePageInteract : WorldFlowNode
{
	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		AddFlowInput("show", ShowInteractUI);
		AddFlowInput("hide", HideInteractUI);
		m_Output = AddFlowOutput("out");
	}

	private void ShowInteractUI(Flow flow)
	{
		SetInteractVisible(flow, visible: true);
	}

	private void HideInteractUI(Flow flow)
	{
		SetInteractVisible(flow, visible: false);
	}

	private void SetInteractVisible(Flow flow, bool visible)
	{
		AzurWorld.InteractMgr.SetAllWorldInteractUIVisible(visible, "playable");
		m_Output?.Call(flow);
	}
}
