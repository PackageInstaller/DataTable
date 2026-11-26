using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("UI显隐", 0)]
[Category("世界/通用/UI")]
[Description("UI显隐")]
public class ShowAllUI : WorldFlowNode
{
	[Name("是否显示", 0)]
	public bool show = true;

	[Name("是否BackToRoot", 0)]
	public bool backToRoot;

	[Name("退出时自动恢复", 0)]
	public bool restoreOnStop;

	private FlowOutput m_Out;

	private bool m_HasHiddenUI;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		AddFlowInput("Restore", (Flow _) =>
		{
			RestoreUI();
		});
		m_Out = AddFlowOutput("Out");
	}

	private void OnInput(Flow f)
	{
		CameraManager.SetUIVisibleByCameraCulling(show);
		m_HasHiddenUI = !show;
		if (backToRoot)
		{
			UIManager.BackToRoot();
		}
		m_Out.Call(f);
	}

	private void RestoreUI()
	{
		if (m_HasHiddenUI)
		{
			m_HasHiddenUI = false;
			CameraManager.SetUIVisibleByCameraCulling(b: true);
		}
	}

	protected override void OnStop()
	{
		if (restoreOnStop)
		{
			RestoreUI();
		}
	}
}
