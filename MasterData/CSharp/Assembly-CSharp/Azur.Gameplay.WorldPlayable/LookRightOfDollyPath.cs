using Cinemachine;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

[SaveDuringPlay]
public class LookRightOfDollyPath : CinemachineExtension
{
	[Tooltip("使用世界Up。如果轨道有翻滚/倾斜，一般保持勾选即可。")]
	public bool useWorldUp = true;

	[Tooltip("如果方向反了，可以勾选这个")]
	public bool invertDirection;

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (stage != CinemachineCore.Stage.Aim)
		{
			return;
		}
		CinemachineVirtualCamera cinemachineVirtualCamera = vcam as CinemachineVirtualCamera;
		if (cinemachineVirtualCamera == null)
		{
			return;
		}
		CinemachineTrackedDolly cinemachineComponent = cinemachineVirtualCamera.GetCinemachineComponent<CinemachineTrackedDolly>();
		if (cinemachineComponent == null || cinemachineComponent.m_Path == null)
		{
			return;
		}
		float pathPosition = cinemachineComponent.m_PathPosition;
		Vector3 rhs = cinemachineComponent.m_Path.EvaluateTangentAtUnit(pathPosition, cinemachineComponent.m_PositionUnits);
		if (!(rhs.sqrMagnitude < 0.0001f))
		{
			rhs.Normalize();
			Vector3 vector = ((!useWorldUp) ? (cinemachineComponent.m_Path.EvaluateOrientationAtUnit(pathPosition, cinemachineComponent.m_PositionUnits) * Vector3.up) : Vector3.up);
			Vector3 vector2 = Vector3.Cross(vector, rhs).normalized;
			if (invertDirection)
			{
				vector2 = -vector2;
			}
			state.RawOrientation = Quaternion.LookRotation(vector2, vector);
		}
	}
}
