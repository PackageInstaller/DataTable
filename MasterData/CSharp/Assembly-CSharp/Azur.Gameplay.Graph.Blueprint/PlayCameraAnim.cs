using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("播放镜头动画【关卡相机】", 0)]
[Category("世界/通用/相机")]
[Description("播放镜头动画【关卡相机】")]
public class PlayCameraAnim : WorldFlowNode
{
	[Name("镜头动画Id", 0)]
	public BBParameter<int> ConfigId;

	[Name("切入时间", 0)]
	private ValueInput<float> m_CutInTime;

	[Name("切出时间", 0)]
	private ValueInput<float> m_CutOutTime;

	private FlowOutput m_Out;

	private bool hasRun;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("动画结束");
		m_CutInTime = AddValueInput<float>("切入时间");
		m_CutOutTime = AddValueInput<float>("切出时间");
	}

	private void OnInput(Flow f)
	{
		hasRun = AzurWorld.WorldCameraMgr.PlayConfigCameraAnim(ConfigId.value, m_CutInTime.value, m_CutOutTime.value, OnAnimEnd);
	}

	private void OnAnimEnd()
	{
		m_Out.Call(default);
	}

	protected override void OnStop()
	{
		if (hasRun)
		{
			AzurWorld.WorldCameraMgr.StopCameraAnim(m_CutOutTime.value, WorldCameraConst.EBlendStyle.EaseInOut);
		}
	}
}
