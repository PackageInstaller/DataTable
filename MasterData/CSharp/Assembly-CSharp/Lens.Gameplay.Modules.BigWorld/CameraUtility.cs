using System;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Gameplay.World;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class CameraUtility
{
	public static void CameraFixDis(EntityHandle entity, UniTask tas)
	{
		CameraFixDisAsync(entity, tas).Forget();
	}

	private static async UniTaskVoid CameraFixDisAsync(EntityHandle entity, UniTask tas)
	{
		if (entity == EntityManager.ControllingEntity && tas.Status != UniTaskStatus.Pending && CameraManager.GetTactics().GetCameraDis() < 2f)
		{
			Vector3 dump = CameraManager.GetTactics().GetCameraDamping();
			Vector3 cameraDamping = new Vector3(dump.x, dump.y, (dump.z > 0.5f) ? dump.z : 0.5f);
			CameraManager.GetTactics().SetCameraDamping(cameraDamping);
			CameraManager.GetTactics().SetCameraDis(2f);
			tas = UniTask.CompletedTask;
			await tas.Timeout(TimeSpan.FromSeconds(0.10000000149011612));
			CameraManager.GetTactics().SetCameraDamping(dump);
		}
	}

	public static Ray[] GetFrustumRays(CinemachineVirtualCamera vcam)
	{
		Ray[] array = new Ray[4];
		LensSettings lens = vcam.m_Lens;
		Transform transform = vcam.transform;
		float f = lens.FieldOfView * 0.5f * (MathF.PI / 180f);
		float f2 = Mathf.Atan(Mathf.Tan(f) * lens.Aspect);
		Vector3 forward = transform.forward;
		Vector3 right = transform.right;
		Vector3 up = transform.up;
		Vector3 normalized = (forward + Mathf.Tan(f) * up - Mathf.Tan(f2) * right).normalized;
		Vector3 normalized2 = (forward + Mathf.Tan(f) * up + Mathf.Tan(f2) * right).normalized;
		Vector3 normalized3 = (forward - Mathf.Tan(f) * up - Mathf.Tan(f2) * right).normalized;
		Vector3 normalized4 = (forward - Mathf.Tan(f) * up + Mathf.Tan(f2) * right).normalized;
		array[0] = new Ray(transform.position, normalized3);
		array[1] = new Ray(transform.position, normalized);
		array[2] = new Ray(transform.position, normalized2);
		array[3] = new Ray(transform.position, normalized4);
		return array;
	}

	public static Ray[] GetFarFrustumRays(CinemachineVirtualCamera vcam)
	{
		Ray[] array = new Ray[4];
		LensSettings lens = vcam.m_Lens;
		Transform transform = vcam.transform;
		float f = lens.FieldOfView * 0.5f * (MathF.PI / 180f);
		float f2 = Mathf.Atan(Mathf.Tan(f) * lens.Aspect);
		Vector3 forward = transform.forward;
		Vector3 right = transform.right;
		Vector3 up = transform.up;
		Vector3 normalized = (forward + Mathf.Tan(f) * up - Mathf.Tan(f2) * right).normalized;
		Vector3 normalized2 = (forward + Mathf.Tan(f) * up + Mathf.Tan(f2) * right).normalized;
		Vector3 normalized3 = (forward - Mathf.Tan(f) * up - Mathf.Tan(f2) * right).normalized;
		Vector3 normalized4 = (forward - Mathf.Tan(f) * up + Mathf.Tan(f2) * right).normalized;
		array[0] = new Ray(transform.position, normalized);
		array[1] = new Ray(transform.position, normalized2);
		array[2] = new Ray(transform.position, normalized3);
		array[3] = new Ray(transform.position, normalized4);
		return array;
	}

	public static bool GetIsInFace()
	{
		NewBigWorldCameraTacticsManager obj = CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
		RiderCameraTacticsManager riderCameraTacticsManager = CameraManager.GetTactics(ECameraType.Rider) as RiderCameraTacticsManager;
		if (!(obj.fixFollow as CameraFixedFollow).isInFace)
		{
			return riderCameraTacticsManager?.fixFollow.isInFace ?? false;
		}
		return true;
	}

	public static Vector3 GetCameraOffset()
	{
		CameraFixedFollow cameraFixedFollow = (CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).fixFollow as CameraFixedFollow;
		return cameraFixedFollow.entityHipOffset + cameraFixedFollow.normalOffset;
	}

	public static void DrawDebugSphere(Vector3 center, float radius, Color color, float duration)
	{
		int num = 16;
		float num2 = MathF.PI * 2f / (float)num;
		for (int i = 0; i < num; i++)
		{
			float f = (float)i * num2;
			float f2 = (float)(i + 1) * num2;
			Vector3 start = center + new Vector3(Mathf.Cos(f) * radius, Mathf.Sin(f) * radius, 0f);
			Vector3 end = center + new Vector3(Mathf.Cos(f2) * radius, Mathf.Sin(f2) * radius, 0f);
			Debug.DrawLine(start, end, color, duration);
		}
		for (int j = 0; j < num; j++)
		{
			float f3 = (float)j * num2;
			float f4 = (float)(j + 1) * num2;
			Vector3 start2 = center + new Vector3(Mathf.Cos(f3) * radius, 0f, Mathf.Sin(f3) * radius);
			Vector3 end2 = center + new Vector3(Mathf.Cos(f4) * radius, 0f, Mathf.Sin(f4) * radius);
			Debug.DrawLine(start2, end2, color, duration);
		}
		for (int k = 0; k < num; k++)
		{
			float f5 = (float)k * num2;
			float f6 = (float)(k + 1) * num2;
			Vector3 start3 = center + new Vector3(0f, Mathf.Cos(f5) * radius, Mathf.Sin(f5) * radius);
			Vector3 end3 = center + new Vector3(0f, Mathf.Cos(f6) * radius, Mathf.Sin(f6) * radius);
			Debug.DrawLine(start3, end3, color, duration);
		}
	}

	public static void PlayLookAtCameraTween(NewCameraTacticsBase cameraTacticsBase, Vector3 forward, float duration, Vector3 finalAngle, MyCurve curve)
	{
		TryPlayLookAtCameraTween(cameraTacticsBase, forward, duration, finalAngle, curve);
	}

	public static bool TryPlayLookAtCameraTween(NewCameraTacticsBase cameraTacticsBase, Vector3 forward, float duration, Vector3 finalAngle, MyCurve curve)
	{
		if (cameraTacticsBase == null || cameraTacticsBase.GetPOV() == null || forward.sqrMagnitude <= 0.0001f)
		{
			return false;
		}
		ECameraType cameraType = cameraTacticsBase.cameraType;
		if (cameraType == ECameraType.LookAt || cameraType == ECameraType.LookAtBossBigCourage)
		{
			return false;
		}
		Vector2 vector = CalculateLookAtPovAxis(cameraTacticsBase, forward, finalAngle);
		int num = cameraTacticsBase.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute: true, vector.x, curve, duration, unscaleTime: true);
		int num2 = cameraTacticsBase.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute: true, vector.y, curve, duration, unscaleTime: true);
		if (num < 0 || num2 < 0)
		{
			return false;
		}
		return true;
	}

	private static Vector2 CalculateLookAtPovAxis(NewCameraTacticsBase cameraTacticsBase, Vector3 forward, Vector3 finalAngle)
	{
		Quaternion quaternion = Quaternion.LookRotation(forward) * Quaternion.Euler(finalAngle.x, finalAngle.y, 0f);
		Transform transform = ((cameraTacticsBase?.cineMachineCamera != null) ? cameraTacticsBase.cineMachineCamera.transform.parent : null);
		Vector3 eulerAngles = (Quaternion.Inverse((transform != null) ? transform.rotation : Quaternion.identity) * quaternion).eulerAngles;
		return new Vector2(NormalizeAngle(eulerAngles.y), NormalizeAngle(eulerAngles.x));
	}

	private static float NormalizeAngle(float angle)
	{
		return Mathf.Repeat(angle + 180f, 360f) - 180f;
	}
}
