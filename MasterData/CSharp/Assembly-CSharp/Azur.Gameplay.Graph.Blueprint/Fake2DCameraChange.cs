using Azur.Gameplay.Core.Asset;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("切相机【2.5D相机】", 0)]
[Category("世界/通用/相机")]
[Description("切相机【2.5D相机】")]
public class Fake2DCameraChange : WorldFlowNode
{
	[Name("镜头ID", 0)]
	public BBParameter<string> cameraPath;

	[Name("融合时间", 0)]
	public BBParameter<float> blendTime = 1f;

	[Name("fov", 0)]
	public BBParameter<float> fov = 0f;

	[Name("相机距离", 0)]
	public BBParameter<float> distance = 0f;

	[Name("相机角度", 0)]
	public BBParameter<float> angle = 0f;

	[Name("相机offset", 0)]
	public BBParameter<Vector3> offset = Vector3.zero;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("切镜完成");
		AddFlowInput("In", OnInput);
	}

	private void OnInput(Flow f)
	{
		Fake2DCameraTacticsManager fake2DCameraTacticsManager = CameraManager.GetTactics(ECameraType.Fake2D) as Fake2DCameraTacticsManager;
		if (!string.IsNullOrEmpty(cameraPath.value))
		{
			GameObject gameObject = PrefabManager.Instance.Instantiate(cameraPath.value, EAssetOperationModule.Camera);
			if (fake2DCameraTacticsManager != null)
			{
				CinemachineVirtualCamera component = gameObject.GetComponent<CinemachineVirtualCamera>();
				if (component != null)
				{
					CinemachineFramingTransposer component2 = component.GetComponent<CinemachineFramingTransposer>();
					Fake2DCameraTacticsManager.ChangeFake2DParam(component.m_Lens.FieldOfView, component2?.m_CameraDistance ?? 0f, blendTime.value);
				}
				return;
			}
			fake2DCameraTacticsManager = CameraManager.CreateTactics<Fake2DCameraTacticsManager>(gameObject, ECameraType.Fake2D);
			fake2DCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
			{
				m_Style = CinemachineBlendDefinition.Style.Custom,
				m_Time = blendTime.value / 1000f,
				m_CustomCurve = MyCurve.easeInOutSine.ChangeToAnimationCurve(),
				IsValid = true
			};
			fake2DCameraTacticsManager.SetEnabled(isEnable: true);
		}
		else
		{
			if (fake2DCameraTacticsManager != null)
			{
				Fake2DCameraTacticsManager.ChangeFake2DParam(fov.value, distance.value, blendTime.value);
				Fake2DCameraTacticsManager.ChangeFake2DOffset(offset.value);
				return;
			}
			Fake2DCameraTacticsManager.EnterFake2DCamera(angle.value, distance.value, fov.value);
			Fake2DCameraTacticsManager.ChangeFake2DOffset(offset.value);
		}
		OnBlendComplete(f);
	}

	private void OnBlendComplete(Flow f)
	{
		m_Out.Call(f);
	}
}
