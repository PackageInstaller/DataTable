using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class FindPointUtility
{
	public static FindPointCheckParam CreateFindPointParam(Vector3 startPoint, Vector3 placePoint, CapsuleCollider collider, float limitWaterDepth = 0f, EColliderDefinitionType colliderType = EColliderDefinitionType.Default, float iterationRatio = 0.1f, int iterationMaxCount = 6, Quaternion rotation = default(Quaternion), float scale = 1f, bool allowMTD = true)
	{
		FindPointCheckParam findPointCheckParam = ClassManager.Get<FindPointCheckParam>();
		findPointCheckParam.checkType = FindPointCheckType.CheckSpatial;
		findPointCheckParam.allowMTD = allowMTD;
		findPointCheckParam.colliderCenter = collider.center;
		findPointCheckParam.capsuleHeight = collider.height;
		findPointCheckParam.capsuleRadius = collider.radius;
		findPointCheckParam.placePoint = placePoint;
		findPointCheckParam.startPoint = startPoint;
		findPointCheckParam.collider = collider;
		findPointCheckParam.colliderType = colliderType;
		findPointCheckParam.limitWaterDepth = limitWaterDepth;
		findPointCheckParam.iterationRatio = iterationRatio;
		findPointCheckParam.iterationMaxCount = iterationMaxCount;
		findPointCheckParam.rotation = rotation;
		findPointCheckParam.scale = scale;
		return findPointCheckParam;
	}

	public static FindPointCheckParam CreateFindPointParam(Vector3 startPoint, Vector3 placePoint, Vector3 colliderCenter, float capsuleHeight, float capsuleRadius, float limitWaterDepth = 0f, EColliderDefinitionType colliderType = EColliderDefinitionType.Default, float iterationRatio = 0.1f, int iterationMaxCount = 6, Quaternion rotation = default(Quaternion), float scale = 1f, bool allowMTD = true)
	{
		FindPointCheckParam findPointCheckParam = ClassManager.Get<FindPointCheckParam>();
		findPointCheckParam.checkType = FindPointCheckType.CheckSpatial;
		findPointCheckParam.allowMTD = allowMTD;
		findPointCheckParam.colliderCenter = colliderCenter;
		findPointCheckParam.capsuleHeight = capsuleHeight;
		findPointCheckParam.capsuleRadius = capsuleRadius;
		findPointCheckParam.placePoint = placePoint;
		findPointCheckParam.startPoint = startPoint;
		findPointCheckParam.colliderType = colliderType;
		findPointCheckParam.limitWaterDepth = limitWaterDepth;
		findPointCheckParam.iterationRatio = iterationRatio;
		findPointCheckParam.iterationMaxCount = iterationMaxCount;
		findPointCheckParam.rotation = rotation;
		findPointCheckParam.scale = scale;
		return findPointCheckParam;
	}

	public static FindPointCheckParam CreateFindPointParam(Vector3 startPoint, Vector3 placePoint, CapsuleCollider collider, Vector3 colliderCenter, float capsuleHeight, float capsuleRadius, float limitWaterDepth = 0f, EColliderDefinitionType colliderType = EColliderDefinitionType.Default, float iterationRatio = 0.1f, int iterationMaxCount = 6, Quaternion rotation = default(Quaternion), float scale = 1f, bool allowMTD = true)
	{
		FindPointCheckParam findPointCheckParam = ClassManager.Get<FindPointCheckParam>();
		findPointCheckParam.checkType = FindPointCheckType.CheckSpatial;
		findPointCheckParam.allowMTD = allowMTD;
		findPointCheckParam.collider = collider;
		findPointCheckParam.colliderCenter = colliderCenter;
		findPointCheckParam.capsuleHeight = capsuleHeight;
		findPointCheckParam.capsuleRadius = capsuleRadius;
		findPointCheckParam.placePoint = placePoint;
		findPointCheckParam.startPoint = startPoint;
		findPointCheckParam.colliderType = colliderType;
		findPointCheckParam.limitWaterDepth = limitWaterDepth;
		findPointCheckParam.iterationRatio = iterationRatio;
		findPointCheckParam.iterationMaxCount = iterationMaxCount;
		findPointCheckParam.rotation = rotation;
		findPointCheckParam.scale = scale;
		return findPointCheckParam;
	}

	public static void SetCheckGroundInfo(this FindPointCheckParam param, float checkGroundDistance, EColliderDefinitionType colliderType = EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall, float offsetY = 0f)
	{
		param.checkType |= FindPointCheckType.CheckGround;
		param.checkGroundDistance = checkGroundDistance;
		param.checkGroundColliderType = colliderType;
		param.groundOffsetY = offsetY;
		param.moveTypePriority.Add(ControlProperty.EMoveType.Ground);
	}

	public static void SetCheckGroundInfo(this FindPointCheckParam param, float checkGroundDistance, bool checkWalkable, EntityHandle entity, EColliderDefinitionType colliderType = EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall, float offsetY = 0f)
	{
		param.checkType |= FindPointCheckType.CheckGround;
		param.checkGroundDistance = checkGroundDistance;
		param.checkWalkable = checkWalkable;
		param.checkGroundColliderType = colliderType;
		param.entity = entity;
		param.groundOffsetY = offsetY;
		param.moveTypePriority.Add(ControlProperty.EMoveType.Ground);
	}

	public static void SetCheckWaterSurfaceInfo(this FindPointCheckParam param, float offsetY = 0f)
	{
		param.checkType |= FindPointCheckType.CheckWaterSurface;
		param.waterSurfaceOffsetY = offsetY;
		param.moveTypePriority.Add(ControlProperty.EMoveType.WaterSurface);
	}

	public static void SetCheckAirInfo(this FindPointCheckParam param, float offsetY = 0f)
	{
		param.checkType |= FindPointCheckType.CheckAir;
		param.airOffsetY = offsetY;
		param.moveTypePriority.Add(ControlProperty.EMoveType.Air);
	}

	public static void SetCheckConnectivityInfo(this FindPointCheckParam param, Vector3 targetPos, EColliderDefinitionType colliderObstructionType = EColliderDefinitionType.BigPet | EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall)
	{
		param.checkType |= FindPointCheckType.CheckConnectivity;
		param.targetPoint = targetPos;
		param.colliderObstructionType = colliderObstructionType;
	}

	public static void SetCheckHeightDifferenceInfo(this FindPointCheckParam param, Vector3 targetPos, float maxHeightDiff)
	{
		param.checkType |= FindPointCheckType.CheckHeightDifference;
		param.targetPoint = targetPos;
		param.maxHeightDiff = maxHeightDiff;
	}

	public static void SetCheckNavigatePathInfo(this FindPointCheckParam param, Vector3 targetPos)
	{
		param.checkType |= FindPointCheckType.CheckNavigatePath;
		param.targetPoint = targetPos;
	}

	public static void SetCheckAirWall(this FindPointCheckParam param, float checkAirWallRadius)
	{
		param.checkType |= FindPointCheckType.CheckAirWall;
		param.checkAirWallRadius = checkAirWallRadius;
	}

	public static void SetPlacePointIterationDelegate(this FindPointCheckParam param, FindPointCheckParam.PlacePointIterationDelegate placePointIterationDelegate)
	{
		param.placePointIterationDelegate = placePointIterationDelegate;
	}

	public static void SetConnectivityCenter(this FindPointCheckParam param, CapsuleCollider capsuleCollider)
	{
		float a = capsuleCollider.radius * param.scale;
		float a2 = capsuleCollider.height * param.scale;
		Vector3 vector = new Vector3(param.colliderCenter.x, 0f, param.colliderCenter.z);
		vector.x *= param.scale;
		vector.z *= param.scale;
		a = Mathf.Max(a, 0f);
		a2 = Mathf.Max(a2, a * 2f);
		param.useCustomConnectivityCenter = true;
		param.connectivityCenter = a2 * 0.5f * Vector3.up + param.rotation * vector;
	}
}
