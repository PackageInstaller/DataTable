#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Main.Client;
using UnityEngine;
using UnityEngine.Rendering;
using cfg;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class RolePawnAvatarLoaderLogicSocket : BaseMeshLoaderLogicSocket
{
	private RoleAvatarLoader _mPawnTpPawnAvatarLoader;

	[SerializeField]
	private Transform m_TPMeshSocket;

	private CapsuleCollider m_CapsuleCollider;

	private LODGroup _lodGroup;

	public Transform ModelAimAssistBox;

	public TransformScaler ModelAimAssistBoxScaler;

	public Transform ModelAutoFireBox;

	private RoleAvatarLoader m_AvatarLoader => _mPawnTpPawnAvatarLoader;

	public Material AvatarSharedMaterial => m_AvatarLoader.SharedMaterial;

	public Material[] AvatarAllSharedMaterials => m_AvatarLoader.AllSharedMaterials;

	public List<Material> AvatarAllMaterials => m_AvatarLoader.AllMaterials;

	public Material[] AvatarMaterialArray => m_AvatarLoader.AllMaterialArray;

	public List<Renderer> AvatarRenderArray => m_AvatarLoader.AllRenderer;

	public GameObject AvatarMesh => _mPawnTpPawnAvatarLoader?.AvatarMesh;

	public string MeshPrefabName => m_DefaultMeshPrefabName;

	protected override void OnInit()
	{
		Tables tables = World.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		TbRoleBase tbRoleBase = tables.TbRoleBase;
		TbRoleAvatar tbRoleAvatar = tables.TbRoleAvatar;
		int num = 0;
		RoleAndWeaponSkinComponent component = Entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		if (component != null && component.RoleSkin != null)
		{
			num = component.RoleSkin.AvatarId;
		}
		else
		{
			int playerRoleId = (int)Entity.GetComponent<RoleAvatarInfoComponent, Game>().m_PlayerRoleId;
			num = tbRoleBase.Get(playerRoleId).AvatarId;
		}
		if (AssetManagerSetting.LoadSetting().IsUseSubpackage() && component != null && !string.IsNullOrEmpty(tables.TbRoleAvatar.Get(num).Fpassetname) && !AssetCtrl.CanLoadTemp(tables.TbRoleAvatar.Get(num).Fpassetname))
		{
			component.RoleSkin = PbConfigManager.GetTables().TbRoleSkin.Get(component.RoleSkin.RoleId);
			component.RoleSkinId = component.RoleSkin.Id;
			num = component.RoleSkin.AvatarId;
		}
		m_DefaultMeshPrefabName = GetMeshPrefabName(num, tbRoleAvatar);
		_lodGroup = null;
		_mPawnTpPawnAvatarLoader = new RoleAvatarLoader(LoadAvatarTag.kTPAvatar, Entity, World, m_DefaultMeshPrefabName, m_TPMeshSocket, asyncLoad: true);
		RoleAvatarLoader mPawnTpPawnAvatarLoader = _mPawnTpPawnAvatarLoader;
		mPawnTpPawnAvatarLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(mPawnTpPawnAvatarLoader.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(OnMeshLoadComplete));
		RoleSocketAvatarColliderLogicSocket roleSocketAvatarColliderLogicSocket = EntityActor.FindLogicSocket<RoleSocketAvatarColliderLogicSocket>();
		if (roleSocketAvatarColliderLogicSocket != null)
		{
			RoleAvatarLoader mPawnTpPawnAvatarLoader2 = _mPawnTpPawnAvatarLoader;
			mPawnTpPawnAvatarLoader2.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(mPawnTpPawnAvatarLoader2.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(roleSocketAvatarColliderLogicSocket.OnMeshLoadComplete));
		}
		MagicaBoneClothLogicSocket magicaBoneClothLogicSocket = EntityActor.FindLogicSocket<MagicaBoneClothLogicSocket>();
		if (magicaBoneClothLogicSocket != null)
		{
			RoleAvatarLoader mPawnTpPawnAvatarLoader3 = _mPawnTpPawnAvatarLoader;
			mPawnTpPawnAvatarLoader3.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(mPawnTpPawnAvatarLoader3.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(magicaBoneClothLogicSocket.OnAvatarLoadComplete));
		}
	}

	protected override void OnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		base.OnMeshLoadComplete(meshloader);
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 7)
		{
			Log.Publish("[Loading][AvatarLoader]  LocalPlayerReadySignal true");
			Signals.Get<LocalPlayerReadySignal>().Dispatch(arg1: true);
		}
		ChangedRoleAvatarLayer();
		SetupAimAssistAndAutoFireBoxes(new Vector3(1f, 1f, 1f));
		EntranceStageFsmComponent component = Entity.GetComponent<EntranceStageFsmComponent, Game>();
		if (component != null)
		{
			component.LoadComplete = true;
		}
		(EntityActor as ICullingGroup)?.SetupBoundingSphere();
		(EntityActor as RoleEntityActor4Client)?.OnMeshLoadComplete(meshloader);
		EntityActor.FindLogicSocket<RoleHudLogicSocket>()?.OnMeshLoadComplete();
		EntityActor.FindLogicSocket<DecorationAvatarLoaderLogicSocket>()?.OnRolePawnMeshLoadComplete(meshloader);
		Log.Publish($"[Role][MESH_LOG]:{Entity?.ID}OnMeshLoadComplete  for entity name:{m_DefaultMeshPrefabName}");
	}

	private void ChangedRoleAvatarLayer()
	{
		if (AvatarMesh != null)
		{
			bool flag = false;
			RoleAvatarInfoComponent component = Entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component != null && component.PlayerId == DSConnectionBlackBoard.PlayerId)
			{
				flag = true;
			}
			int targetLayer = (flag ? UnityLayersUtil.LayerMask_FirstPerson : UnityLayersUtil.LayerMask_Pawn);
			int checkOriLayer = (flag ? UnityLayersUtil.LayerMask_Pawn : UnityLayersUtil.LayerMask_FirstPerson);
			SetLayerRecursively(AvatarMesh.transform, targetLayer, checkOriLayer);
		}
	}

	private void SetLayerRecursively(Transform parent, int targetLayer, int checkOriLayer)
	{
		if (parent.gameObject.layer == checkOriLayer)
		{
			parent.gameObject.layer = targetLayer;
		}
		foreach (Transform item in parent)
		{
			SetLayerRecursively(item, targetLayer, checkOriLayer);
		}
	}

	private Collider BindCollider(RoleSocketAvatarColliderLogicSocket socketAvatarColliderLogicSocket, string colliderName)
	{
		ColliderActorBinder colliderActorBinder = socketAvatarColliderLogicSocket.GetColliderActorBinder(colliderName);
		if (colliderActorBinder != null)
		{
			colliderActorBinder.BindColliderToEntityActor(EntityActor);
			return colliderActorBinder.GetComponent<Collider>();
		}
		return null;
	}

	protected override void OnReset()
	{
		_mPawnTpPawnAvatarLoader?.Reset();
		if (ModelAimAssistBoxScaler != null)
		{
			ModelAimAssistBoxScaler.ResetScale();
			ModelAimAssistBoxScaler.enabled = false;
		}
	}

	protected override void OnShutDown()
	{
		Log.Publish($"[Pool]:OnShutDown player pawn {Entity.ID} loader socket shutdown");
		m_LoadComplete = false;
		_lodGroup = null;
		if (ModelAimAssistBoxScaler != null)
		{
			ModelAimAssistBoxScaler.ResetScale();
			ModelAimAssistBoxScaler.enabled = false;
		}
		SetTPMeshSocketVisual(value: true);
		_mPawnTpPawnAvatarLoader?.ShutDown();
	}

	public override void BeginLoadMesh(uint entityID)
	{
		Log.Publish($"[Role Actor][MESH_LOG]:{Entity?.ID} BeginLoadMesh for entity name:{m_DefaultMeshPrefabName}");
		_mPawnTpPawnAvatarLoader.BeginLoadMesh(entityID);
	}

	public override Transform FindTransformFromAvatarMesh(string socketName, int deep = 0, bool debugError = true)
	{
		return _mPawnTpPawnAvatarLoader.FindTransformFromAvatarMesh(socketName, deep, hasChild: true, debugError);
	}

	public Animator GetTPAnimator()
	{
		return _mPawnTpPawnAvatarLoader?.GetAnimator();
	}

	public void SetTPMeshSocketVisual(bool value)
	{
		if (m_TPMeshSocket != null)
		{
			m_TPMeshSocket.gameObject.SetActive(value);
		}
	}

	public override void SetAllRendererEnabled(bool value)
	{
		if (!m_LoadComplete)
		{
			return;
		}
		foreach (Renderer item in m_AvatarLoader.AllRenderer)
		{
			item.enabled = value;
		}
	}

	public override void SetAllRendererForceRenderingOff(bool value)
	{
		if (!m_LoadComplete || !(EntityActor is RoleEntityActor4Client roleEntityActor4Client))
		{
			return;
		}
		IVisibleProxy.VisibleState visibleState = roleEntityActor4Client.GetVisibleState();
		bool flag = ((Enum)visibleState).HasFlag((Enum)(object)IVisibleProxy.VisibleState.Translucent);
		foreach (Renderer item in m_AvatarLoader.AllRenderer)
		{
			if (!(item != null))
			{
				continue;
			}
			if (flag)
			{
				if (roleEntityActor4Client.GetCurOutLineState() == EOutlineState.Friend && roleEntityActor4Client.CullingGroupLOD > 2)
				{
					item.enabled = false;
					continue;
				}
				item.shadowCastingMode = ((!value) ? ShadowCastingMode.On : ShadowCastingMode.Off);
				item.enabled = true;
			}
			else
			{
				item.shadowCastingMode = ShadowCastingMode.On;
				item.enabled = !value;
			}
		}
	}

	public void CheckLODByCameraOwnerEntity()
	{
		if (World == null || Entity == null)
		{
			return;
		}
		if (AvatarMesh != null && _lodGroup == null)
		{
			_lodGroup = AvatarMesh.GetComponentInChildren<LODGroup>();
			UnityUtil.TryFixLodGroupRenderers(_lodGroup);
		}
		if (_lodGroup != null && AvatarMesh != null && AvatarMesh.activeInHierarchy)
		{
			LOD[] lODs = _lodGroup.GetLODs();
			if (lODs.Length != 0)
			{
				lODs[lODs.Length - 1].screenRelativeTransitionHeight = 0f;
				_lodGroup.SetLODs(lODs);
				int index = ((!CameraUtil.IsCameraOwnerEntity(World, Entity.ID)) ? (-1) : 0);
				_lodGroup.ForceLOD(index);
			}
		}
	}

	private void SetupAimAssistAndAutoFireBoxes(Vector3 modelScale)
	{
		SetupBox("AimAssistBox", ref ModelAimAssistBox, modelScale);
		SetupBox("AutoFireBox", ref ModelAutoFireBox, modelScale);
		if (ModelAimAssistBox != null)
		{
			ModelAimAssistBoxScaler = ModelAimAssistBox.GetComponent<TransformScaler>();
			if (ModelAimAssistBoxScaler != null)
			{
				ModelAimAssistBoxScaler.enabled = true;
			}
		}
	}

	private void SetupBox(string boxName, ref Transform boxTransform, Vector3 modelScale)
	{
		boxTransform = m_AvatarLoader.AvatarMesh.transform.Find(boxName);
		if (!(boxTransform != null))
		{
			return;
		}
		Collider component = boxTransform.GetComponent<Collider>();
		if (component != null)
		{
			component.isTrigger = true;
			if (component is SphereCollider sphereCollider)
			{
				sphereCollider.center = Vector3.Scale(sphereCollider.center, modelScale);
				sphereCollider.radius *= (modelScale.x + modelScale.y + modelScale.z) * 0.333f;
			}
			else if (component is BoxCollider boxCollider)
			{
				boxCollider.center = Vector3.Scale(boxCollider.center, modelScale);
				boxCollider.size = Vector3.Scale(boxCollider.size, modelScale);
			}
			else if (component is CapsuleCollider capsuleCollider)
			{
				capsuleCollider.center = Vector3.Scale(capsuleCollider.center, modelScale);
				capsuleCollider.radius *= (modelScale.x + modelScale.z) * 0.5f;
				capsuleCollider.height *= modelScale.y;
			}
		}
		ColliderActorBinder component2 = component.GetComponent<ColliderActorBinder>();
		if (component != null && component2 != null)
		{
			component2.BindColliderToEntityActor(EntityActor);
		}
		AimAssistAutoFireBoxUtil.PostBindAimAssistAutoFireBox(World, component, Entity);
	}

	private string GetMeshPrefabName(int avatarId, TbRoleAvatar tbRoleAvatarAssetDataConfig)
	{
		RoleAvatarConfig roleAvatarConfig = tbRoleAvatarAssetDataConfig.Get(avatarId);
		bool flag = false;
		flag = TeamUtils.IsLocalTeamMate(World, Entity);
		if (PathMapper.GetCurrentPlatform() == PlatformType.Windows)
		{
			return roleAvatarConfig.Fpassetname;
		}
		if (flag)
		{
			return roleAvatarConfig.Fpassetname;
		}
		if (!string.IsNullOrEmpty(roleAvatarConfig.Tpassetname))
		{
			return roleAvatarConfig.Tpassetname;
		}
		return roleAvatarConfig.Fpassetname + "_3P";
	}
}
