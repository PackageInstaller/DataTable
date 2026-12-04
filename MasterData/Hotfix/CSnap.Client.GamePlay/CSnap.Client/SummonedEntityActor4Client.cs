using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class SummonedEntityActor4Client : TPSBasePawnEntityActor, IBeAttackAble, IController, IViewExtend
{
	private SummonedControllerLogicSocket mControllerImpl;

	public CombatActor CombatActor => OwnerEntity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor;

	public CombatActorSummoned CombatActorSummoned => CombatActor as CombatActorSummoned;

	public SummonedControllerLogicSocket ControllerImpl
	{
		get
		{
			if (null == mControllerImpl)
			{
				mControllerImpl = FindLogicSocket<SummonedControllerLogicSocket>();
			}
			return mControllerImpl;
		}
	}

	public bool HasFocus => ControllerImpl.HasFocus;

	protected override void OnInit(World _world, Entity _entity)
	{
		BeforeCombatActorInitialize();
		base.OnInit(_world, _entity);
		AfterCombatActorInitialize();
		OnInitEnd();
	}

	private void BeforeCombatActorInitialize()
	{
	}

	private void AfterCombatActorInitialize()
	{
		CombatActorSummoned combatActorSummoned = CombatActorSummoned;
		combatActorSummoned.OnDeath = (CombatActorSummoned.DeathDelegate)(object)Delegate.Combine((Delegate)(object)combatActorSummoned.OnDeath, (Delegate)(object)new CombatActorSummoned.DeathDelegate(CombatActorCallBack_OnDeath));
		CombatActorSummoned combatActorSummoned2 = CombatActorSummoned;
		combatActorSummoned2.OnDestroy = (CombatActorSummoned.DestroyDelegate)(object)Delegate.Combine((Delegate)(object)combatActorSummoned2.OnDestroy, (Delegate)(object)new CombatActorSummoned.DestroyDelegate(CombatActorCallBack_OnDestroy));
		OwnerEntity.GetComponent<LifeTimingComponent>()?.OnRep_CreateTime.AddOnRepListener(OnCreateTimeChanged);
	}

	private void OnCreateTimeChanged(float oldvalue, float newvalue)
	{
		OwnerEntity.GetComponent<SubordinationComponent>();
		SubordinationUtil.OnSelfLifeTimingChanged(OwnerEntity);
	}

	private void CombatActorCallBack_OnDestroy()
	{
	}

	private void CombatActorCallBack_OnDeath()
	{
		OwnerEntity.GetComponent<LifeTimingComponent>()?.OnRep_CreateTime.RemoveOnRepListener(OnCreateTimeChanged);
		SubordinationComponent component = OwnerEntity.GetComponent<SubordinationComponent>();
		SubordinationUtil.RemoveEntityFromSubordination(OwnerEntity, component.SurbordinationEntity);
		SummonedInstanceIdComponent component2 = OwnerEntity.GetComponent<SummonedInstanceIdComponent>();
		if (!component2.MoveBindOther)
		{
			return;
		}
		Entity entity = World.GetEntity(component2.MoveBindOtherId);
		if (entity != null && PawnUtil.IsAlive(entity) && PawnUtil.CheckEntityType(entity, GameTagEnumExtend.BulletTag))
		{
			BulletDataComponent component3 = entity.GetComponent<BulletDataComponent>();
			if (component3 != null)
			{
				component3.bIsOtherLifeBinded = false;
				component3.bIsBindLifeEnd = true;
			}
		}
	}

	private void OnInitEnd()
	{
		SummonedInstanceIdComponent component = OwnerEntity.GetComponent<SummonedInstanceIdComponent>();
		if (component.MoveBindOther)
		{
			OwnerEntity.AddTag(19);
			Entity entity = World.GetEntity(component.MoveBindOtherId);
			if (entity != null)
			{
				entity.GetComponent<BulletDataComponent>().bIsOtherLifeBinded = true;
			}
		}
	}

	public override void OnTakenDamageActor(ApplyDamageInfo damageInfo)
	{
	}

	public override void OnTakenDamageActor_Client(ApplyDamageInfo damageInfo)
	{
	}

	public override void OnTakenPointDamageActor(ApplyPointDamageInfo pointDamageInfo)
	{
	}

	public override void OnTakenRadialDamageActor(ApplyRadialDamageInfo radialDamageInfo)
	{
	}

	public quaternion GetControlRotation()
	{
		return ControllerImpl.GetControlRotation();
	}

	public float3 GetFocalPoint()
	{
		return ControllerImpl.GetFocalPoint();
	}

	public AIRotationMode GetRotationMode()
	{
		return ControllerImpl.GetRotationMode();
	}

	public bool SetRotationMode(AIRotationMode newRotationMode)
	{
		return ControllerImpl.SetRotationMode(newRotationMode);
	}

	public void RestoreFocus()
	{
		ControllerImpl.RestoreFocus();
	}

	public void SetFocus(GameObject newFocusGO)
	{
		ControllerImpl.SetFocus(newFocusGO);
	}

	public void SetFocalPoint(float3 newFocus)
	{
		ControllerImpl.SetFocalPoint(newFocus);
	}

	public GameObject GetFocalGameObject()
	{
		return ControllerImpl.GetFocalGameObject();
	}

	public void ClearFocus()
	{
		ControllerImpl.ClearFocus();
	}

	public void ResetController()
	{
		ControllerImpl.ResetController();
	}

	public GameObject GetByName(string _name = "")
	{
		SummonedAvatarLoaderLogicSocket summonedAvatarLoaderLogicSocket = FindLogicSocket<SummonedAvatarLoaderLogicSocket>();
		if (null == summonedAvatarLoaderLogicSocket)
		{
			return null;
		}
		if (_name == "MainMesh")
		{
			return GetGameObjectByMainMeshName(summonedAvatarLoaderLogicSocket);
		}
		return GetGameObjectByDefault(summonedAvatarLoaderLogicSocket, _name);
	}

	private GameObject GetGameObjectByMainMeshName(SummonedAvatarLoaderLogicSocket _avatarLoaderLogicSocket)
	{
		GameObject avatarMesh = _avatarLoaderLogicSocket.AvatarMesh;
		if (null == avatarMesh)
		{
			return null;
		}
		Transform transform = avatarMesh.transform.Find("Model");
		if (!(null == transform))
		{
			return transform.gameObject;
		}
		return null;
	}

	private GameObject GetGameObjectByDefault(SummonedAvatarLoaderLogicSocket _avatarLoaderLogicSocket, string _name)
	{
		Transform transform = _avatarLoaderLogicSocket.FindTransformFromAvatarMesh(_name, 1);
		if (!transform)
		{
			return null;
		}
		return transform.gameObject;
	}

	public GameObject GetLogicGameObject()
	{
		return transform.gameObject;
	}

	public Transform GetLogicTransform()
	{
		return transform;
	}

	public int GetGameObjectInstanceID()
	{
		GameObject logicGameObject = GetLogicGameObject();
		if (!logicGameObject)
		{
			return 0;
		}
		return logicGameObject.GetInstanceID();
	}

	public Transform GetTransformSocket(string socketName)
	{
		SummonedAvatarLoaderLogicSocket summonedAvatarLoaderLogicSocket = FindLogicSocket<SummonedAvatarLoaderLogicSocket>();
		if (summonedAvatarLoaderLogicSocket == null)
		{
			return null;
		}
		return summonedAvatarLoaderLogicSocket.FindTransformFromAvatarMesh(socketName, 1);
	}

	public override void SetVisual(bool vlaue)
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
		return FindLogicSocket<SummonedAvatarLoaderLogicSocket>()?.LoadComplete ?? false;
	}
}
