using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using KinematicCharacterController;
using UnityEngine;

namespace CSnap.Client;

public class DriftPlatformEntityActor4Client : TPSBaseEntityActorClient, IMoverController, IViewExtend, IGameObjectOperate
{
	private CombatActorDriftPlatform mCombatActor;

	private PhysicsMover mPhysicsMover;

	public Transform modelRoot;

	public Transform logicRoot;

	private PoolService mPoolService;

	private GameObject mCheckGameObject;

	protected override void OnInit(World _world, Entity _ownerEntity)
	{
		base.OnInit(_world, _ownerEntity);
		mCombatActor = PawnUtil.GetCombatActor<CombatActorDriftPlatform>(_ownerEntity);
		InitCheckGameObject();
		InitPhysicsMover();
	}

	protected override void OnShutdown()
	{
		if (mCombatActor != null)
		{
			ClearMover();
			ReleaseCheckGameObject();
			base.OnShutdown();
			mCombatActor = null;
		}
	}

	private void InitPhysicsMover()
	{
		if ((object)mPhysicsMover == null)
		{
			mPhysicsMover = mCheckGameObject?.GetComponentInChildren<PhysicsMover>();
		}
		if (!(null == mPhysicsMover))
		{
			mPhysicsMover.MoverController = this;
			TransformPositionComponent component = OwnerEntity.GetComponent<TransformPositionComponent, Game>();
			if (component != null)
			{
				SetPhysicMoverPos(component.LogicPosition);
			}
			logicRoot = mPhysicsMover.transform;
			modelRoot = mPhysicsMover.transform.GetChild(0);
			mPhysicsMover.enabled = true;
		}
	}

	public void ClearMover()
	{
		if (!(null == mPhysicsMover))
		{
			mPhysicsMover.enabled = false;
			mPhysicsMover.MoverController = null;
			mPhysicsMover = null;
		}
	}

	public void ClearMoverById(uint ownerEntityId = 0u)
	{
		if (ownerEntityId == OwnerEntity.ID)
		{
			ClearMover();
		}
	}

	private void SetPhysicMoverPos(float3 _pos)
	{
		if (!(null == mPhysicsMover) && mPhysicsMover.enabled)
		{
			mPhysicsMover.SetPosition(_pos.ToVector3());
		}
	}

	public void UpdateMovement(out Vector3 goalPosition, out Quaternion goalRotation, float deltaTime)
	{
		goalPosition = Vector3.zero;
		goalRotation = Quaternion.identity;
		if (!(null == mPhysicsMover))
		{
			TransformPositionComponent component = OwnerEntity.GetComponent<TransformPositionComponent>();
			if (component != null)
			{
				goalPosition = component.LogicPosition.ToVector3();
			}
			TransformRotationComponent component2 = OwnerEntity.GetComponent<TransformRotationComponent, Game>();
			if (component2 != null)
			{
				goalRotation = component2.LogicRotation.ToQuaternion();
			}
		}
	}

	public override void SetRotationEuler(float3 rotation)
	{
		SetRotation(rotation.ToQuaternion().ToQuaternion());
	}

	public override void SetPosition(float3 position)
	{
		base.SetPosition(position);
		SetAvatarPosition(position);
	}

	public override void SetAvatarPosition(float3 position)
	{
		if (modelRoot != null)
		{
			modelRoot.position = position.ToVector3();
		}
	}

	public override float3 GetAvatarPosition()
	{
		if (modelRoot != null)
		{
			return modelRoot.position.ToFloat3();
		}
		return base.GetPosition();
	}

	public override void SetRotation(quaternion rotation)
	{
		TransformRotationComponent component = OwnerEntity.GetComponent<TransformRotationComponent, Game>();
		if (component != null)
		{
			component.LogicRotation = rotation.ToEular();
		}
		base.SetRotation(rotation);
	}

	public override float3 GetPosition()
	{
		return CachedTransform.position.ToFloat3();
	}

	public override float3 GetRotationEuler()
	{
		return transform.rotation.eulerAngles.ToFloat3();
	}

	public override quaternion GetRotation()
	{
		return transform.rotation.ToQuaternion();
	}

	private void InitCheckGameObject()
	{
		mPoolService = World.GetService<IService>("NewPoolService") as PoolService;
		InitTransInfo();
		CreateCheckGameObject(mCombatActor.GetInstanceXls().ClientResPath);
		SetupBoundingSphere();
	}

	private void InitTransInfo()
	{
		Transform transform = base.transform;
		TransformPositionComponent component = OwnerEntity.GetComponent<TransformPositionComponent>();
		transform.position = component.LogicPosition.ToVector3();
		TransformRotationComponent component2 = OwnerEntity.GetComponent<TransformRotationComponent>();
		transform.rotation = Quaternion.Euler(component2.LogicRotation.ToVector3());
		transform.localScale = mCombatActor.GetLogicScale().ToVector3();
	}

	public void CreateCheckGameObject(string _resPath)
	{
		ReleaseCheckGameObject();
		if (!string.IsNullOrEmpty(_resPath))
		{
			mCheckGameObject = mPoolService.GetDefault().Spawn(_resPath, gameObject.transform).GetGameObject();
			if (!(null == mCheckGameObject))
			{
				Transform transform = mCheckGameObject.transform;
				transform.localPosition = Vector3.zero;
				transform.localEulerAngles = Vector3.zero;
				mCheckGameObject.GetComponentInChildren<ColliderActorBinder>()?.BindColliderToEntityActor(this);
			}
		}
	}

	public void SetPrefabSilence(bool _silence)
	{
	}

	private void ReleaseCheckGameObject()
	{
		if (!(null == mCheckGameObject))
		{
			ColliderActorBinder componentInChildren = mCheckGameObject.GetComponentInChildren<ColliderActorBinder>();
			if (null != componentInChildren)
			{
				componentInChildren.UnBindColliderToEntityActor();
			}
			mPoolService.GetDefault()?.Release(mCheckGameObject);
			mCheckGameObject = null;
		}
	}

	public GameObject GetByName(string name = "")
	{
		return transform.gameObject;
	}

	public GameObject GetLogicGameObject()
	{
		return GetByName("MainMesh");
	}

	public int GetGameObjectInstanceID()
	{
		return GetInstanceID();
	}

	public Transform GetTransformSocket(string socketName)
	{
		return transform;
	}

	public void PlayAnim(string _anim, float progress)
	{
	}

	public HashSet<uint> GetEnemyEntitiesInFrustum()
	{
		return null;
	}

	public void SetEnemyEntitiesInFrustum(HashSet<uint> entities)
	{
	}

	public void AddEnemyEntitiesInFrustum(uint entityId)
	{
		throw new NotImplementedException();
	}

	public bool IsMeshLoadComplete()
	{
		return true;
	}
}
