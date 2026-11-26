using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("激活/禁用相机", 0)]
[Category("世界/通用/相机")]
[Description("CameraManager模块的 激活/禁用相机操作")]
public class CameraPlaySwitch : WorldFlowNode
{
	[Name("切换/移除", 0)]
	public bool addOrRemove;

	[Name("cameraPlayType", 0)]
	public ECameraType cameraType;

	[Name("融合时间Ms", 0)]
	public int blendDurationMs;

	[Name("融合方式", 0)]
	public CinemachineBlendDefinition.Style blendStyle;

	private FlowOutput m_Out;

	private bool hasRun;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("切镜完成");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		ECameraType type = cameraType;
		if (addOrRemove)
		{
			CameraManager.ActivateTactics(type, blendStyle, blendDurationMs);
			hasRun = true;
		}
		else
		{
			CameraManager.DeactivateTactics(type);
		}
		m_Out.Call(f);
	}

	protected override void OnStop()
	{
		if (hasRun)
		{
			CameraManager.DeactivateTactics(cameraType);
		}
	}
}
