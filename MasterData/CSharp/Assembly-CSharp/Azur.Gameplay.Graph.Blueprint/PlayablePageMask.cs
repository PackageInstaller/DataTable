using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.UI.BlackMask;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【通用玩法】 黑幕", 0)]
[Category("世界/玩法")]
[Description("开启 关闭黑幕")]
public class PlayablePageMask : WorldFlowNode
{
	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		AddFlowInput("show", ShowPageMask);
		AddFlowInput("hide", HidePageMask);
		m_Output = AddFlowOutput("out");
	}

	private void ShowPageMask(Flow flow)
	{
		BlackMaskManager.Instance.Play(BlackMaskHelper.CreateTaskBlack());
		m_Output.Call(flow);
	}

	private void HidePageMask(Flow flow)
	{
		BlackMaskManager.Instance.Close(EBlackMaskSource.TaskBlack, "PlayablePageMask hide");
		m_Output.Call(flow);
	}
}
