using Azur.Gameplay.Graph.Blueprint;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.MusicGame;

[Name("设置相机屏幕比例适配", 0)]
[Category("世界/玩法")]
[Description("设置相机屏幕比例适配")]
public class SetCameraScreenRatioFitNode : WorldFlowNode
{
	private ValueInput<bool> m_IsEnable;

	private ValueInput<float> m_Aspect;

	private ValueInput<float> m_Shift;

	private FlowOutput m_Out;

	private bool m_IsEnabled;

	protected override void RegisterPorts()
	{
		m_IsEnable = AddValueInput<bool>("是否启用");
		m_Aspect = AddValueInput<float>("Aspect").SetDefaultAndSerializedValue(1.7777778f);
		m_Shift = AddValueInput<float>("Shift").SetDefaultAndSerializedValue(0f);
		AddFlowInput("In", OnIn);
		m_Out = AddFlowOutput("Out");
	}

	private void OnIn(Flow flow)
	{
		bool cameraScreenRatioFit = m_IsEnable?.value ?? false;
		SetCameraScreenRatioFit(cameraScreenRatioFit);
		m_Out.Call(flow);
	}

	private void SetCameraScreenRatioFit(bool isEnable)
	{
		CameraManager.SetCameraFitFOrNarrowScreen(CameraFitReason.Blueprint, isEnable);
		m_IsEnabled = isEnable;
		if (isEnable)
		{
			CameraManager.SetCameraFitForNarrowScreen(m_Aspect.value, m_Shift.value);
		}
	}

	protected override void OnStop()
	{
		if (m_IsEnabled)
		{
			SetCameraScreenRatioFit(isEnable: false);
		}
	}
}
