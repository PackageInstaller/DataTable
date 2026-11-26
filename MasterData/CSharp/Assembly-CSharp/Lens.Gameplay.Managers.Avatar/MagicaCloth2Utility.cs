using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using MagicaCloth2;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public static class MagicaCloth2Utility
{
	public delegate Transform GetHashTransform(int hash);

	public delegate ColliderComponent GetHashCollider(int hash);

	public static AssetOperation LoadMagicaCloth2Asset(string partName, bool isSync = false, Action<MagicaCloth2Asset> onCompleted = null)
	{
		if (Application.isPlaying)
		{
			if (!AzurAssets.CheckLocationValid("Character/MagicaCloth2/ast_" + partName + ".asset"))
			{
				return default;
			}
			if (isSync)
			{
				AssetOperation result = AssetManager.Instance.LoadAssetSync<MagicaCloth2Asset>("Character/MagicaCloth2/ast_" + partName + ".asset", EAssetOperationModule.Unit);
				onCompleted?.Invoke(result.GetAsset<MagicaCloth2Asset>());
				return result;
			}
			return AssetManager.Instance.LoadAssetAsync<MagicaCloth2Asset>("Character/MagicaCloth2/ast_" + partName + ".asset", EAssetOperationModule.Unit, (AssetOperation operation) =>
			{
				if (operation.IsDone)
				{
					onCompleted?.Invoke(operation.GetAsset<MagicaCloth2Asset>());
				}
			});
		}
		return default;
	}

	public static void ApplyMagicaCloth2Asset(GameObject root, MagicaCloth2Asset magicaCloth2Asset, GetHashTransform getHashTransform, GetHashCollider getHashCollider)
	{
		if (!magicaCloth2Asset)
		{
			return;
		}
		if (magicaCloth2Asset.magicaCapsuleColliderDatas != null)
		{
			MagicaCloth2CapsuleColliderAsset[] magicaCapsuleColliderDatas = magicaCloth2Asset.magicaCapsuleColliderDatas;
			foreach (MagicaCloth2CapsuleColliderAsset magicaCloth2CapsuleColliderAsset in magicaCapsuleColliderDatas)
			{
				if ((bool)magicaCloth2CapsuleColliderAsset)
				{
					MJLog.LogError("{0} has null MagicaCloth2CapsuleColliderData", magicaCloth2Asset);
				}
				else
				{
					AssembleCapsuleCollider(root, magicaCloth2CapsuleColliderAsset, getHashTransform);
				}
			}
		}
		if (magicaCloth2Asset.magicaSphereColliderDatas != null)
		{
			MagicaCloth2SphereColliderAsset[] magicaSphereColliderDatas = magicaCloth2Asset.magicaSphereColliderDatas;
			foreach (MagicaCloth2SphereColliderAsset magicaCloth2SphereColliderAsset in magicaSphereColliderDatas)
			{
				if (magicaCloth2SphereColliderAsset == null)
				{
					MJLog.LogError("{0} has null MagicaCloth2SphereColliderData", magicaCloth2Asset);
				}
				else
				{
					AssembleSphereCollider(root, magicaCloth2SphereColliderAsset, getHashTransform);
				}
			}
		}
		if (magicaCloth2Asset.magicaPlaneColliderDatas != null)
		{
			MagicaCloth2PlaneColliderAsset[] magicaPlaneColliderDatas = magicaCloth2Asset.magicaPlaneColliderDatas;
			foreach (MagicaCloth2PlaneColliderAsset magicaCloth2PlaneColliderAsset in magicaPlaneColliderDatas)
			{
				if ((bool)magicaCloth2PlaneColliderAsset)
				{
					MJLog.LogError("{0} has null MagicaCloth2PlaneColliderData", magicaCloth2Asset);
				}
				else
				{
					AssemblePlaneCollider(root, magicaCloth2PlaneColliderAsset, getHashTransform);
				}
			}
		}
		if (magicaCloth2Asset.magicaCloth2ComponentDatas == null)
		{
			return;
		}
		MagicaCloth2ComponentAsset[] magicaCloth2ComponentDatas = magicaCloth2Asset.magicaCloth2ComponentDatas;
		foreach (MagicaCloth2ComponentAsset magicaCloth2ComponentAsset in magicaCloth2ComponentDatas)
		{
			if ((bool)magicaCloth2ComponentAsset)
			{
				MJLog.LogError("{0} has null MagicaCloth2ComponentData", magicaCloth2Asset);
			}
			else
			{
				AssembleMagicaCloth2Component(root, magicaCloth2ComponentAsset, getHashTransform, getHashCollider);
			}
		}
	}

	public static T AssembleCollider<T>(GameObject root, MagicaCloth2ColliderAsset data, GetHashTransform getHashTransform) where T : ColliderComponent
	{
		T orAddComponent = root.GetOrAddComponent<T>();
		Transform transform = getHashTransform(data.parentNameHash);
		if ((bool)transform)
		{
			orAddComponent.transform.SetParent(transform, worldPositionStays: false);
			orAddComponent.transform.localPosition = data.pos;
			orAddComponent.transform.localRotation = data.qua;
		}
		return orAddComponent;
	}

	public static MagicaCapsuleCollider AssembleCapsuleCollider(GameObject root, MagicaCloth2CapsuleColliderAsset data, GetHashTransform getHashTransform)
	{
		MagicaCapsuleCollider magicaCapsuleCollider = AssembleCollider<MagicaCapsuleCollider>(root, data, getHashTransform);
		UpdateCapsuleCollider(magicaCapsuleCollider, data, getHashTransform);
		return magicaCapsuleCollider;
	}

	public static void UpdateCapsuleCollider(MagicaCapsuleCollider collider, MagicaCloth2CapsuleColliderAsset data, GetHashTransform getHashTransform)
	{
		collider.direction = data.direction;
		collider.SetSize(new Vector3(data.startRadius, data.endRadius, data.length));
		collider.reverseDirection = data.reverseDirection;
		collider.radiusSeparation = data.radiusSeparation;
		collider.alignedOnCenter = data.alignedOnCenter;
		UpdateCollider(collider, data, getHashTransform);
	}

	public static MagicaSphereCollider AssembleSphereCollider(GameObject root, MagicaCloth2SphereColliderAsset data, GetHashTransform getHashTransform)
	{
		MagicaSphereCollider magicaSphereCollider = AssembleCollider<MagicaSphereCollider>(root, data, getHashTransform);
		UpdateSphereCollider(magicaSphereCollider, data, getHashTransform);
		return magicaSphereCollider;
	}

	public static MagicaSphereCollider UpdateSphereCollider(MagicaSphereCollider collider, MagicaCloth2SphereColliderAsset data, GetHashTransform getHashTransform)
	{
		collider.SetSize(Vector3.one * data.radius);
		UpdateCollider(collider, data, getHashTransform);
		return collider;
	}

	public static MagicaPlaneCollider AssemblePlaneCollider(GameObject root, MagicaCloth2PlaneColliderAsset data, GetHashTransform getHashTransform)
	{
		MagicaPlaneCollider magicaPlaneCollider = AssembleCollider<MagicaPlaneCollider>(root, data, getHashTransform);
		UpdatePlaneCollider(magicaPlaneCollider, data, getHashTransform);
		return magicaPlaneCollider;
	}

	public static void UpdatePlaneCollider(MagicaPlaneCollider collider, MagicaCloth2PlaneColliderAsset data, GetHashTransform getHashTransform)
	{
		UpdateCollider(collider, data, getHashTransform);
	}

	private static void UpdateCollider(ColliderComponent collider, MagicaCloth2ColliderAsset data, GetHashTransform getHashTransform)
	{
		collider.center = data.center;
		collider.symmetryMode = data.symmetryMode;
		collider.symmetryTarget = getHashTransform(data.symmetryTargetHash);
		collider.UpdateParameters();
	}

	public static MagicaCloth AssembleMagicaCloth2Component(GameObject root, MagicaCloth2ComponentAsset data, GetHashTransform getHashTransform, GetHashCollider getHashCollider)
	{
		MagicaCloth orAddComponent = root.GetOrAddComponent<MagicaCloth>();
		ApplyMagicaCloth2Component(orAddComponent, data, getHashTransform, getHashCollider);
		return orAddComponent;
	}

	public static void ApplyMagicaCloth2Component(MagicaCloth cloth, MagicaCloth2ComponentAsset data, GetHashTransform getTransform, GetHashCollider getHashCollider)
	{
		cloth.magicClothType = data.magicClothType;
		SelectionData selectionData = data.selectionData;
		if (selectionData != null && selectionData.IsUserEdit() && selectionData.IsValid())
		{
			cloth.GetSerializeData2().selectionData = selectionData.Clone();
		}
		else
		{
			cloth.GetSerializeData2().selectionData = new SelectionData();
		}
		if (data.clothSerializeData != null)
		{
			if (cloth.isUIParameterOverride)
			{
				float blendWeight = cloth.SerializeData.blendWeight;
				float localInertia = cloth.SerializeData.inertiaConstraint.localInertia;
				cloth.SerializeData.Import(data.clothSerializeData, deepCopy: true);
				cloth.SerializeData.blendWeight = blendWeight;
				cloth.SerializeData.inertiaConstraint.localInertia = localInertia;
			}
			else
			{
				cloth.SerializeData.Import(data.clothSerializeData, deepCopy: true);
			}
		}
		ApplyTransformData(cloth, data, getTransform);
		ApplyColliderReferences(cloth, data, getTransform, getHashCollider);
	}

	private static void ApplyTransformData(MagicaCloth magicaCloth2Src, MagicaCloth2ComponentAsset data, GetHashTransform getTransform)
	{
		switch (data.clothType)
		{
		case ClothProcess.ClothType.BoneCloth:
		case ClothProcess.ClothType.BoneSpring:
			ApplyBoneClothTransformData(magicaCloth2Src, data, getTransform);
			break;
		case ClothProcess.ClothType.MeshCloth:
			ApplyMeshClothTransformData(magicaCloth2Src, data, getTransform);
			break;
		}
	}

	private static void ApplyBoneClothTransformData(MagicaCloth cloth, MagicaCloth2ComponentAsset data, GetHashTransform getHashTransform)
	{
		if (data.rootTranHashList == null)
		{
			return;
		}
		List<Transform> rootBones = cloth.SerializeData.rootBones;
		rootBones.Clear();
		int[] rootTranHashList = data.rootTranHashList;
		foreach (int hash in rootTranHashList)
		{
			Transform transform = getHashTransform(hash);
			if ((bool)transform)
			{
				rootBones.Add(transform);
			}
		}
	}

	private static void ApplyMeshClothTransformData(MagicaCloth cloth, MagicaCloth2ComponentAsset data, GetHashTransform getHashTransform)
	{
		if (data.rendererHashList != null)
		{
			List<Renderer> sourceRenderers = cloth.SerializeData.sourceRenderers;
			sourceRenderers.Clear();
			int[] rendererHashList = data.rendererHashList;
			foreach (int hash in rendererHashList)
			{
				Transform transform = getHashTransform(hash);
				if ((bool)transform && transform.TryGetComponent<Renderer>(out var component))
				{
					sourceRenderers.Add(component);
				}
			}
		}
		cloth.SerializeData.meshWriteMode = data.meshWriteMode;
	}

	private static void ApplyColliderReferences(MagicaCloth cloth, MagicaCloth2ComponentAsset data, GetHashTransform getHashTransform, GetHashCollider getHashCollider)
	{
		if (data.colliderHashList == null)
		{
			return;
		}
		List<ColliderComponent> colliderList = cloth.SerializeData.colliderCollisionConstraint.colliderList;
		colliderList.Clear();
		int[] colliderHashList = data.colliderHashList;
		foreach (int hash in colliderHashList)
		{
			ColliderComponent colliderComponent = getHashCollider(hash);
			if ((bool)colliderComponent)
			{
				colliderList.Add(colliderComponent);
			}
		}
	}

	public static bool IsMagicaCloth2AssetExists(string partName)
	{
		if (Application.isPlaying)
		{
			return AzurAssets.CheckLocationValid("Character/MagicaCloth2/ast_" + partName + ".asset");
		}
		return false;
	}
}
