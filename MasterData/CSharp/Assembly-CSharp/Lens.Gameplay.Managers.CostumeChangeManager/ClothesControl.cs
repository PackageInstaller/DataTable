using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class ClothesControl
{
	public enum EClothesRegion
	{
		None = 0,
		Cloth = 1,
		Head = 2,
		Breast = 3,
		Back = 4,
		Weapon = 5,
		Stocking = 99
	}

	public struct SStockingInfo(int configId, int value, bool bUse = false)
	{
		public int configId = configId;

		public int value = value;

		public bool bUse = bUse;
	}

	private const string CLOTHES_RENDERER_PREFIX = "_Cloth_";

	private Dictionary<EClothesRegion, List<ClothesData>> clothesDict = new Dictionary<EClothesRegion, List<ClothesData>>();

	private readonly Dictionary<GameObject, List<CharacterShadowFeature.RenderUnit>> m_clothesShadowRenderUnits = new Dictionary<GameObject, List<CharacterShadowFeature.RenderUnit>>();

	private IModel m_model;

	private BiologyAvatar m_bioAvatar;

	public ClothesControl(IModel model)
		: this(model, null)
	{
	}

	public ClothesControl(IModel model, BiologyAvatar bioAvatar)
	{
		m_model = model;
		m_bioAvatar = bioAvatar;
		clothesDict.Clear();
	}

	public List<GameObject> GetClothesAtRegion(EClothesRegion region)
	{
		if (!clothesDict.ContainsKey(region))
		{
			return null;
		}
		List<GameObject> list = new List<GameObject>();
		foreach (ClothesData item in clothesDict.get_Item(region))
		{
			list.Add(item.prefab);
		}
		return list;
	}

	public GameObject GetClothesPrefab(EClothesRegion region, string prefabPath)
	{
		if (!clothesDict.ContainsKey(region) || string.IsNullOrEmpty(prefabPath))
		{
			return null;
		}
		foreach (ClothesData item in clothesDict.get_Item(region))
		{
			if (item.prefabPath.EndsWith(prefabPath + ".prefab") && item.prefab != null)
			{
				return item.prefab;
			}
		}
		return null;
	}

	public void AddClothes(ClothesData clothesData)
	{
		EClothesRegion regionName = clothesData.regionName;
		if (clothesData.prefab == null)
		{
			if (AzurAssets.CheckLocationValid(clothesData.prefabPath))
			{
				GameObject prefab = PrefabManager.Instance.Instantiate(clothesData.prefabPath, EAssetOperationModule.None);
				clothesData.prefab = prefab;
				Transform transform = m_model.GetTransform(clothesData.regionPath);
				clothesData.prefab.transform.Reset(transform);
				clothesData.prefab.transform.localPosition = clothesData.posOffset;
				clothesData.prefab.transform.localEulerAngles = clothesData.rotOffset;
				clothesData.prefab.transform.localScale = clothesData.scale;
			}
			else
			{
				MJLog.LogError("Clothes prefab not found:{0} ", clothesData.prefabPath);
			}
		}
		RegisterClothesRenderers(clothesData.prefab, regionName);
		RegisterShadowRenderers(clothesData.prefab, regionName);
		if (clothesDict.TryGetValue(regionName, out var value))
		{
			value.Add(clothesData);
			return;
		}
		clothesDict.Add(regionName, new List<ClothesData> { clothesData });
	}

	public void RemoveClothes(EClothesRegion regionName)
	{
		if (clothesDict.ContainsKey(regionName))
		{
			for (int i = 0; i < clothesDict.get_Item(regionName).Count; i++)
			{
				UnregisterShadowRenderers(clothesDict.get_Item(regionName).get_Item(i).prefab);
				UnregisterClothesRenderers(clothesDict.get_Item(regionName).get_Item(i).prefab);
				PrefabManager.Instance.Destroy(clothesDict.get_Item(regionName).get_Item(i).prefab);
				ClassManager.Free(clothesDict.get_Item(regionName).get_Item(i));
			}
			clothesDict.Remove(regionName);
		}
	}

	private void RegisterClothesRenderers(GameObject prefab, EClothesRegion region)
	{
		if (prefab == null || m_bioAvatar == null)
		{
			return;
		}
		RenderBevAgent renderBevAgent = m_bioAvatar.modelControl?.renderBev;
		RendererHashList rendererHashList = m_bioAvatar.skinRenderer?.rendererMap;
		string text = "_Cloth_" + region.ToString() + "_";
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer == null)
			{
				continue;
			}
			if (renderer is SkinnedMeshRenderer skinnedMeshRenderer)
			{
				if (rendererHashList != null)
				{
					if (!skinnedMeshRenderer.name.StartsWith("_Cloth_"))
					{
						skinnedMeshRenderer.name = text + skinnedMeshRenderer.name;
					}
					if (!rendererHashList.ContainsKey(skinnedMeshRenderer.name))
					{
						rendererHashList.Add(skinnedMeshRenderer);
					}
				}
				renderBevAgent?.SyncRendererState(skinnedMeshRenderer);
			}
			else if ((object)renderer != null)
			{
				renderBevAgent?.AddDynamicRenderer(renderer);
			}
		}
	}

	private void RegisterShadowRenderers(GameObject prefab, EClothesRegion region)
	{
		if (prefab == null || m_bioAvatar == null)
		{
			return;
		}
		ShadowBevAgent shadowBevAgent = m_bioAvatar.modelControl?.shadowBev;
		if (shadowBevAgent == null || m_clothesShadowRenderUnits.ContainsKey(prefab))
		{
			return;
		}
		List<CharacterShadowFeature.RenderUnit> list = new List<CharacterShadowFeature.RenderUnit>();
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer == null) && renderer is MeshRenderer)
			{
				ShadowBevAgent.IngestRenderUnit(renderer, list);
			}
		}
		m_clothesShadowRenderUnits.Add(prefab, list);
		shadowBevAgent.RefreshRenderUnits(list);
	}

	private void UnregisterShadowRenderers(GameObject prefab)
	{
		if (!(prefab == null) && m_clothesShadowRenderUnits.TryGetValue(prefab, out var value))
		{
			m_bioAvatar?.modelControl?.shadowBev?.RemoveRenderUnits(value);
			m_clothesShadowRenderUnits.Remove(prefab);
		}
	}

	private void UnregisterClothesRenderers(GameObject prefab)
	{
		if (prefab == null || m_bioAvatar == null)
		{
			return;
		}
		RenderBevAgent renderBevAgent = m_bioAvatar.modelControl?.renderBev;
		RendererHashList rendererHashList = m_bioAvatar.skinRenderer?.rendererMap;
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer == null))
			{
				if (renderer is SkinnedMeshRenderer value)
				{
					rendererHashList?.Remove(value);
				}
				else if (renderer is MeshRenderer)
				{
					renderBevAgent?.RemoveDynamicRenderer(renderer);
				}
			}
		}
	}

	public void ClearAllClothes()
	{
		RemoveClothes(EClothesRegion.Head);
		RemoveClothes(EClothesRegion.Breast);
		RemoveClothes(EClothesRegion.Back);
	}
}
