using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("全部Hud显隐", 0)]
[Category("世界/通用/UI")]
[Description("全部Hud显隐")]
public class ShowAllHud : WorldFlowNode
{
	private bool m_HasSetAllInvisible;

	protected override void RegisterPorts()
	{
		AddFlowInput("Show", OnShowInput);
		AddFlowInput("Hide", OnHideInput);
	}

	private void OnShowInput(Flow f)
	{
		AzurWorld.HUDMgr.SetAllVisible(visible: true);
		m_HasSetAllInvisible = false;
	}

	private void OnHideInput(Flow f)
	{
		m_HasSetAllInvisible = true;
		AzurWorld.HUDMgr.SetAllVisible(visible: false);
	}

	protected override void OnStop()
	{
		if (m_HasSetAllInvisible)
		{
			AzurWorld.HUDMgr.SetAllVisible(visible: true);
			m_HasSetAllInvisible = false;
		}
	}
}
