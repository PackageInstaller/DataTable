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

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase p1, CinemachineCore.Stage p2, ref CameraState p3, float p4)
	{
		if (!(CinemachineVirtualCamera == null) && !(CinemachineVirtualCamera.m_Lens.Aspect > m_enableAspectValue) && p2 == CinemachineCore.Stage.Aim)
		{
			Vector3 vector = p3.FinalOrientation * m_positionOffset;
			p3.ReferenceLookAt += vector;
			p3.PositionCorrection += vector;
			p3.OrientationCorrection = Quaternion.Euler(p3.OrientationCorrection.eulerAngles + m_rotationOffset);
		}
	}
}
