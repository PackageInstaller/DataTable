using Cinemachine;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class TaskCameraGazeSnapshotHelper
{
	private const float POV_EPSILON = 0.0001f;

	public static bool TryGetControllingMainTransform(out Transform mainTransform)
	{
		mainTransform = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
		return mainTransform != null;
	}

	public static bool TryCaptureNewWorldSnapshot(out TaskCameraGazeNewWorldSnapshot snapshot)
	{
		snapshot = default;
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		if (tactics?.cineMachineCamera == null)
		{
			return false;
		}
		Transform transform = tactics.cineMachineCamera.transform;
		snapshot.valid = true;
		snapshot.position = transform.position;
		snapshot.rotation = transform.rotation;
		CinemachinePOV cinemachineComponent = tactics.cineMachineCamera.GetCinemachineComponent<CinemachinePOV>();
		if (cinemachineComponent != null)
		{
			snapshot.hasPov = true;
			snapshot.povHorizontal = cinemachineComponent.m_HorizontalAxis.Value;
			snapshot.povVertical = cinemachineComponent.m_VerticalAxis.Value;
		}
		snapshot.cameraDistance = tactics.GetCameraDis();
		if (snapshot.cameraDistance <= 0f)
		{
			snapshot.cameraDistance = tactics.DefaultDis;
		}
		return true;
	}

	public static bool ApplyNewWorldSnapshot(TaskCameraGazeNewWorldSnapshot snapshot)
	{
		if (!snapshot.valid)
		{
			return false;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		if (tactics?.cineMachineCamera == null)
		{
			return false;
		}
		tactics.cineMachineCamera.transform.SetPositionAndRotation(snapshot.position, snapshot.rotation);
		if (snapshot.hasPov)
		{
			CinemachinePOV cinemachineComponent = tactics.cineMachineCamera.GetCinemachineComponent<CinemachinePOV>();
			if (cinemachineComponent != null)
			{
				cinemachineComponent.m_HorizontalAxis.Value = snapshot.povHorizontal;
				cinemachineComponent.m_VerticalAxis.Value = snapshot.povVertical;
			}
		}
		CameraManager.GetMainCameraBrain()?.ManualUpdate();
		return true;
	}

	public static void EnsureNewWorldCameraLive()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		if (!(tactics?.cineMachineCamera == null))
		{
			if (!tactics.cineMachineCamera.enabled)
			{
				tactics.SetEnabled(isEnable: true);
			}
			CameraManager.GetMainCameraBrain()?.ManualUpdate();
		}
	}

	private static Vector3 ResolveNewWorldOrbitPivot(NewCameraTacticsBase newWorld)
	{
		Vector3 vector = newWorld?.GetCameraTrackedObjectOffset() ?? Vector3.zero;
		Transform followTransform = CameraManager.GetFollowTransform();
		if (followTransform != null)
		{
			return followTransform.position + vector;
		}
		GameObject followNode = CameraManager.GetFollowNode();
		if (followNode != null)
		{
			return followNode.transform.position + vector;
		}
		if (TryGetControllingMainTransform(out var mainTransform))
		{
			return mainTransform.position + vector;
		}
		return Vector3.zero;
	}

	private static void SyncNewWorldPovFromWorldPosition(NewCameraTacticsBase newWorld, Vector3 cameraWorld)
	{
		if (!(newWorld?.cineMachineCamera == null) && !(newWorld.cineMachineCamera.GetCinemachineComponent<CinemachinePOV>() == null))
		{
			Vector3 vector = ResolveNewWorldOrbitPivot(newWorld);
			Vector3 vector2 = cameraWorld - vector;
			if (!(vector2.sqrMagnitude <= 1E-06f))
			{
				float magnitude = new Vector2(vector2.x, vector2.z).magnitude;
				newWorld.SetCameraPOVHorizontal(Mathf.Atan2(vector2.x, vector2.z) * 57.29578f);
				newWorld.SetCameraPOVVertical(Mathf.Atan2(vector2.y, Mathf.Max(magnitude, 0.0001f)) * 57.29578f);
			}
		}
	}

	public static void SyncNewWorldPovBySource(CinemachineVirtualCamera targetCamera, Transform source)
	{
		if (!(targetCamera == null) && !(source == null))
		{
			NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
			if (tactics != null)
			{
				SyncNewWorldPovFromWorldPosition(tactics, source.position);
			}
		}
	}

	public static void ApplyReturnToPlayerBackView(Transform mainTransform, float exitBoomYawDegrees, float exitBoomArmHeight, float newWorldCameraDistance)
	{
		if (mainTransform == null)
		{
			return;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		if (!(tactics?.cineMachineCamera == null))
		{
			tactics.UpdateNode();
			float num = ((newWorldCameraDistance > 0f) ? newWorldCameraDistance : tactics.GetCameraDis());
			if (num <= 0f)
			{
				num = tactics.DefaultDis;
			}
			Vector3 orbitPivot = ResolveNewWorldOrbitPivot(tactics);
			TaskCameraGazeBoomCalculator.ComputeReturnCameraPov(mainTransform, orbitPivot, num, exitBoomArmHeight, exitBoomYawDegrees, out var horizontal, out var vertical);
			tactics.SetCameraPOVHorizontal(horizontal);
			tactics.SetCameraPOVVertical(vertical);
			CameraManager.GetMainCameraBrain()?.ManualUpdate();
		}
	}

	public static bool PreserveGazeViewToNewWorld(CinemachineVirtualCamera gazeCamera)
	{
		if (gazeCamera == null)
		{
			return false;
		}
		NewCameraTacticsBase tactics = CameraManager.GetTactics(ECameraType.NewWorld);
		if (tactics?.cineMachineCamera == null)
		{
			return false;
		}
		Transform transform = gazeCamera.transform;
		tactics.UpdateNode();
		if (!CameraManager.CopyCameraParam(ECameraType.TaskWorldCameraGaze, ECameraType.NewWorld, onlyPov: true, copyDefaultParam: false, copyPosition: true))
		{
			return false;
		}
		SyncNewWorldPovBySource(tactics.cineMachineCamera, transform);
		tactics.cineMachineCamera.ForceCameraPosition(transform.position, transform.rotation);
		CameraManager.GetMainCameraBrain()?.ManualUpdate();
		return true;
	}
}
