using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("结束镜头动画【关卡相机】", 0)]
[Category("世界/通用/相机")]
[Description("结束镜头动画【关卡相机】")]
public class StopCameraAnim : WorldFlowNode
{
	[Name("切出时间", 0)]
	private ValueInput<float> m_CutOutTime;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_CutOutTime = AddValueInput<float>("切出时间");
	}

	private void OnInput(Flow f)
	{
		AzurWorld.WorldCameraMgr.StopCameraAnim(m_CutOutTime.value, WorldCameraConst.EBlendStyle.EaseInOut);
	}
}
