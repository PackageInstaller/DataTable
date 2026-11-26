using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Gameplay.Tools.TimelineSplitTool;
using Lens.Framework.Extension;
using UnityEngine;

namespace Azur.Gameplay.Timeline;

public static class TimelineWeaponSlotHelper
{
	public static void RemoveAppliedWeaponInstances(Transform timelinePrefabRoot)
	{
		if (timelinePrefabRoot == null)
		{
			return;
		}
		List<DynamiacObject> weaponDynamiacObjects = GetWeaponDynamiacObjects(timelinePrefabRoot.GetComponent<TimelineHeroState>());
		for (int i = 0; i < weaponDynamiacObjects.Count; i++)
		{
			if (TryGetWeaponParentAndChildName(timelinePrefabRoot, weaponDynamiacObjects.get_Item(i).path, out var parent, out var childName))
			{
				Transform transform = parent.Find(childName);
				if (transform != null)
				{
					UnityEngine.Object.DestroyImmediate(transform.gameObject);
				}
			}
		}
	}

	private static List<DynamiacObject> GetWeaponDynamiacObjects(TimelineHeroState state)
	{
		List<DynamiacObject> list = new List<DynamiacObject>();
		if (state == null || state.dynamiacObjects == null)
		{
			return list;
		}
		foreach (DynamiacObject dynamiacObject in state.dynamiacObjects)
		{
			if (dynamiacObject != null && dynamiacObject.type == DynamiacObjectType.Weapon && !string.IsNullOrEmpty(dynamiacObject.path))
			{
				list.Add(dynamiacObject);
			}
		}
		return list;
	}

	public static void ApplyWeaponSlotsIfConfigured(Transform timelinePrefabRoot, int weaponSkinId, List<AssetOperation> outOps, Action<Transform> onWeaponLoaded = null)
	{
		if (timelinePrefabRoot == null)
		{
			return;
		}
		List<DynamiacObject> weaponDynamiacObjects = GetWeaponDynamiacObjects(timelinePrefabRoot.GetComponent<TimelineHeroState>());
		for (int i = 0; i < weaponDynamiacObjects.Count; i++)
		{
			DynamiacObject dynamiacObject = weaponDynamiacObjects.get_Item(i);
			if (!TryGetWeaponParentAndChildName(timelinePrefabRoot, dynamiacObject.path, out var parent, out var childName))
			{
				continue;
			}
			Transform transform = parent.Find(childName);
			if (transform != null)
			{
				UnityEngine.Object.DestroyImmediate(transform.gameObject);
			}
			string text = TimelineWeaponSwapMap.TryResolveOverride(dynamiacObject.assetPath, weaponSkinId);
			string text2 = (string.IsNullOrEmpty(text) ? dynamiacObject.assetPath : text);
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<GameObject>(text2, EAssetOperationModule.UI);
			if (!assetOperation.Success)
			{
				assetOperation.Dispose(0f);
				continue;
			}
			try
			{
				GameObject gameObject = InstantiateWeaponFromOperation(assetOperation, parent);
				if (gameObject != null)
				{
					gameObject.name = childName;
					gameObject.SetLayerRecursive(LayerMask.NameToLayer("Character"));
					onWeaponLoaded?.Invoke(gameObject.transform);
				}
			}
			finally
			{
				outOps.Add(assetOperation);
			}
		}
	}

	private static bool TryGetWeaponParentAndChildName(Transform root, string nodePath, out Transform parent, out string childName)
	{
		parent = null;
		childName = null;
		if (root == null || string.IsNullOrEmpty(nodePath))
		{
			return false;
		}
		int num = nodePath.LastIndexOf('/');
		if (num < 0)
		{
			parent = root;
			childName = nodePath;
			return true;
		}
		childName = nodePath.Substring(num + 1);
		string n = nodePath.Substring(0, num);
		parent = root.Find(n);
		return parent != null;
	}

	private static GameObject InstantiateWeaponFromOperation(AssetOperation operation, Transform parent)
	{
		if (!operation.IsValid || parent == null)
		{
			return null;
		}
		AssetManager.AssetHandleWrapper assetHandleWrapper = operation.GetAssetHandleWrapper();
		if (assetHandleWrapper?.Handle != null)
		{
			return assetHandleWrapper.Handle.InstantiateSync(parent);
		}
		return null;
	}
}
