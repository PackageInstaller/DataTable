using System;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class TurretAvatarLoaderLogicSocket : BaseMeshLoaderLogicSocket
{
	private Vector3 ModelScale = Vector3.zero;

	protected override void OnShutDown()
	{
		m_LoadComplete = false;
		m_MeshLoader?.ShutDown();
		m_MeshLoader = null;
	}

	protected override void OnInit()
	{
		TurretAvatarInfoComponent component = Entity.GetComponent<TurretAvatarInfoComponent, Game>();
		Turret turret = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbTurret.Get(component.UniqueID);
		string prefabPath = turret.PrefabPath;
		ModelScale = turret.Scale;
		m_MeshLoader = new BaseMeshLoader(Entity, World, prefabPath, m_DefaultMeshSocketTs, AsyncLoad);
		BaseMeshLoader meshLoader = m_MeshLoader;
		meshLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(meshLoader.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(OnAvatarMeshLoadComplete));
	}

	public override void BeginLoadMesh(uint entityID)
	{
		m_MeshLoader.BeginLoadMesh(entityID);
	}

	private void OnAvatarMeshLoadComplete(AssetLogicLoader loader)
	{
		base.OnMeshLoadComplete(loader);
		m_MeshLoader.AvatarMesh.transform.localPosition = Vector3.zero;
		m_MeshLoader.AvatarMesh.transform.localEulerAngles = Vector3.zero;
		m_DefaultMeshSocketTs.localScale = ModelScale;
		SocketAvatarColliderLogicSocket socketAvatarColliderLogicSocket = EntityActor.FindLogicSocket<SocketAvatarColliderLogicSocket>();
		socketAvatarColliderLogicSocket.OnMeshLoadComplete(loader);
		BindCollider(socketAvatarColliderLogicSocket, "SceneCapsuleCollider");
		BindCollider(socketAvatarColliderLogicSocket, "AimAssistBox");
		BindCollider(socketAvatarColliderLogicSocket, "AutoFireBox");
		(EntityActor as TurretEntityActor4Client)?.InitRegisterBDChange();
		(EntityActor as TurretEntityActor4Client)?.InitRegisterOnPassiveChange();
		EntityActor.FindLogicSocket<TurretAnimationLogicSocket>()?.OnMeshLoadComplete(loader);
	}

	private void BindCollider(SocketAvatarColliderLogicSocket socketAvatarColliderLogicSocket, string colliderName)
	{
		ColliderActorBinder colliderActorBinder = socketAvatarColliderLogicSocket.GetColliderActorBinder(colliderName);
		if (colliderActorBinder != null)
		{
			colliderActorBinder.BindColliderToEntityActor(EntityActor);
		}
		else
		{
			Debug.LogWarning("Collider " + colliderName + " not found");
		}
	}

	public override void SetAllRendererEnabled(bool value)
	{
		if (!m_LoadComplete)
		{
			return;
		}
		foreach (Renderer item in m_MeshLoader.AllRenderer)
		{
			item.enabled = value;
		}
	}
}
