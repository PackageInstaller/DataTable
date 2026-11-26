using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapAirWallNode
{
	private const string PATH_AIRWALLNODE = "UI/MapMask/MaskPrefab/pre_airWallOverlay.prefab";

	private const string OUTLINE_NODE_NAME = "outline";

	private const string OUTLINE2_NODE_NAME = "outline2";

	private const string WIDTH_SCALER_SHADER_PROPERTY = "_WidthScaler";

	private const float WIDTH_SCALER_NUMERATOR = 0.2f;

	private const float WIDTH_SCALER_DENOMINATOR_OFFSET = 0.1f;

	private const float REFERENCE_MAP_SCALE = 4f;

	private const float MIN_MAP_SIZE = 1f;

	private static readonly Vector3 DEFAULT_LOCAL_SCALE = Vector3.one;

	private static readonly int WIDTH_SCALER_SHADER_PROPERTY_ID = Shader.PropertyToID("_WidthScaler");

	private GameObject m_go;

	private RectTransform m_trans;

	private LImage m_outlineImage;

	private LImage m_outline2Image;

	private Material m_outlineDefaultMaterial;

	private Material m_outline2DefaultMaterial;

	private Material m_outlineRuntimeMaterial;

	private Material m_outline2RuntimeMaterial;

	private GOLoader m_loader;

	private int m_areaId = -1;

	private string m_spritePath;

	private GOLoader loader
	{
		get
		{
			if (m_loader == null || m_loader.isDispose)
			{
				m_loader = PrefabManager.Instance.GetLoader("MapNode");
				m_loader.UpdateSetting(GetGOLoaderSetting());
			}
			return m_loader;
		}
	}

	public void Generate(RectTransform parent, MapBuilderData mapData)
	{
		if (parent == null || mapData == null || !TryGetSpritePath(mapData.m_areaId, out var spritePath))
		{
			OnDestroy();
			return;
		}
		m_areaId = mapData.m_areaId;
		if (EnsureNode(parent))
		{
			bool flag = !string.Equals(m_spritePath, spritePath);
			m_spritePath = spritePath;
			if (flag || GetLoadedSprite(m_outlineImage) == null || GetLoadedSprite(m_outline2Image) == null)
			{
				m_outlineImage?.LoadSprite(spritePath, isAtlas: false);
				m_outline2Image?.LoadSprite(spritePath, isAtlas: false);
			}
			RefreshState(mapData);
		}
	}

	public void RefreshState(MapBuilderData mapData)
	{
		if (mapData != null)
		{
			float widthScaler = CalculateWidthScaler(mapData);
			UpdateMaterialWidthScaler(EnsureMaterialInstance(m_outlineImage, ref m_outlineDefaultMaterial, ref m_outlineRuntimeMaterial, "outline"), "outline", widthScaler);
			UpdateMaterialWidthScaler(EnsureMaterialInstance(m_outline2Image, ref m_outline2DefaultMaterial, ref m_outline2RuntimeMaterial, "outline2"), "outline2", widthScaler);
		}
	}

	public void OnDestroy()
	{
		RestoreDefaultMaterial(m_outlineImage, m_outlineDefaultMaterial);
		RestoreDefaultMaterial(m_outline2Image, m_outline2DefaultMaterial);
		DestroyRuntimeMaterial(ref m_outlineRuntimeMaterial);
		DestroyRuntimeMaterial(ref m_outline2RuntimeMaterial);
		ReleaseImageBindings(m_outlineImage);
		ReleaseImageBindings(m_outline2Image);
		if (m_go != null)
		{
			m_loader?.Recycle(m_go);
		}
		m_go = null;
		m_trans = null;
		m_outlineImage = null;
		m_outline2Image = null;
		m_outlineDefaultMaterial = null;
		m_outline2DefaultMaterial = null;
		m_loader = null;
		m_areaId = -1;
		m_spritePath = null;
	}

	private void ReleaseImageBindings(LImage image)
	{
		if (image == null)
		{
			return;
		}
		try
		{
			image.SetSprite(null);
			image.overrideSprite = null;
		}
		catch (Exception)
		{
		}
	}

	private static float CalculateWidthScaler(MapBuilderData mapData)
	{
		float num = Mathf.Max(0f, mapData.imgScale);
		float num2 = 0.2f / (num + 0.1f);
		float num3 = 4f / mapData.scale;
		return num2 * num3;
	}

	private static bool TryGetSpritePath(int areaId, out string spritePath)
	{
		spritePath = null;
		TDWorldArea data = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(areaId);
		if (data.id == 0 || string.IsNullOrEmpty(data.areaBorderLine))
		{
			return false;
		}
		spritePath = data.areaBorderLine;
		return true;
	}

	public static bool HasConfig(int areaId)
	{
		string spritePath;
		return TryGetSpritePath(areaId, out spritePath);
	}

	private static GOLoaderSetting GetGOLoaderSetting()
	{
		return GOLoaderSetting.Get(20, 30, 5, 3, 60f);
	}

	private bool EnsureNode(RectTransform parent)
	{
		if (m_go == null)
		{
			m_go = loader.Spawn("UI/MapMask/MaskPrefab/pre_airWallOverlay.prefab");
			if (m_go == null)
			{
				MJLog.LogError("[MapAirWallNode] Generate failed. path={0}, areaId={1}", "UI/MapMask/MaskPrefab/pre_airWallOverlay.prefab", m_areaId);
				return false;
			}
		}
		if ((object)m_trans == null)
		{
			m_trans = m_go.GetComponent<RectTransform>();
		}
		if (m_trans == null)
		{
			MJLog.LogError("[MapAirWallNode] RectTransform missing. path={0}, areaId={1}", "UI/MapMask/MaskPrefab/pre_airWallOverlay.prefab", m_areaId);
			return false;
		}
		if ((object)m_outlineImage == null)
		{
			m_outlineImage = m_trans.Find("outline")?.GetComponent<LImage>();
		}
		if (m_outlineImage == null)
		{
			MJLog.LogError("[MapAirWallNode] Outline image missing. path={0}, areaId={1}, child={2}", "UI/MapMask/MaskPrefab/pre_airWallOverlay.prefab", m_areaId, "outline");
			return false;
		}
		if ((object)m_outline2Image == null)
		{
			m_outline2Image = m_trans.Find("outline2")?.GetComponent<LImage>();
		}
		if (m_outline2Image == null)
		{
			MJLog.LogError("[MapAirWallNode] Outline image missing. path={0}, areaId={1}, child={2}", "UI/MapMask/MaskPrefab/pre_airWallOverlay.prefab", m_areaId, "outline2");
			return false;
		}
		if (m_outlineDefaultMaterial == null && m_outlineImage.material != null)
		{
			m_outlineDefaultMaterial = m_outlineImage.material;
		}
		if (m_outlineImage.material == null && m_outlineDefaultMaterial != null)
		{
			m_outlineImage.material = m_outlineDefaultMaterial;
		}
		if (m_outline2DefaultMaterial == null && m_outline2Image.material != null)
		{
			m_outline2DefaultMaterial = m_outline2Image.material;
		}
		if (m_outline2Image.material == null && m_outline2DefaultMaterial != null)
		{
			m_outline2Image.material = m_outline2DefaultMaterial;
		}
		m_trans.SetParent(parent, worldPositionStays: false);
		m_trans.anchorMin = Vector2.zero;
		m_trans.anchorMax = Vector2.one;
		m_trans.offsetMin = Vector2.zero;
		m_trans.offsetMax = Vector2.zero;
		m_trans.localScale = DEFAULT_LOCAL_SCALE;
		m_trans.localRotation = Quaternion.identity;
		m_trans.localPosition = Vector3.zero;
		m_trans.SetSiblingIndex(Mathf.Min(1, parent.childCount - 1));
		return true;
	}

	private Material EnsureMaterialInstance(LImage image, ref Material defaultMaterial, ref Material runtimeMaterial, string nodeName)
	{
		if (image == null)
		{
			return null;
		}
		if (defaultMaterial == null && image.material != null)
		{
			defaultMaterial = image.material;
		}
		if (runtimeMaterial == null && defaultMaterial != null)
		{
			runtimeMaterial = AssetManager.Instance.NewMaterial("MapAirWallNode_" + nodeName, defaultMaterial);
		}
		if (runtimeMaterial != null && image.material != runtimeMaterial)
		{
			image.material = runtimeMaterial;
		}
		return runtimeMaterial ?? image.material;
	}

	private void UpdateMaterialWidthScaler(Material material, string nodeName, float widthScaler)
	{
		if (!(material == null) && material.HasProperty(WIDTH_SCALER_SHADER_PROPERTY_ID))
		{
			material.SetFloat(WIDTH_SCALER_SHADER_PROPERTY_ID, widthScaler);
		}
	}

	private static void RestoreDefaultMaterial(LImage image, Material defaultMaterial)
	{
		if (image != null && defaultMaterial != null)
		{
			image.material = defaultMaterial;
		}
	}

	private static void DestroyRuntimeMaterial(ref Material runtimeMaterial)
	{
		if (runtimeMaterial != null)
		{
			AssetManager.Instance.DestroyNewAsset(ref runtimeMaterial);
		}
	}

	private static Sprite GetLoadedSprite(LImage image)
	{
		if (!(image == null))
		{
			if (!(image.overrideSprite != null))
			{
				return image.sprite;
			}
			return image.overrideSprite;
		}
		return null;
	}
}
