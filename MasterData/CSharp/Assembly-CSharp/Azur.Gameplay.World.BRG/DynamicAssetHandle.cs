using System;
using Azur.Gameplay.Core.Asset;
using Lens.Gameplay.Managers.WorldScene;
using UnityEngine;

namespace Azur.Gameplay.World.BRG;

public class DynamicAssetHandle
{
	private MeshFilter filter;

	private AssetOperation meshHandle;

	private AssetOperation[] materialsHandle;

	private Material[] materials;

	private bool isValid;

	public MeshRenderer renderer { get; private set; }

	public bool IsDone
	{
		get
		{
			if (!isValid || !meshHandle.IsDone || materialsHandle == null)
			{
				return false;
			}
			for (int i = 0; i < materialsHandle.Length; i++)
			{
				if (!materialsHandle[i].IsDone)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool IsLoading
	{
		get
		{
			if (isValid && filter != null)
			{
				return filter.sharedMesh == null;
			}
			return false;
		}
	}

	public DynamicAssetHandle(BRGConvertionInfo info)
	{
		renderer = info.slMeshRenderer;
		if (!renderer.TryGetComponent<MeshFilter>(out filter))
		{
			Debug.LogError("[BreakItemRenderer] MeshFilter not found");
			return;
		}
		renderer.sharedMaterials = Array.Empty<Material>();
		filter.sharedMesh = null;
		meshHandle = AssetManager.Instance.LoadAssetAsync<Mesh>(WorldSceneManager.BRGProvider.GetMeshPathByAssetId(info.slMeshAssetId).value, EAssetOperationModule.BRG);
		materialsHandle = new AssetOperation[info.slMatAssetIdList.Count];
		materials = new Material[materialsHandle.Length];
		for (int i = 0; i < materialsHandle.Length; i++)
		{
			materialsHandle[i] = AssetManager.Instance.LoadAssetAsync<Material>(WorldSceneManager.BRGProvider.GetMaterialPathByAssetId(info.slMatAssetIdList.get_Item(i)).value, EAssetOperationModule.BRG);
		}
		isValid = true;
	}

	public void Tick(float _deltaTime)
	{
		if (!IsLoading)
		{
			return;
		}
		bool flag = meshHandle.Success;
		for (int i = 0; i < materialsHandle.Length; i++)
		{
			flag &= materialsHandle[i].Success;
		}
		if (flag)
		{
			for (int j = 0; j < materialsHandle.Length; j++)
			{
				materials[j] = materialsHandle[j].GetAsset<Material>();
			}
			renderer.sharedMaterials = materials;
			filter.sharedMesh = meshHandle.GetAsset<Mesh>();
		}
	}

	public void Dispose()
	{
		if (meshHandle.IsValid)
		{
			meshHandle.Dispose();
		}
		if (materialsHandle != null)
		{
			AssetOperation[] array = materialsHandle;
			for (int i = 0; i < array.Length; i++)
			{
				AssetOperation assetOperation = array[i];
				if (assetOperation.IsValid)
				{
					assetOperation.Dispose();
				}
			}
		}
		if (filter != null)
		{
			filter.sharedMesh = null;
		}
		if (renderer != null)
		{
			renderer.sharedMaterials = Array.Empty<Material>();
		}
	}
}
