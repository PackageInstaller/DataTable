using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class WeaponAnimationDataSocket : EntityActorLogicSocket, IWeaponAnimData
{
	public Transform entityRoot;

	public List<WeaponAnimationController> weaponAnimationControllers;

	protected override void OnInit()
	{
		if (entityRoot == null)
		{
			entityRoot = CachedTransform;
		}
		weaponAnimationControllers = null;
		WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket = EntityActor.FindLogicSocket<WeaponMeshLoaderLogicSocket>();
		if (weaponMeshLoaderLogicSocket != null)
		{
			if (weaponMeshLoaderLogicSocket.LoadComplete)
			{
				TryInit(weaponMeshLoaderLogicSocket);
			}
			else
			{
				weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack = (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)Delegate.Combine(weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack, new MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback(OnLoadComplete));
			}
		}
	}

	private void OnLoadComplete(List<MeshLoaderContainer> meshLoaderContainers)
	{
		if (!(EntityActor == null))
		{
			WeaponMeshLoaderLogicSocket weaponMeshLoaderLogicSocket = EntityActor.FindLogicSocket<WeaponMeshLoaderLogicSocket>();
			if (weaponMeshLoaderLogicSocket != null)
			{
				weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack = (MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback)Delegate.Remove(weaponMeshLoaderLogicSocket.MeshLoadCompleteCallBack, new MultiMeshLoaderLogicSocket.MultiMeshLoadCompleteCallback(OnLoadComplete));
				TryInit(weaponMeshLoaderLogicSocket);
			}
		}
	}

	private void TryInit(WeaponMeshLoaderLogicSocket meshLoaderLogicSocket)
	{
		weaponAnimationControllers = new List<WeaponAnimationController>();
		foreach (GameObject avatarMesh in meshLoaderLogicSocket.AvatarMeshes)
		{
			WeaponAnimationController componentInChildren = avatarMesh.GetComponentInChildren<WeaponAnimationController>();
			if (componentInChildren != null)
			{
				weaponAnimationControllers.Add(componentInChildren);
				componentInChildren.InitBySocket(World, Entity, this);
				componentInChildren.OnStart();
			}
		}
		_ = weaponAnimationControllers;
	}

	protected override void OnShutDown()
	{
		weaponAnimationControllers = null;
	}

	public void OnAnimationUpdate(float deltaTime, bool lowUpdateRateEnabled = false)
	{
		foreach (WeaponAnimationController weaponAnimationController in weaponAnimationControllers)
		{
			weaponAnimationController.OnMonoUpdate(deltaTime);
		}
	}

	public bool GetIsFireState()
	{
		return WeaponStateUtil.GetWeaponIsFireState(Entity);
	}

	public bool GetIsOverheatState()
	{
		BaseCombatActorComponent baseCombatActorComponent = Entity?.GetComponent<BaseCombatActorComponent, Game>();
		if (baseCombatActorComponent == null)
		{
			return false;
		}
		if (!(baseCombatActorComponent.BaseCombatActor is CombatActorWeapon combatActorWeapon))
		{
			return false;
		}
		if (combatActorWeapon.GetWeaponAdditionOverheatComponent() == null)
		{
			return false;
		}
		return WeaponStateUtil.GetIsOverheatState(Entity);
	}

	public int GetCurKillStreak()
	{
		WeaponCurrentStateComponent component = Entity.GetComponent<WeaponCurrentStateComponent, Game>();
		if (component != null)
		{
			Entity entity = World.GetEntity(component.OwnerEntityID);
			if (entity != null)
			{
				RoleAvatarInfoComponent component2 = entity.GetComponent<RoleAvatarInfoComponent, Game>();
				if (component2 != null)
				{
					Entity entity2 = World.GetEntity(component2.PlayerEntityId);
					if (entity2 != null)
					{
						return (int)entity2.GetComponent<PlayerKillStreakComponent, Game>().CurKillStreak;
					}
				}
			}
		}
		return 0;
	}
}
