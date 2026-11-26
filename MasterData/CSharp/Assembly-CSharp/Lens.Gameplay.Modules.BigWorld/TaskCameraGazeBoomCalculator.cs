using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class TaskCameraGazeBoomCalculator
{
	private const float DIR_EPSILON = 1E-08f;

	public static Vector3 ResolveHeadAnchorWorld(AliveEntity alive)
	{
		if (alive == null)
		{
			return Vector3.zero;
		}
		Transform transform = alive.model.GetTransform("Head");
		if (transform != null)
		{
			return transform.position;
		}
		float num = ((alive.characterMovement != null) ? alive.characterMovement.height : 0f);
		return alive.transform.position + Vector3.up * num;
	}

	public static Vector3 ComputeBoomOffsetByLookAtRay(Transform mainTransform, Vector3 lookAtWorld, float boomArmLength, float boomArmHeight, float boomYawDegrees)
	{
		Vector3 position = mainTransform.position;
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		Vector3 vector = ((aliveEntity != null) ? ResolveHeadAnchorWorld(aliveEntity) : position);
		Vector3 vector2 = lookAtWorld - vector;
		vector2.y = 0f;
		Vector3 forward = mainTransform.forward;
		forward.y = 0f;
		if (forward.sqrMagnitude <= 1E-08f)
		{
			forward = Vector3.forward;
		}
		Vector3 vector3 = ((vector2.sqrMagnitude > 1E-08f) ? vector2.normalized : forward.normalized);
		Vector3 vector4 = Quaternion.AngleAxis(boomYawDegrees, Vector3.up) * -vector3;
		return vector + Vector3.up * boomArmHeight + vector4 * Mathf.Max(0f, boomArmLength) - position;
	}

	public static void ComputeReturnCameraPov(Transform mainTransform, Vector3 orbitPivot, float headToCameraDistance, float exitBoomArmHeight, float exitBoomYawDegrees, out float horizontal, out float vertical)
	{
		AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
		Vector3 vector = ((aliveEntity != null) ? ResolveHeadAnchorWorld(aliveEntity) : mainTransform.position);
		Vector3 forward = mainTransform.forward;
		forward.y = 0f;
		if (forward.sqrMagnitude <= 1E-08f)
		{
			forward = Vector3.forward;
		}
		forward.Normalize();
		Quaternion quaternion = Quaternion.AngleAxis(exitBoomYawDegrees, Vector3.up);
		Vector3 vector2 = quaternion * forward;
		horizontal = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
		float num = Mathf.Max(1E-08f, headToCameraDistance);
		float num2 = Mathf.Max(0f, exitBoomArmHeight);
		Vector3 vector3 = quaternion * -forward;
		float num3 = Mathf.Sqrt(Mathf.Max(0f, num * num - num2 * num2));
		Vector3 vector4 = vector + Vector3.up * num2 + vector3 * num3 - orbitPivot;
		float magnitude = new Vector2(vector4.x, vector4.z).magnitude;
		vertical = Mathf.Atan2(vector4.y, Mathf.Max(magnitude, 1E-08f)) * 57.29578f;
	}

	public static Quaternion ComputeLookAtRotation(Vector3 cameraPosition, Vector3 lookAtWorld, Quaternion fallback)
	{
		Vector3 vector = lookAtWorld - cameraPosition;
		if (vector.sqrMagnitude < 1E-08f)
		{
			return fallback;
		}
		return Quaternion.LookRotation(vector.normalized, Vector3.up);
	}

	public static float EvaluateBlend01(float t, CinemachineBlendDefinition.Style style)
	{
		t = Mathf.Clamp01(t);
		return style switch
		{
			CinemachineBlendDefinition.Style.Cut => 1f, 
			CinemachineBlendDefinition.Style.Linear => t, 
			CinemachineBlendDefinition.Style.EaseIn => t * t, 
			CinemachineBlendDefinition.Style.EaseOut => 1f - (1f - t) * (1f - t), 
			CinemachineBlendDefinition.Style.HardIn => t * t * t, 
			CinemachineBlendDefinition.Style.HardOut => 1f - Mathf.Pow(1f - t, 3f), 
			_ => Mathf.SmoothStep(0f, 1f, t), 
		};
	}
}
