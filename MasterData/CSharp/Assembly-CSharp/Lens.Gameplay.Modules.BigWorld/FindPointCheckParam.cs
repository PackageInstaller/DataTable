using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FindPointCheckParam : IClass
{
	public delegate Vector3 PlacePointIterationDelegate(FindPointCheckParam param, int iterationCount);

	public FindPointCheckType checkType;

	public Vector3 startPoint;

	public Vector3 placePoint;

	public Vector3 targetPoint;

	public EntityHandle entity;

	public bool checkWalkable;

	public bool allowMTD;

	public float checkGroundDistance;

	public float groundOffsetY;

	public Collider collider;

	public Vector3 colliderCenter;

	public Quaternion rotation;

	public float scale = 1f;

	public float capsuleRadius;

	public float capsuleHeight;

	public EColliderDefinitionType colliderType;

	public EColliderDefinitionType checkGroundColliderType;

	public EColliderDefinitionType colliderObstructionType;

	public float maxHeightDiff;

	public float checkAirWallRadius;

	public float iterationRatio;

	public int iterationMaxCount;

	public float limitWaterDepth;

	public float waterSurfaceOffsetY;

	public float airOffsetY;

	public bool useCustomConnectivityCenter;

	public Vector3 connectivityCenter;

	public List<ControlProperty.EMoveType> moveTypePriority = new List<ControlProperty.EMoveType>();

	public PlacePointIterationDelegate placePointIterationDelegate;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		checkType = FindPointCheckType.None;
		entity = null;
		collider = null;
		checkWalkable = false;
		colliderCenter = Vector3.zero;
		targetPoint = Vector3.zero;
		placePoint = Vector3.zero;
		startPoint = Vector3.zero;
		checkGroundColliderType = EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain;
		colliderType = EColliderDefinitionType.Default;
		colliderObstructionType = EColliderDefinitionType.BigPet | EColliderDefinitionType.BigObstacle | EColliderDefinitionType.Terrain | EColliderDefinitionType.Wall;
		checkGroundDistance = 0f;
		maxHeightDiff = 0f;
		iterationRatio = 0f;
		iterationMaxCount = 0;
		capsuleHeight = 0f;
		capsuleRadius = 0f;
		limitWaterDepth = 0f;
		placePointIterationDelegate = null;
		moveTypePriority.Clear();
		useCustomConnectivityCenter = false;
	}
}
