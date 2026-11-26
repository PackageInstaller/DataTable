using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Managers;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class AvatarLod
{
	private Dictionary<int, Material[]> insMaterialMap = new Dictionary<int, Material[]>();

	private AssetOperation m_opHandle;

	private Action<AvatarLod> m_callback;

	public PartAsset.LodLv targetLod { get; private set; }

	public PartAssetItem item { get; private set; }

	public PartAsset partAsset { get; private set; }

	public PartAsset.LodLv lodLv => partAsset?.lodLv ?? PartAsset.LodLv.None;

	public MeshData[] meshDatas => partAsset?.meshDatas;

	public int rendererUsedCount => meshDatas?.Length ?? 0;

	public bool isValid => partAsset;

	public bool isLoading { get; private set; }

	public AvatarLod(PartAssetItem item, PartAsset.LodLv targetLod)
	{
		this.targetLod = targetLod;
		this.item = item;
	}

	public void Load(bool isSync, int assetLoadPriority, Action<AvatarLod> callback)
	{
		if (item == null)
		{
			return;
		}
		if (isValid)
		{
			callback(this);
			return;
		}
		if (isLoading)
		{
			m_callback = callback;
			return;
		}
		m_callback = callback;
		isLoading = true;
		string addressablePath = item.addressablePath;
		if (Application.isPlaying)
		{
			if (isSync)
			{
				m_opHandle = AssetManager.Instance.LoadAssetSync<PartAsset>(addressablePath, EAssetOperationModule.Battle);
				LoadCompletedPart(m_opHandle);
			}
			else
			{
				m_opHandle = AssetManager.Instance.LoadAssetAsync<PartAsset>(addressablePath, EAssetOperationModule.Battle, LoadCompletedPart, (LoadPriority)assetLoadPriority);
			}
		}
	}

	private void LoadCompletedPart(AssetOperation handle)
	{
		PartAsset asset = handle.GetAsset<PartAsset>();
		LoadCompleted(asset);
	}

	private void LoadCompleted(PartAsset asset)
	{
		isLoading = false;
		partAsset = asset;
		m_callback?.Invoke(this);
		m_callback = null;
	}

	public Material[] GetInsMaterialsByIndex(int index)
	{
		int num = meshDatas.Length;
		if (index >= num || index < 0)
		{
			return null;
		}
		if (!insMaterialMap.TryGetValue(index, out var value))
		{
			MeshData meshData = meshDatas[index];
			value = CreateInsMaterial(meshData);
			insMaterialMap.Add(index, value);
		}
		return value;
	}

	public void GetAllInsMaterialNoAlloc(List<Material> list)
	{
		foreach (KeyValuePair<int, Material[]> item in insMaterialMap)
		{
			Material[] value = item.Value;
			if (value == null)
			{
				continue;
			}
			foreach (Material material in value)
			{
				if ((bool)material)
				{
					list.Add(material);
				}
			}
		}
	}

	public Material[] CreateInsMaterial(MeshData meshData)
	{
		Material[] array = null;
		if (meshData.materials == null || meshData.materials.Length == 0)
		{
			array = new Material[1] { null };
		}
		else
		{
			array = new Material[meshData.materials.Length];
			for (int i = 0; i < meshData.materials.Length; i++)
			{
				Material material = GenerateMaterial(meshData.materials[i]);
				array[i] = material;
			}
		}
		return array;
	}

	private Material GenerateMaterial(Material resMaterial)
	{
		if (resMaterial == null)
		{
			return null;
		}
		string owner = "AvatarPart_" + resMaterial.name;
		Material material = AssetManager.Instance.Instantiate(owner, resMaterial);
		PostGenerate(material);
		return material;
	}

	private void PostGenerate(Material material)
	{
		if ((partAsset.partType & PartAsset.PartType.biologyFace) > PartAsset.PartType.none)
		{
			EffectUtility.SetScriptable(material, val: true);
		}
		bool enabled = this.lodLv == PartAsset.LodLv.lod0;
		material.SetShaderPassEnabled("CharacterEyeMask", enabled);
		material.SetShaderPassEnabled("CharacterEyeOverHair", enabled);
		PartAsset.LodLv lodLv = this.lodLv;
		if (lodLv != PartAsset.LodLv.lod0 && (lodLv == PartAsset.LodLv.lod2 || lodLv == PartAsset.LodLv.lod5))
		{
			material.SetShaderPassEnabled("OutlineGBuffer", enabled: false);
		}
	}

	public void Dispose(bool useForceUnload = false)
	{
		if (useForceUnload)
		{
			m_opHandle.Dispose(AssetManager.forceDisposeDelay);
		}
		else
		{
			m_opHandle.Dispose();
		}
		foreach (KeyValuePair<int, Material[]> item in insMaterialMap)
		{
			Material[] value = item.Value;
			if (value != null)
			{
				foreach (Material obj in value)
				{
					AssetManager.Instance.DestroyInstantiatedObj(obj);
				}
			}
		}
		insMaterialMap.Clear();
		partAsset = null;
		m_callback = null;
		isLoading = false;
	}

	public SkinQuality GetSkinQuality()
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			switch (lodLv)
			{
			case PartAsset.LodLv.extra:
			case PartAsset.LodLv.lod0:
			case PartAsset.LodLv.lod1:
			case PartAsset.LodLv.lod2:
			case PartAsset.LodLv.lod3:
			case PartAsset.LodLv.lod4:
			case PartAsset.LodLv.extramobile:
				return SkinQuality.Bone4;
			case PartAsset.LodLv.lod5:
				return SkinQuality.Bone2;
			}
		}
		else
		{
			switch (lodLv)
			{
			case PartAsset.LodLv.extra:
			case PartAsset.LodLv.lod0:
			case PartAsset.LodLv.lod1:
			case PartAsset.LodLv.extramobile:
				return SkinQuality.Bone4;
			case PartAsset.LodLv.lod2:
				return SkinQuality.Bone2;
			case PartAsset.LodLv.lod3:
			case PartAsset.LodLv.lod4:
				return SkinQuality.Bone4;
			case PartAsset.LodLv.lod5:
				return SkinQuality.Bone2;
			}
		}
		return SkinQuality.Bone2;
	}
}
