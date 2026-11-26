using System.Collections.Generic;
using Azur.Core.MMap;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class EarlyWarningUpdater
{
	private const float MIN_CIRCLE_RADIUS = 0.001f;

	public const float SPHERE_CHECK_RADIUS = 0.1f;

	public const int FRAME_RATE = 60;

	public static readonly int LayerWater = 7;

	public static readonly int LayerGhost = 26;

	public static readonly int LayerAirWall = 31;

	public static readonly int EndHash = Animator.StringToHash("end");

	public static Collider[] s_CachedColliders = new Collider[10];

	public static void UpdateCircle(EarlyWarningController controller, ConfigEarlyWaringBehaviorData data, float timePercent)
	{
		UpdateCircleInternal(controller, data._circleAngle, data._circleRadius, data._circleInnerRadius, data._circleScaleType, data.scanCurve, data._ScaleCurve, timePercent);
	}

	public static void UpdateRectangle(EarlyWarningController controller, ConfigEarlyWaringBehaviorData data, float timePercent)
	{
		UpdateRectangleInternal(controller, data._rectangeHeight, data._rectangeWidth, data._rectangeScaleType, data.scanCurve, data._ScaleCurve, timePercent);
	}

	public static void UpdateByType(EarlyWarningController controller, ConfigEarlyWaringBehaviorData data, float timePercent)
	{
		switch (data._curEarlyWaringType)
		{
		case SkillEarlyWaringBehaviorData.EarlyWaringType.CommonCircle:
			UpdateCircle(controller, data, timePercent);
			break;
		case SkillEarlyWaringBehaviorData.EarlyWaringType.CommonRectange:
			UpdateRectangle(controller, data, timePercent);
			break;
		}
	}

	public static float CalculateFadeControl(float elapsedTime, float fadeDuration)
	{
		if (!(fadeDuration > 0f))
		{
			return 1f;
		}
		return elapsedTime / fadeDuration;
	}

	public static Vector3 CalculatePosition(EarlyWarningTransformContext context, SkillEarlyWaringBehaviorData.TargetType positionTargetType, Vector3 offsetVector)
	{
		switch (positionTargetType)
		{
		case SkillEarlyWaringBehaviorData.TargetType.Self:
			return context.SelfTransform.position + context.SelfTransform.rotation * offsetVector;
		case SkillEarlyWaringBehaviorData.TargetType.Target:
			if (context.TargetTransform != null)
			{
				return context.TargetTransform.position + context.TargetTransform.rotation * offsetVector;
			}
			break;
		case SkillEarlyWaringBehaviorData.TargetType.TargetPoint:
			if (context.TargetPointPosition.HasValue && context.TargetPointForward.HasValue)
			{
				return context.TargetPointPosition.Value + Quaternion.LookRotation(context.TargetPointForward.Value) * offsetVector;
			}
			break;
		}
		return context.SelfTransform.position;
	}

	public static Quaternion CalculateRotation(EarlyWarningTransformContext context, SkillEarlyWaringBehaviorData.TargetType rotationTargetType, float rotationAngle)
	{
		switch (rotationTargetType)
		{
		case SkillEarlyWaringBehaviorData.TargetType.Self:
			return Quaternion.AngleAxis(rotationAngle, Vector3.up) * context.SelfTransform.rotation;
		case SkillEarlyWaringBehaviorData.TargetType.Target:
			if (context.TargetTransform != null)
			{
				return Quaternion.AngleAxis(rotationAngle, Vector3.up) * context.TargetTransform.rotation;
			}
			break;
		case SkillEarlyWaringBehaviorData.TargetType.TargetPoint:
			if (context.TargetPointPosition.HasValue && context.TargetPointForward.HasValue)
			{
				return Quaternion.AngleAxis(rotationAngle, Vector3.up) * Quaternion.LookRotation(context.TargetPointForward.Value);
			}
			break;
		}
		return context.SelfTransform.rotation;
	}

	public static (Vector3 position, Quaternion rotation) CalculatePositionAndRotation(EarlyWarningTransformContext context, SkillEarlyWaringBehaviorData.TargetType positionTargetType, Vector3 offsetVector, SkillEarlyWaringBehaviorData.TargetType rotationTargetType, float rotationAngle)
	{
		return (position: CalculatePosition(context, positionTargetType, offsetVector), rotation: CalculateRotation(context, rotationTargetType, rotationAngle));
	}

	public static void ReleaseEffect(ref EffectPool.EffectHandleRef effect)
	{
		if (effect.IsValid())
		{
			EffectManager.FreeEffectHandleRef(effect, -1);
			effect = default;
		}
	}

	public static void InitWarningHelper(EarlyWarningController controller, IEffect effect)
	{
		if (effect.gameObject.TryGetComponent<EffectWarningHelper>(out var component))
		{
			controller.Init(effect, component);
		}
	}

	public static void CacheEffectComponents(GameObject gameObject, List<Animator> animators, List<LineRenderer> lineRenderers)
	{
		animators.Clear();
		lineRenderers.Clear();
		Animator[] componentsInChildren = gameObject.GetComponentsInChildren<Animator>();
		foreach (Animator item in componentsInChildren)
		{
			animators.Add(item);
		}
		LineRenderer[] componentsInChildren2 = gameObject.GetComponentsInChildren<LineRenderer>();
		foreach (LineRenderer item2 in componentsInChildren2)
		{
			lineRenderers.Add(item2);
		}
	}

	public static void DisableLineRendererHelpers(GameObject gameObject)
	{
		LineRendererHelper[] componentsInChildren = gameObject.GetComponentsInChildren<LineRendererHelper>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
	}

	public static void UpdateLineEffect(List<Animator> animators, float elapsedTime, int flashFrame)
	{
		int num = Mathf.FloorToInt(elapsedTime * 60f);
		foreach (Animator animator in animators)
		{
			animator.SetBool(EndHash, num >= flashFrame);
		}
	}

	public static void UpdateLineRenderers(List<LineRenderer> lineRenderers, Vector3 selfPos, Vector3 targetPos)
	{
		foreach (LineRenderer lineRenderer in lineRenderers)
		{
			lineRenderer.positionCount = 2;
			lineRenderer.SetPosition(0, selfPos);
			lineRenderer.SetPosition(1, targetPos);
		}
	}

	public static int GetObstacleLayerMask()
	{
		return -1 & ~(1 << LayerWater) & ~(1 << LayerAirWall) & ~(1 << LayerGhost);
	}

	public static Vector3 ApplyObstacleCheck(Vector3 selfPos, Vector3 targetPos)
	{
		if (Physics.OverlapSphereNonAlloc(selfPos, 0.1f, s_CachedColliders, GetObstacleLayerMask(), QueryTriggerInteraction.Ignore) > 0)
		{
			return selfPos;
		}
		if (Physics.Linecast(selfPos, targetPos, out var hitInfo, GetObstacleLayerMask(), QueryTriggerInteraction.Ignore))
		{
			return hitInfo.point;
		}
		return targetPos;
	}

	public static Vector3 ApplyEnemyCheck(Vector3 selfPos, Vector3 targetPos, ECampType attackerCamp)
	{
		ECampTypeFilter targetCampType = LockUtility.GetTargetCampType(attackerCamp, ETargetType.Enemy);
		List<CollisionInfo> list = CollisionManager.SphereOverlap(new SphereRaycast
		{
			center = selfPos,
			radius = 0.1f
		}, new CollisionFilter
		{
			typeFilter = 2305843043256233294L,
			campMask = targetCampType
		}, ignoreRepeat: false, drawDebug: false);
		FilterPetEntities(list, attackerCamp);
		if (list.Count > 0)
		{
			return selfPos;
		}
		list = CollisionManager.Raycast(new LineRaycast
		{
			origin = selfPos,
			dir = (targetPos - selfPos).normalized,
			maxDistance = (targetPos - selfPos).magnitude
		}, new CollisionFilter
		{
			typeFilter = 2305843043256233294L,
			campMask = targetCampType
		});
		FilterPetEntities(list, attackerCamp);
		if (list.Count > 0)
		{
			list.Sort((CollisionInfo x, CollisionInfo y) => Vector3.Distance(x.point, selfPos).CompareTo(Vector3.Distance(y.point, selfPos)));
			return list.get_Item(0).point;
		}
		return targetPos;
	}

	public static void FilterPetEntities(List<CollisionInfo> result, ECampType attackerCamp)
	{
		for (int num = result.Count - 1; num >= 0; num--)
		{
			if (result.get_Item(num).entity.entity is PetEntity petEntity && !petEntity.data.IsFloatGunCanBeAttacked(attackerCamp))
			{
				result.RemoveAt(num);
			}
		}
	}

	private static void UpdateCircleInternal(EarlyWarningController controller, float circleAngle, float circleRadius, float circleInnerRadius, SkillEarlyWaringBehaviorData.CircleScaleType scaleType, ConfigMyCurve scanCurve, ConfigMyCurve scaleCurve, float timePercent)
	{
		float num = circleAngle;
		float num2 = circleRadius;
		float num3 = circleInnerRadius;
		float scanPercent = scanCurve.Evaluate(timePercent);
		switch (scaleType)
		{
		case SkillEarlyWaringBehaviorData.CircleScaleType.Angle:
			num *= scaleCurve.Evaluate(timePercent);
			break;
		case SkillEarlyWaringBehaviorData.CircleScaleType.Radius:
		{
			float num4 = scaleCurve.Evaluate(timePercent);
			num2 *= num4;
			num3 *= num4;
			break;
		}
		}
		controller.warningType = SkillEarlyWaringBehaviorData.EarlyWaringType.CommonCircle;
		controller.circleAngle = num;
		controller.circleRadius = Mathf.Max(num2, 0.001f);
		controller.circleInnerRadius = num3;
		controller.scanPercent = scanPercent;
		controller.SetProps();
	}

	private static void UpdateRectangleInternal(EarlyWarningController controller, float rectangeHeight, float rectangeWidth, SkillEarlyWaringBehaviorData.RectangeScaleType scaleType, ConfigMyCurve scanCurve, ConfigMyCurve scaleCurve, float timePercent)
	{
		float num = rectangeHeight;
		float num2 = rectangeWidth;
		float scanPercent = scanCurve.Evaluate(timePercent);
		switch (scaleType)
		{
		case SkillEarlyWaringBehaviorData.RectangeScaleType.Whole:
		{
			float num3 = scaleCurve.Evaluate(timePercent);
			num *= num3;
			num2 *= num3;
			controller.singleDir = false;
			break;
		}
		case SkillEarlyWaringBehaviorData.RectangeScaleType.OneWay:
			num *= scaleCurve.Evaluate(timePercent);
			controller.singleDir = true;
			break;
		}
		controller.warningType = SkillEarlyWaringBehaviorData.EarlyWaringType.CommonRectange;
		controller.rectangleHeight = num;
		controller.rectangleWidth = num2;
		controller.scanPercent = scanPercent;
		controller.SetProps();
	}
}
