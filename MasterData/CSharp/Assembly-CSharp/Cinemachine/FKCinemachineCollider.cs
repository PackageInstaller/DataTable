using UnityEngine;

namespace Cinemachine;

[DocumentationSorting(DocumentationSortingAttribute.Level.UserRef)]
[ExecuteInEditMode]
[AddComponentMenu("")]
[SaveDuringPlay]
public class FKCinemachineCollider : CinemachineExtension
{
	[Tooltip("The Unity layer mask against which the collider will raycast")]
	public LayerMask m_CollideAgainst = 1;

	public float CollisionDistance = 3f;

	private Ray mRay;

	private RaycastHit mHit;

	protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
	{
		if (stage == CinemachineCore.Stage.Body && vcam.LookAt != null)
		{
			Vector3 position = vcam.LookAt.position;
			CinemachineFramingTransposer cinemachineFramingTransposer = (vcam as CinemachineVirtualCamera).GetCinemachineComponent(CinemachineCore.Stage.Body) as CinemachineFramingTransposer;
			if (cinemachineFramingTransposer != null)
			{
				position += cinemachineFramingTransposer.m_TrackedObjectOffset;
			}
			state.PositionCorrection += RespectCameraTargetRay(state.RawPosition, vcam.LookAt.position);
			state.OrientationCorrection *= RespectCameraTargetRotation(state, position);
		}
	}

	private Vector3 RespectCameraTargetRay(Vector3 cameraPos, Vector3 targetPos)
	{
		return Vector3.zero;
	}

	private Quaternion RespectCameraTargetRotation(CameraState state, Vector3 targetPos)
	{
		Vector3 rawPosition = state.RawPosition;
		Vector3 vector = targetPos - rawPosition;
		Vector3 to = targetPos - state.FinalPosition;
		return Quaternion.Euler(Vector3.Angle(vector, to), 0f, 0f);
	}
}
