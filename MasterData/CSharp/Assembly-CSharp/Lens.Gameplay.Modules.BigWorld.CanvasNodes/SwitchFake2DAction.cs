using Azur.Gameplay.Core.Asset;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Description("切换2.5D相机")]
[Name("切换2.5D相机", 0)]
public class SwitchFake2DAction : ActionTask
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

	[Name("退出相机", 0)]
	public BBParameter<bool> isEnabled = true;

	protected override void OnExecute()
	{
		base.OnExecute();
		if (!isEnabled.value)
		{
			Fake2DCameraTacticsManager.ExitFake2DCamera();
			return;
		}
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
			}
			else
			{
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
		}
		else if (fake2DCameraTacticsManager != null)
		{
			Fake2DCameraTacticsManager.ChangeFake2DParam(fov.value, distance.value, blendTime.value);
			Fake2DCameraTacticsManager.ChangeFake2DOffset(offset.value);
		}
		else
		{
			Fake2DCameraTacticsManager.EnterFake2DCamera(angle.value, distance.value, fov.value);
			Fake2DCameraTacticsManager.ChangeFake2DOffset(offset.value);
		}
	}
}
