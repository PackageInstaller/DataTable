using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.Client;

public class CameraSideHandler : EntityActorLogicSocket
{
	private Transform m_WorldCameraSocketTS;

	[Header("当前准星射线与障碍物距离")]
	public float updateCrosshairRaycastDistanceCurrentSide = 2f;

	[Header("另一侧准星射线与障碍物距离")]
	public float updateCrosshairRaycastDistanceAnotherSide = 3f;

	[Header("当前准星射线延伸距离,配几条就多发射几次")]
	public List<Vector3> currentSideExtensionPosList = new List<Vector3>();

	[Header("另一侧准星射线延伸距离,配几条就多发射几次")]
	public List<Vector3> anotherSideExtensionPosList = new List<Vector3>();

	[Header("瞄准点距离上下限")]
	public Vector2 clampDistance;

	[Header("【仅限Aim】目标相机Side（会进行平滑）")]
	[Range(0f, 1f)]
	public int targetCameraSide = 1;

	[FormerlySerializedAs("cameraSide")]
	[Header("【仅限Aim】实际相机Side（会进行平滑）")]
	[Range(0f, 1f)]
	public float currentCameraSide = 1f;

	private bool lastFrameIsAdsState;

	public AnimationCurve CameraLerpCurveOnEnterADS = new AnimationCurve();

	public AnimationCurve NormalCameraLerpCurve = new AnimationCurve();

	private float moveStartTime;

	private float lastCameraSide;

	private bool isEnterOrExitADS;

	private List<Ray> _leftRays;

	private List<Ray> _rightRays;

	private static List<ImpactInfo> _impactInfos = new List<ImpactInfo>(5);

	private static ImpactInfo _impactInfo;

	private Vector3 firstStartPos;

	private Vector3 firstEndPos;

	private static int CameraTraceFlag => PhysicsLayerDefine.GetEnvironmentCheckAllFlag();

	protected override void OnInit()
	{
		GetCameraEntity();
		GetCameraSocket();
	}

	protected override void OnShutDown()
	{
	}

	protected override void OnMonoUpdate(float dt)
	{
		if (IsCameraOwnerEntity())
		{
			if (Entity != null && Entity.GetComponent<PlayerAimViewComponent, Game>().RelativeCameraAimPoint.Equals(float3.zero))
			{
				GetAimPoint();
			}
			UpdateCameraSide();
		}
	}

	private bool IsCameraOwnerEntity()
	{
		if (Entity == null)
		{
			return false;
		}
		return CameraUtil.IsCameraOwnerEntity(World, Entity.ID);
	}

	private void UpdateCameraSide()
	{
		bool flag = WeaponStateUtil.WeaponStateIsRaisingGun(PawnUtil.GetCurrentWeaponEntity(Entity, World));
		isEnterOrExitADS = flag != lastFrameIsAdsState;
		if (flag)
		{
			if (UpdateCrosshairRayCast())
			{
				StartCameraSideLerp();
			}
		}
		else if (targetCameraSide != 1)
		{
			targetCameraSide = 1;
			StartCameraSideLerp();
		}
		if (moveStartTime > 0f)
		{
			LerpCameraSide();
		}
		lastFrameIsAdsState = flag;
	}

	private void UpdateCameraInfo(out float currentCameraDistance, out float3 leftSideTrackedObjectOffset, out float3 rightSideTrackedObjectOffset)
	{
		leftSideTrackedObjectOffset = (rightSideTrackedObjectOffset = float3.zero);
		currentCameraDistance = 0f;
		Entity cameraEntity = GetCameraEntity();
		if (cameraEntity == null)
		{
			Debug.Log($"{World} CameraEntity不存在");
			return;
		}
		CameraInfoComponent component = cameraEntity.GetComponent<CameraInfoComponent, Game>();
		if (component != null)
		{
			rightSideTrackedObjectOffset = component.TrackedObjectOffset;
			leftSideTrackedObjectOffset = new float3(-1f * rightSideTrackedObjectOffset.x, rightSideTrackedObjectOffset.y, rightSideTrackedObjectOffset.z);
			currentCameraDistance = component.CameraDistance;
		}
	}

	private bool GetCameraIsOnLeftSide()
	{
		return currentCameraSide < 0.5f;
	}

	private void StartCameraSideLerp()
	{
		moveStartTime = Time.time;
		lastCameraSide = currentCameraSide;
		GetAimPoint();
	}

	private void GetAimPoint()
	{
		float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(World);
		CameraUtil.GetAimPoint(World, Entity, clampDistance.ToFloat2(), CameraTraceFlag, worldCameraPosition, ref _impactInfo);
	}

	private void LerpCameraSide()
	{
		if (currentCameraSide.Equals(targetCameraSide))
		{
			moveStartTime = 0f;
			lastCameraSide = currentCameraSide;
			isEnterOrExitADS = false;
			return;
		}
		AnimationCurve animationCurve = (isEnterOrExitADS ? CameraLerpCurveOnEnterADS : NormalCameraLerpCurve);
		float time = Time.time - moveStartTime;
		float t = animationCurve.Evaluate(time);
		currentCameraSide = Mathf.Lerp(lastCameraSide, targetCameraSide, t);
		CameraControllerComponent component = Entity.GetComponent<CameraControllerComponent, Game>();
		if (component != null)
		{
			component.CameraSide = currentCameraSide;
		}
	}

	private void OnDrawGizmos()
	{
	}

	private bool UpdateCrosshairRayCast()
	{
		List<Ray> list = CollectionPool<List<Ray>, Ray>.Get();
		List<Ray> list2 = CollectionPool<List<Ray>, Ray>.Get();
		Quaternion logicRotation = GetLogicRotation();
		bool cameraIsOnLeftSide = GetCameraIsOnLeftSide();
		UnityPhysicsService service = World.GetService<UnityPhysicsService>(EServiceType.PhysicsService);
		GetSupposedCameraPosition(cameraIsOnLeftSide, logicRotation, out var cameraDistanceOffset, out var currentSideSupposedCameraPositions, out var anotherSideSupposedCameraPositions);
		CheckSupposedCameraPosition(service, cameraDistanceOffset, ref anotherSideSupposedCameraPositions);
		int num = targetCameraSide;
		for (int i = 0; i < currentSideSupposedCameraPositions.Count; i++)
		{
			Vector3 origin = currentSideSupposedCameraPositions.get_Item(i);
			Ray item = new Ray(origin, logicRotation * Vector3.forward);
			list.Add(item);
		}
		for (int j = 0; j < anotherSideSupposedCameraPositions.Count; j++)
		{
			Vector3 origin2 = anotherSideSupposedCameraPositions.get_Item(j);
			Ray item2 = new Ray(origin2, logicRotation * Vector3.forward);
			list2.Add(item2);
		}
		bool flag = true;
		bool flag2 = true;
		float distance = (cameraIsOnLeftSide ? updateCrosshairRaycastDistanceCurrentSide : updateCrosshairRaycastDistanceAnotherSide);
		float distance2 = ((!cameraIsOnLeftSide) ? updateCrosshairRaycastDistanceCurrentSide : updateCrosshairRaycastDistanceAnotherSide);
		_leftRays = (cameraIsOnLeftSide ? list : list2);
		_rightRays = ((!cameraIsOnLeftSide) ? list : list2);
		CollectionPool<List<Ray>, Ray>.Release(list);
		CollectionPool<List<Ray>, Ray>.Release(list2);
		CollectionPool<List<Vector3>, Vector3>.Release(currentSideSupposedCameraPositions);
		CollectionPool<List<Vector3>, Vector3>.Release(anotherSideSupposedCameraPositions);
		for (int k = 0; k < _leftRays.Count; k++)
		{
			Ray ray = _leftRays.get_Item(k);
			if (service.OverlapSphereNonAlloc(World, ray.origin.ToFloat3(), 0.001f, CameraTraceFlag, ref _impactInfos, 2) <= 0)
			{
				flag &= service.SingleLineCheck(World, ray.origin.ToFloat3(), ray.direction.ToFloat3(), distance, CameraTraceFlag, ref _impactInfo);
				if (!flag)
				{
					break;
				}
			}
		}
		for (int l = 0; l < _rightRays.Count; l++)
		{
			Ray ray2 = _rightRays.get_Item(l);
			if (service.OverlapSphereNonAlloc(World, ray2.origin.ToFloat3(), 0.001f, CameraTraceFlag, ref _impactInfos, 2) <= 0)
			{
				flag2 &= service.SingleLineCheck(World, ray2.origin.ToFloat3(), ray2.direction.ToFloat3(), distance2, CameraTraceFlag, ref _impactInfo);
				if (!flag2)
				{
					break;
				}
			}
		}
		if (flag && !flag2)
		{
			targetCameraSide = 1;
		}
		else if (!flag & flag2)
		{
			targetCameraSide = 0;
		}
		return !Mathf.Approximately(num, targetCameraSide);
	}

	private void CheckSupposedCameraPosition(UnityPhysicsService physicsService, Vector3 cameraDistanceOffset, ref List<Vector3> supposedCameraPosition)
	{
		if (supposedCameraPosition.Count < 1)
		{
			return;
		}
		Vector3 position = m_WorldCameraSocketTS.position;
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < supposedCameraPosition.Count; i++)
		{
			if (i == 0)
			{
				if (!physicsService.SingleLineCheck(World, position.ToFloat3(), supposedCameraPosition.get_Item(i).ToFloat3(), CameraTraceFlag, ref _impactInfo))
				{
					break;
				}
				firstStartPos = position;
				firstEndPos = supposedCameraPosition.get_Item(i);
				vector = _impactInfo.HitLocation.ToVector3() - supposedCameraPosition.get_Item(i);
				supposedCameraPosition.set_Item(i, _impactInfo.HitLocation.ToVector3());
			}
			else
			{
				supposedCameraPosition.get_Item(i) += vector;
			}
		}
	}

	private void GetSupposedCameraPosition(bool isLeftSide, Quaternion targetRotation, out Vector3 cameraDistanceOffset, out List<Vector3> currentSideSupposedCameraPositions, out List<Vector3> anotherSideSupposedCameraPositions)
	{
		UpdateCameraInfo(out var currentCameraDistance, out var leftSideTrackedObjectOffset, out var rightSideTrackedObjectOffset);
		Vector3 vector = targetRotation * Vector3.forward * currentCameraDistance;
		currentSideSupposedCameraPositions = CollectionPool<List<Vector3>, Vector3>.Get();
		anotherSideSupposedCameraPositions = CollectionPool<List<Vector3>, Vector3>.Get();
		cameraDistanceOffset = Vector3.zero;
		if (m_WorldCameraSocketTS == null)
		{
			Debug.Log("m_WorldCameraSocketTS不存在！");
			return;
		}
		Vector3 position = m_WorldCameraSocketTS.position;
		cameraDistanceOffset = targetRotation * Vector3.forward * -1f * currentCameraDistance;
		float3 v = (isLeftSide ? leftSideTrackedObjectOffset : rightSideTrackedObjectOffset);
		float3 v2 = ((!isLeftSide) ? leftSideTrackedObjectOffset : rightSideTrackedObjectOffset);
		for (int i = 0; i < currentSideExtensionPosList.Count; i++)
		{
			Vector3 vector2 = currentSideExtensionPosList.get_Item(i);
			if (isLeftSide && vector2.x > 0f)
			{
				vector2.x *= -1f;
			}
			else if (!isLeftSide && vector2.x < 0f)
			{
				vector2.x *= -1f;
			}
			Vector3 vector3 = targetRotation * (v.ToVector3() + vector2);
			Vector3 item = position + cameraDistanceOffset + vector3 + vector;
			currentSideSupposedCameraPositions.Add(item);
		}
		for (int j = 0; j < anotherSideExtensionPosList.Count; j++)
		{
			Vector3 vector4 = anotherSideExtensionPosList.get_Item(j);
			if (isLeftSide && vector4.x < 0f)
			{
				vector4.x *= -1f;
			}
			else if (!isLeftSide && vector4.x > 0f)
			{
				vector4.x *= -1f;
			}
			Vector3 vector5 = targetRotation * (v2.ToVector3() + vector4);
			Vector3 item2 = position + cameraDistanceOffset + vector5 + vector;
			anotherSideSupposedCameraPositions.Add(item2);
		}
	}

	private Quaternion GetLogicRotation()
	{
		return Entity.GetComponent<PlayerAimViewComponent, Game>().LogicAimRotation.ToQuaternion();
	}

	private Entity GetCameraEntity()
	{
		if (World == null)
		{
			return null;
		}
		FastToolComponent singletonComponent = World.GetSingletonComponent<FastToolComponent>();
		if (singletonComponent == null)
		{
			return null;
		}
		return World.GetEntity(singletonComponent.CameraEntityId);
	}

	private void GetCameraSocket()
	{
		if (EntityActor is ICameraHandler cameraHandler)
		{
			m_WorldCameraSocketTS = cameraHandler.WorldCameraSocketTS.transform;
		}
	}
}
