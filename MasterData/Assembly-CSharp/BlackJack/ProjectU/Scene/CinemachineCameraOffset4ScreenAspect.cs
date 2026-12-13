using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[AddComponentMenu("")]
[RequireComponent(typeof(CinemachineVirtualCamera))]
public class CinemachineCameraOffset4ScreenAspect : CinemachineExtension
{
	[Tooltip("Offset the camera's position by this much (camera space)")]
	public Vector3 m_positionOffset = Vector3.zero;

	[Tooltip("Offset the camera's local rotation by this much (camera space)")]
	public Vector3 m_rotationOffset = Vector3.zero;

	public float m_enableAspectValue = 1.4f;

	private CinemachineVirtualCamera CinemachineVirtualCamera => VirtualCamera as CinemachineVirtualCamera;

	public void ReConnectToVcam()
	{
		ConnectToVcam(connect: true);
	}

	protected void Reset()
	{
		ConnectToVcam(connect: true);
	}

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase _1, CinemachineCore.Stage _1, ref CameraState _1, float _1)
	{
		if (!(CinemachineVirtualCamera == null) && !(CinemachineVirtualCamera.m_Lens.Aspect > m_enableAspectValue) && _1 == CinemachineCore.Stage.Aim)
		{
			Vector3 vector = _1.FinalOrientation * m_positionOffset;
			_1.ReferenceLookAt += vector;
			_1.PositionCorrection += vector;
			_1.OrientationCorrection = Quaternion.Euler(_1.OrientationCorrection.eulerAngles + m_rotationOffset);
		}
	}
}
