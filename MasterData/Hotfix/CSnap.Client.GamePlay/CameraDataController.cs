using System;
using CSnap.Client;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

public class CameraDataController : ICameraDataController
{
	private readonly Vector3 _defaultTrackedObjectOffset = new Vector3(0f, 0.3f, 0f);

	private Action _updateOwnerInfo;

	private static ImpactInfo _impactInfo;

	public World World { get; set; }

	public Entity Entity { get; set; }

	public CameraData CameraData { get; set; }

	public LayerMask CameraColliderAgainst { get; set; }

	public EntityInfo4Camera OwnerInfo { get; set; }

	public CameraEffectState EffectState { get; set; }

	Action ICameraDataController.UpdateOwnerInfo
	{
		get
		{
			return _updateOwnerInfo;
		}
		set
		{
			_updateOwnerInfo = value;
		}
	}

	public static int CameraTraceFlag => PhysicsLayerDefine.GetAimPointCheckFlag();

	public CameraDataController(World world, Entity entity, LayerMask cameraColliderAgainst)
	{
		World = world;
		Entity = entity;
		CameraColliderAgainst = cameraColliderAgainst;
		CameraData = new CameraData();
		EffectState = default;
		OwnerInfo = new EntityInfo4Camera();
	}

	public Vector3 GetReferenceLookAtOffset()
	{
		return OwnerInfo.Rotation * _defaultTrackedObjectOffset;
	}

	public void GetAimPoint(Vector3 cameraPos, Vector2 clampDistance)
	{
		CameraUtil.GetAimPoint(World, Entity, clampDistance.ToFloat2(), CameraTraceFlag, cameraPos.ToFloat3(), ref _impactInfo);
	}

	public Quaternion UpdateLogicRotation(Vector3 cameraPos)
	{
		Quaternion quaternion2 = CameraUtil.UpdateLogicRotation(World, Entity, cameraPos).ToQuaternion();
		OwnerInfo.Rotation = quaternion2;
		return quaternion2;
	}

	public Quaternion GetLockTargetRotation(Vector3 cameraPos)
	{
		if (World != null && Entity != null)
		{
			PlayerAimViewComponent component = Entity.GetComponent<PlayerAimViewComponent, Game>();
			if (component != null && component.KeepAimAt)
			{
				Quaternion result = Quaternion.LookRotation((component.KeepAimAtPosition.ToVector3() - cameraPos).normalized);
				float curCrosshairScale = 0f;
				Entity entity = PawnUtil.LocalRoleEntity(World);
				if (entity != null)
				{
					result = Quaternion.Euler(CameraUtil.GetWeaponAdjustCameraRotation(World, entity, result.eulerAngles.ToFloat3(), ref curCrosshairScale).ToVector3());
				}
				return result;
			}
		}
		return Quaternion.identity;
	}
}
