using Cinemachine;
using UnityEngine;

[ExecuteAlways]
[SaveDuringPlay]
[AddComponentMenu("")]
public class CustomLockCameraY : CinemachineExtension
{
	[Tooltip("Lock the camera's Y position to this value")]
	public float m_YPosition = 10f;

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (stage == CinemachineCore.Stage.Finalize)
		{
			Vector3 rawPosition = state.RawPosition;
			rawPosition.y = m_YPosition;
			state.RawPosition = rawPosition;
		}
	}
}
