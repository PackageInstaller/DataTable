using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg.GamePlay;
using cfg.common;

namespace CSnap.Client;

public class WeaponMeshLoaderLogicSocket : MultiMeshLoaderLogicSocket
{
	public BaseMeshLoader.MeshActorInitedCompleteCallback OnWeaponActorInitComplete;

	protected MeshLoaderContainer RightWeaponContainer;

	protected MeshLoaderContainer LeftWeaponContainer;

	private bool isDebugMode;

	protected override void OnInit()
	{
		base.OnInit();
	}

	public override void InitEntityActorData()
	{
		base.InitEntityActorData();
		World.GetService<IMessageSystem>("MessageService").AddListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
		if (!(EntityActor is WeaponEntityActor weaponEntityActor))
		{
			return;
		}
		weaponEntityActor.OnInitVFX();
		uint weaponSkinId = weaponEntityActor.GetWeaponSkinId();
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(World, weaponSkinId);
		if (weaponPersistenceConfigData == null)
		{
			return;
		}
		string meshAssetName1P = weaponPersistenceConfigData.MeshAssetName1P;
		if (meshAssetName1P != "")
		{
			MeshLoaderContainer oneObject = CommonObjectPool.Instance().GetOneObject<MeshLoaderContainer>();
			oneObject.MeshPrefabName = meshAssetName1P;
			oneObject.MeshSocketName = weaponPersistenceConfigData.WeaponSocketName;
			childMeshLoaderContainers.Add(oneObject);
			RightWeaponContainer = oneObject;
		}
		if (weaponPersistenceConfigData.IsDual)
		{
			string meshAssetNameL1P = weaponPersistenceConfigData.MeshAssetNameL1P;
			if (meshAssetNameL1P != "")
			{
				MeshLoaderContainer oneObject2 = CommonObjectPool.Instance().GetOneObject<MeshLoaderContainer>();
				oneObject2.MeshPrefabName = meshAssetNameL1P;
				oneObject2.MeshSocketName = weaponPersistenceConfigData.WeaponSocketNameL;
				childMeshLoaderContainers.Add(oneObject2);
				LeftWeaponContainer = oneObject2;
			}
		}
	}

	protected override void OnShutDown()
	{
		base.OnShutDown();
		World.GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<uint, uint>(5001u, OnCharacterChangeNotify);
		RightWeaponContainer = null;
		LeftWeaponContainer = null;
	}

	private void OnCharacterChangeNotify(uint oldEntityId, uint newEntityId)
	{
		ChangedRoleAvatarLayer();
	}

	protected override void OnMeshLoadComplete(List<MeshLoaderContainer> containers)
	{
		if (EntityActor is WeaponEntityActor weaponEntityActor)
		{
			if (!weaponEntityActor.TryGetWeaponSkinVariantInfo(out var info) || info.skinVariantId <= 0)
			{
				base.OnMeshLoadComplete(containers);
				return;
			}
			SetupWeaponSkinOnMeshLoadComplete(info);
		}
		base.OnMeshLoadComplete(containers);
	}

	public void EquipToTargetEntityActor(IViewExtend viewExtend, Action<object> callback)
	{
		for (int i = 0; i < childMeshLoaderContainers.Count; i++)
		{
			string meshSocketName = childMeshLoaderContainers.get_Item(i).MeshSocketName;
			Transform transformSocket = viewExtend.GetTransformSocket(meshSocketName);
			SetMeshAttachedToSocket(i, transformSocket, callback);
		}
	}

	private void SetupWeaponSkinOnMeshLoadComplete(SkinInfo skinInfo)
	{
		WeaponVariantPlanDataWithRenderer weaponVariantPlanDataWithRenderer = new WeaponVariantPlanDataWithRenderer
		{
			weaponRenderer = MeshAllRenderers.ToArray()
		};
		if (isDebugMode)
		{
			Renderer[] weaponRenderer = weaponVariantPlanDataWithRenderer.weaponRenderer;
			for (int i = 0; i < weaponRenderer.Length; i++)
			{
				_ = weaponRenderer[i];
			}
		}
		IPbConfigService service = World.GetService<IPbConfigService>(EServiceType.PbConfig);
		WeaponSkinVariant weaponSkinVariant = service.GetTables().TbWeaponSkinVariant.Get(skinInfo.skinVariantId);
		if (weaponSkinVariant != null)
		{
			SetupWeaponSkinVariant(weaponVariantPlanDataWithRenderer, weaponSkinVariant, skinInfo, service);
			SetWeaponSkin(weaponVariantPlanDataWithRenderer);
		}
	}

	private void SetupWeaponSkinVariant(WeaponVariantPlanDataWithRenderer planData, WeaponSkinVariant weaponSkinVariant, SkinInfo skinInfo, IPbConfigService pbConfigService)
	{
		planData.arySubArea = weaponSkinVariant.Subarea.ToArray();
		if (isDebugMode)
		{
			string[] arySubArea = planData.arySubArea;
			for (int i = 0; i < arySubArea.Length; i++)
			{
				_ = arySubArea[i];
			}
		}
		planData.aryMaterial = new Material[skinInfo.matList.Count];
		TbVariantTextureLibrary tbVariantTextureLibrary = pbConfigService.GetTables().TbVariantTextureLibrary;
		for (int j = 0; j < skinInfo.matList.Count; j++)
		{
			int key = skinInfo.matList.get_Item(j);
			VariantTextureLibrary variantTextureLibrary = tbVariantTextureLibrary.Get(key);
			if (variantTextureLibrary != null)
			{
				string assetPath = PathUtil.GetGameResPath() + "/" + variantTextureLibrary.MaterialPath;
				planData.aryMaterial[j] = AssetFacade4Battle.LoadAsset<Material>(assetPath);
				_ = isDebugMode;
			}
		}
	}

	private void ChangedRoleAvatarLayer()
	{
		if (!LoadComplete || !(EntityActor is WeaponEntityActor { WeaponOwnerEntity: not null } weaponEntityActor))
		{
			return;
		}
		bool flag = weaponEntityActor.WeaponOwnerEntity.HasTag(1002);
		int targetLayer = (flag ? UnityLayersUtil.LayerMask_FirstPerson : UnityLayersUtil.LayerMask_Pawn);
		int checkOriLayer = (flag ? UnityLayersUtil.LayerMask_Pawn : UnityLayersUtil.LayerMask_FirstPerson);
		foreach (GameObject avatarMesh in AvatarMeshes)
		{
			SetLayerRecursively(avatarMesh.transform, targetLayer, checkOriLayer);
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

	public void CheckLODByCameraOwnerEntity(Entity weaponOwnerEntity)
	{
		if (!LoadComplete)
		{
			return;
		}
		bool flag = CameraUtil.IsCameraOwnerEntity(World, weaponOwnerEntity.ID);
		foreach (LODGroup lodGroup in LodGroups)
		{
			if (lodGroup != null && lodGroup.gameObject.activeInHierarchy)
			{
				LOD[] lODs = lodGroup.GetLODs();
				if (lODs.Length == 0)
				{
					break;
				}
				lODs[lODs.Length - 1].screenRelativeTransitionHeight = 0f;
				lodGroup.SetLODs(lODs);
				int index = ((!flag) ? (-1) : 0);
				lodGroup.ForceLOD(index);
			}
		}
	}

	public void SetWeaponSkin(WeaponVariantPlanDataWithRenderer data)
	{
		if (data.weaponRenderer != null)
		{
			_ = data.arySubArea.Length;
			_ = data.aryMaterial.Length;
		}
		string text = null;
		Renderer[] weaponRenderer = data.weaponRenderer;
		foreach (Renderer renderer in weaponRenderer)
		{
			if (renderer is MeshRenderer)
			{
				text = renderer.GetComponent<MeshFilter>().sharedMesh.name;
			}
			else if (renderer is SkinnedMeshRenderer)
			{
				text = (renderer as SkinnedMeshRenderer).sharedMesh.name;
			}
			string[] array = text.Split('_');
			string oldValue = "_" + array[array.Length - 1];
			string value = text.Replace(oldValue, "");
			int num = Array.IndexOf(data.arySubArea, value);
			_ = isDebugMode;
			if (num != -1)
			{
				renderer.sharedMaterial = data.aryMaterial[num];
				_ = isDebugMode;
			}
		}
	}

	public Transform FindTransformFromWeaponAvatarMesh(string socketName, LRWeaponType lrWeaponType, int deep = 0)
	{
		MeshLoaderContainer meshLoaderContainer = null;
		switch (lrWeaponType)
		{
		case LRWeaponType.LeftWeapon:
			meshLoaderContainer = LeftWeaponContainer;
			break;
		case LRWeaponType.RightWeapon:
			meshLoaderContainer = RightWeaponContainer;
			break;
		}
		return meshLoaderContainer?.MeshLoader.FindTransformFromAvatarMesh(socketName, deep);
	}
}
