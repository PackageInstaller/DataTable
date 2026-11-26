using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class GeneratorPro
{
	private struct PackSize
	{
		public int Width;

		public int Height;

		public bool success;

		public int xMax;

		public int yMax;
	}

	private struct SizeInt
	{
		public int Width;

		public int Height;
	}

	private class GeneratedMaterialLookupKey : IEquatable<GeneratedMaterialLookupKey>
	{
		public List<OverlayData> overlayList;

		public RendererAsset rendererAsset;

		public override int GetHashCode()
		{
			if (overlayList != null)
			{
				return overlayList.GetHashCode();
			}
			return base.GetHashCode();
		}

		public bool Equals(GeneratedMaterialLookupKey other)
		{
			if (overlayList == other.overlayList)
			{
				return rendererAsset == other.rendererAsset;
			}
			return false;
		}
	}

	public class MaterialDefinitionComparer : IComparer<AvatarData.MaterialFragment>
	{
		public int Compare(AvatarData.MaterialFragment x, AvatarData.MaterialFragment y)
		{
			return y.size - x.size;
		}
	}

	private TextureProcessPro2 textureProcesser;

	private CustomColorProcess m_customColorProcesser;

	private MaxRectsBinPack packTexture;

	private GeneratorBase _generator;

	private AvatarData _avatarData;

	private Texture[] backUpTexture;

	private bool updateMaterialList;

	private int scaleFactor;

	private MaterialDefinitionComparer comparer = new MaterialDefinitionComparer();

	private List<AvatarData.GeneratedMaterial> generatedMaterials;

	private List<RendererAsset> uniqueRenderers = new List<RendererAsset>();

	private List<AvatarData.GeneratedMaterial> atlassedMaterials = new List<AvatarData.GeneratedMaterial>(20);

	private Dictionary<GeneratedMaterialLookupKey, AvatarData.GeneratedMaterial> generatedMaterialLookup;

	private AvatarData.GeneratedMaterial FindOrCreateGeneratedMaterial(AvatarMaterial avatarMaterial, RendererAsset renderer = null)
	{
		if (avatarMaterial.materialType == AvatarMaterial.MaterialType.Atlas)
		{
			foreach (AvatarData.GeneratedMaterial atlassedMaterial in atlassedMaterials)
			{
				if (atlassedMaterial.avatarMaterial == avatarMaterial && atlassedMaterial.rendererAsset == renderer)
				{
					return atlassedMaterial;
				}
				if (atlassedMaterial.avatarMaterial.Equals(avatarMaterial) && atlassedMaterial.rendererAsset == renderer)
				{
					return atlassedMaterial;
				}
			}
		}
		AvatarData.GeneratedMaterial generatedMaterial = new AvatarData.GeneratedMaterial();
		generatedMaterial.rendererAsset = renderer;
		generatedMaterial.avatarMaterial = avatarMaterial;
		generatedMaterial.material = AssetManager.Instance.Instantiate("GeneratorPro", avatarMaterial.material);
		generatedMaterial.material.name = avatarMaterial.material.name;
		generatedMaterial.material.CopyPropertiesFromMaterial(avatarMaterial.material);
		atlassedMaterials.Add(generatedMaterial);
		generatedMaterials.Add(generatedMaterial);
		return generatedMaterial;
	}

	protected bool IsUVCoordinates(Rect r)
	{
		if (r.width == 0f || r.height == 0f)
		{
			return false;
		}
		if (r.width <= 1f && r.height <= 1f)
		{
			return true;
		}
		return false;
	}

	protected Rect ScaleToBase(Rect r, Texture BaseTexture)
	{
		if (!BaseTexture)
		{
			return r;
		}
		float num = BaseTexture.width;
		float num2 = BaseTexture.height;
		return new Rect(r.x * num, r.y * num2, r.width * num, r.height * num2);
	}

	protected void Start()
	{
		if (generatedMaterialLookup == null)
		{
			generatedMaterialLookup = new Dictionary<GeneratedMaterialLookupKey, AvatarData.GeneratedMaterial>(20);
		}
		else
		{
			generatedMaterialLookup.Clear();
		}
		backUpTexture = _avatarData.backUpTextures();
		_avatarData.CleanTextures();
		generatedMaterials = new List<AvatarData.GeneratedMaterial>(20);
		atlassedMaterials.Clear();
		uniqueRenderers.Clear();
		SlotData[] slotDataList = _avatarData.umaRecipe.slotDataList;
		foreach (SlotData slotData in slotDataList)
		{
			if (slotData == null || slotData.Suppressed)
			{
				continue;
			}
			if (!uniqueRenderers.Contains(slotData.rendererAsset))
			{
				uniqueRenderers.Add(slotData.rendererAsset);
			}
			if (slotData.asset.meshData != null && slotData.OverlayCount == 0 && _generator.defaultOverlaydata != null)
			{
				slotData.AddOverlay(_generator.defaultOverlaydata);
			}
			OverlayData overlay = slotData.GetOverlay(0);
			if (!(slotData.material != null) || !(overlay != null))
			{
				continue;
			}
			GeneratedMaterialLookupKey generatedMaterialLookupKey = new GeneratedMaterialLookupKey
			{
				overlayList = slotData.GetOverlayList(),
				rendererAsset = slotData.rendererAsset
			};
			if (!generatedMaterialLookup.TryGetValue(generatedMaterialLookupKey, out var value))
			{
				value = FindOrCreateGeneratedMaterial(slotData.material, slotData.rendererAsset);
				generatedMaterialLookup.Add(generatedMaterialLookupKey, value);
			}
			int num = 0;
			for (int j = 0; j < slotData.OverlayCount; j++)
			{
				if (slotData.GetOverlay(j) != null)
				{
					num++;
				}
			}
			AvatarData.MaterialFragment materialFragment = new AvatarData.MaterialFragment();
			materialFragment.baseOverlay = new AvatarData.textureData();
			materialFragment.avatarMaterial = slotData.material;
			if (overlay.isEmpty)
			{
				materialFragment.isNoTextures = true;
			}
			else
			{
				materialFragment.baseOverlay.textureList = overlay.textureArray;
				materialFragment.baseOverlay.alphaTexture = overlay.alphaMask;
				materialFragment.baseOverlay.toAtlas = overlay.toAtlas;
				materialFragment.baseOverlay.overlayType = overlay.overlayType;
				materialFragment.baseColor = overlay.colorData.color;
				materialFragment.size = overlay.pixelCount;
				materialFragment.overlays = new AvatarData.textureData[num - 1];
				materialFragment.overlayColors = new Color32[num - 1];
				materialFragment.rects = new Rect[num - 1];
				materialFragment.overlayData = new OverlayData[num];
				materialFragment.channelMask = new Color[num][];
				materialFragment.channelAdditiveMask = new Color[num][];
				materialFragment.overlayData[0] = slotData.GetOverlay(0);
				materialFragment.channelMask[0] = slotData.GetOverlay(0).colorData.channelMask;
				materialFragment.channelAdditiveMask[0] = slotData.GetOverlay(0).colorData.channelAdditiveMask;
			}
			materialFragment.slotData = slotData;
			int num2 = 0;
			for (int k = 1; k < slotData.OverlayCount; k++)
			{
				OverlayData overlay2 = slotData.GetOverlay(k);
				if (!(overlay2 == null))
				{
					if (IsUVCoordinates(overlay2.rect))
					{
						materialFragment.rects[num2] = ScaleToBase(overlay2.rect, overlay.textureArray[0]);
					}
					else
					{
						materialFragment.rects[num2] = overlay2.rect;
					}
					materialFragment.overlays[num2] = new AvatarData.textureData();
					materialFragment.overlays[num2].textureList = overlay2.textureArray;
					materialFragment.overlays[num2].alphaTexture = overlay2.alphaMask;
					materialFragment.overlays[num2].overlayType = overlay2.overlayType;
					materialFragment.overlayColors[num2] = overlay2.colorData.color;
					num2++;
					materialFragment.overlayData[num2] = overlay2;
					materialFragment.channelMask[num2] = overlay2.colorData.channelMask;
					materialFragment.channelAdditiveMask[num2] = overlay2.colorData.channelAdditiveMask;
				}
			}
			materialFragment.overlayList = generatedMaterialLookupKey.overlayList;
			materialFragment.isRectShared = false;
			for (int l = 0; l < value.materialFragments.Count; l++)
			{
				if (materialFragment.overlayList == value.materialFragments.get_Item(l).overlayList)
				{
					materialFragment.isRectShared = true;
					materialFragment.rectFragment = value.materialFragments.get_Item(l);
					break;
				}
			}
			value.materialFragments.Add(materialFragment);
		}
		for (int m = 0; m < generatedMaterials.Count; m++)
		{
			AvatarData.GeneratedMaterial generatedMaterial = generatedMaterials.get_Item(m);
			for (int n = 0; n < generatedMaterial.materialFragments.Count; n++)
			{
				AvatarData.MaterialFragment materialFragment2 = generatedMaterial.materialFragments.get_Item(n);
				if (materialFragment2.overlayData == null || materialFragment2.overlayData.Length == 0)
				{
					continue;
				}
				OverlayData overlayData = materialFragment2.overlayData[0];
				if (!overlayData.colorData.HasProperties)
				{
					continue;
				}
				foreach (AvatarProperty shaderProperty in overlayData.colorData.PropertyBlock.shaderProperties)
				{
					if (generatedMaterial.material.HasProperty(shaderProperty.name))
					{
						shaderProperty.Apply(generatedMaterial.material);
					}
				}
			}
			if (generatedMaterial.avatarMaterial.shaderParms == null)
			{
				continue;
			}
			for (int num3 = 0; num3 < generatedMaterial.avatarMaterial.shaderParms.Length; num3++)
			{
				AvatarMaterial.ShaderParms shaderParms = generatedMaterial.avatarMaterial.shaderParms[num3];
				if (!generatedMaterial.material.HasProperty(shaderParms.ParameterName))
				{
					continue;
				}
				OverlayColorData[] sharedColors = _avatarData.umaRecipe.sharedColors;
				foreach (OverlayColorData overlayColorData in sharedColors)
				{
					if (overlayColorData.name == shaderParms.ColorName)
					{
						generatedMaterial.material.SetColor(shaderParms.ParameterName, overlayColorData.color);
						break;
					}
				}
			}
		}
		packTexture = new MaxRectsBinPack(_generator.atlasResolution, _generator.atlasResolution, rotations: false);
	}

	public void ProcessTexture(GeneratorBase generator, AvatarData avatarData, bool updateMaterialList, int InitialScaleFactor)
	{
		_generator = generator;
		_avatarData = avatarData;
		this.updateMaterialList = updateMaterialList;
		scaleFactor = InitialScaleFactor;
		textureProcesser = new TextureProcessPro2();
		m_customColorProcesser = new CustomColorProcess();
		Start();
		_avatarData.generatedMaterials.rendererAssets = uniqueRenderers;
		_avatarData.generatedMaterials.materials = generatedMaterials;
		GenerateAtlasData();
		OptimizeAtlas();
		textureProcesser.ProcessTexture(avatarData, generator);
		m_customColorProcesser.ProcessMatCustomColor(avatarData);
		CleanBackUpTextures();
		UpdateUV();
		if (!updateMaterialList)
		{
			return;
		}
		for (int i = 0; i < _avatarData.rendererCount; i++)
		{
			SkinnedMeshRenderer renderer = _avatarData.GetRenderer(i);
			Material[] sharedMaterials = renderer.sharedMaterials;
			Material[] array = new Material[sharedMaterials.Length];
			List<AvatarData.GeneratedMaterial> materials = _avatarData.generatedMaterials.materials;
			int num = 0;
			for (int j = 0; j < materials.Count; j++)
			{
				if (materials.get_Item(j).rendererAsset == _avatarData.GetRendererAsset(i))
				{
					AvatarUtils.DestroySceneObject(sharedMaterials[num]);
					array[num] = materials.get_Item(j).material;
					materials.get_Item(j).skinnedMeshRenderer = renderer;
					materials.get_Item(j).materialIndex = num;
					num++;
				}
			}
			renderer.sharedMaterials = array;
		}
	}

	private void CleanBackUpTextures()
	{
		for (int i = 0; i < backUpTexture.Length; i++)
		{
			if (backUpTexture[i] != null)
			{
				Texture texture = backUpTexture[i];
				if (texture is RenderTexture)
				{
					RenderTexture obj = texture as RenderTexture;
					obj.Release();
					AvatarUtils.DestroySceneObject(obj);
				}
				backUpTexture[i] = null;
			}
		}
	}

	private void GenerateAtlasData()
	{
		SizeInt area = default;
		float num = _generator.atlasResolution;
		Vector2 vector = Vector2.one / scaleFactor;
		Vector2 Scale = Vector2.one;
		bool flag = false;
		for (int i = 0; i < atlassedMaterials.Count; i++)
		{
			AvatarData.GeneratedMaterial generatedMaterial = atlassedMaterials.get_Item(i);
			if (generatedMaterial.avatarMaterial.channels == null || generatedMaterial.avatarMaterial.channels.Length == 0)
			{
				continue;
			}
			area.Width = _generator.atlasResolution;
			area.Height = _generator.atlasResolution;
			generatedMaterial.materialFragments.Sort(comparer);
			generatedMaterial.resolutionScale = vector;
			generatedMaterial.cropResolution = new Vector2(num, num);
			if (_generator.AtlasOverflowFitMethod == GeneratorBase.FitMethod.BestFitSquare)
			{
				flag = CalculateBestFitSquare(area, num, ref Scale, generatedMaterial);
			}
			else
			{
				while (!CalculateRects(generatedMaterial, area).success)
				{
					generatedMaterial.resolutionScale *= _generator.FitPercentageDecrease;
				}
			}
			UpdateSharedRect(generatedMaterial);
			if (flag)
			{
				generatedMaterial.resolutionScale = Scale * vector;
				UpdateAtlasRects(generatedMaterial, Scale);
			}
		}
	}

	private bool CalculateBestFitSquare(SizeInt area, float atlasRes, ref Vector2 Scale, AvatarData.GeneratedMaterial generatedMaterial)
	{
		PackSize packSize;
		while (true)
		{
			packSize = CalculateRects(generatedMaterial, area);
			if (packSize.success)
			{
				break;
			}
			int num = packSize.xMax + packSize.Width;
			int num2 = packSize.yMax + packSize.Height;
			if (area.Width < area.Height)
			{
				if (num <= area.Width)
				{
					area.Width += packSize.Width;
				}
				else
				{
					area.Width = num;
				}
			}
			else if (num2 <= area.Height)
			{
				area.Height += packSize.Height;
			}
			else
			{
				area.Height = num2;
			}
		}
		if (area.Width != _generator.atlasResolution || area.Height != _generator.atlasResolution)
		{
			float num3 = packSize.xMax;
			float num4 = packSize.yMax;
			Scale.x = atlasRes / num3;
			Scale.y = atlasRes / num4;
			return true;
		}
		return false;
	}

	private void UpdateAtlasRects(AvatarData.GeneratedMaterial generatedMaterial, Vector2 Scale)
	{
		for (int i = 0; i < generatedMaterial.materialFragments.Count; i++)
		{
			AvatarData.MaterialFragment materialFragment = generatedMaterial.materialFragments.get_Item(i);
			Vector2 vector = materialFragment.atlasRegion.position * Scale;
			Vector2 vector2 = (materialFragment.atlasRegion.size *= Scale);
			vector.x = Mathf.Ceil(vector.x);
			vector.y = Mathf.Ceil(vector.y);
			vector2.x = Mathf.Floor(vector2.x);
			vector2.y = Mathf.Floor(vector2.y);
			materialFragment.atlasRegion.Set(vector.x, vector.y, vector2.x, vector2.y);
		}
	}

	private void UpdateSharedRect(AvatarData.GeneratedMaterial generatedMaterial)
	{
		for (int i = 0; i < generatedMaterial.materialFragments.Count; i++)
		{
			AvatarData.MaterialFragment materialFragment = generatedMaterial.materialFragments.get_Item(i);
			if (materialFragment.isRectShared)
			{
				materialFragment.atlasRegion = materialFragment.rectFragment.atlasRegion;
			}
		}
	}

	private PackSize CalculateRects(AvatarData.GeneratedMaterial material, SizeInt area)
	{
		Rect rect = new Rect(0f, 0f, 0f, 0f);
		PackSize result = default;
		packTexture.Init(area.Width, area.Height, rotations: false);
		for (int i = 0; i < material.materialFragments.Count; i++)
		{
			AvatarData.MaterialFragment materialFragment = material.materialFragments.get_Item(i);
			if (materialFragment.isRectShared || materialFragment.isNoTextures)
			{
				continue;
			}
			int num = Mathf.FloorToInt((float)materialFragment.baseOverlay.textureList[0].width * material.resolutionScale.x * materialFragment.slotData.overlayScale);
			int num2 = Mathf.FloorToInt((float)materialFragment.baseOverlay.textureList[0].height * material.resolutionScale.y * materialFragment.slotData.overlayScale);
			if (num == 0 || num2 == 0)
			{
				materialFragment.atlasRegion = rect;
				materialFragment.atlasRegionDetails = null;
				continue;
			}
			materialFragment.atlasRegion = packTexture.Insert(num, num2, MaxRectsBinPack.FreeRectChoiceHeuristic.RectBestLongSideFit);
			result.Width = num;
			result.Height = num2;
			if (materialFragment.atlasRegion.xMax > (float)result.xMax)
			{
				result.xMax = (int)materialFragment.atlasRegion.xMax;
			}
			if (materialFragment.atlasRegion.yMax > (float)result.yMax)
			{
				result.yMax = (int)materialFragment.atlasRegion.yMax;
			}
			if (materialFragment.atlasRegion == rect)
			{
				if (_generator.fitAtlas)
				{
					result.success = false;
					return result;
				}
				if (Debug.isDebugBuild)
				{
					Debug.LogError("Atlas resolution is too small, not all textures will fit.", _avatarData.gameObject);
				}
			}
		}
		result.success = true;
		return result;
	}

	private bool OldCalculateRects(AvatarData.GeneratedMaterial material)
	{
		Rect rect = new Rect(0f, 0f, 0f, 0f);
		packTexture.Init(_generator.atlasResolution, _generator.atlasResolution, rotations: false);
		for (int i = 0; i < material.materialFragments.Count; i++)
		{
			AvatarData.MaterialFragment materialFragment = material.materialFragments.get_Item(i);
			if (materialFragment.isRectShared || materialFragment.isNoTextures)
			{
				continue;
			}
			int num = Mathf.FloorToInt((float)materialFragment.baseOverlay.textureList[0].width * material.resolutionScale.x * materialFragment.slotData.overlayScale);
			int num2 = Mathf.FloorToInt((float)materialFragment.baseOverlay.textureList[0].height * material.resolutionScale.y * materialFragment.slotData.overlayScale);
			if (num == 0 || num2 == 0)
			{
				materialFragment.atlasRegion = rect;
				continue;
			}
			materialFragment.atlasRegion = packTexture.Insert(num, num2, MaxRectsBinPack.FreeRectChoiceHeuristic.RectBestLongSideFit);
			if (materialFragment.atlasRegion == rect)
			{
				if (_generator.fitAtlas)
				{
					return false;
				}
				if (Debug.isDebugBuild)
				{
					Debug.LogError("Atlas resolution is too small, not all textures will fit.", _avatarData.gameObject);
				}
			}
		}
		return true;
	}

	private void OptimizeAtlas()
	{
		for (int i = 0; i < atlassedMaterials.Count; i++)
		{
			AvatarData.GeneratedMaterial generatedMaterial = atlassedMaterials.get_Item(i);
			if (generatedMaterial.avatarMaterial.IsEmpty)
			{
				continue;
			}
			Vector2 vector = new Vector2(0f, 0f);
			for (int j = 0; j < generatedMaterial.materialFragments.Count; j++)
			{
				if (generatedMaterial.materialFragments.get_Item(j).atlasRegion.xMax > vector.x)
				{
					vector.x = generatedMaterial.materialFragments.get_Item(j).atlasRegion.xMax;
				}
				if (generatedMaterial.materialFragments.get_Item(j).atlasRegion.yMax > vector.y)
				{
					vector.y = generatedMaterial.materialFragments.get_Item(j).atlasRegion.yMax;
				}
			}
			if (Mathf.Approximately(vector.x, 0f) || Mathf.Approximately(vector.y, 0f))
			{
				generatedMaterial.cropResolution = Vector2.zero;
				break;
			}
			Vector2 cropResolution = new Vector2(_generator.atlasResolution, _generator.atlasResolution);
			bool flag = false;
			while (!flag && (double)Mathf.Abs(vector.x) > 0.0001)
			{
				if (cropResolution.x * 0.5f >= vector.x)
				{
					cropResolution = new Vector2(cropResolution.x * 0.5f, cropResolution.y);
				}
				else
				{
					flag = true;
				}
			}
			flag = false;
			while (!flag && (double)Mathf.Abs(vector.y) > 0.0001)
			{
				if (cropResolution.y * 0.5f >= vector.y)
				{
					cropResolution = new Vector2(cropResolution.x, cropResolution.y * 0.5f);
				}
				else
				{
					flag = true;
				}
			}
			generatedMaterial.cropResolution = cropResolution;
		}
	}

	private void UpdateUV()
	{
		AvatarData.GeneratedMaterials generatedMaterials = _avatarData.generatedMaterials;
		for (int i = 0; i < generatedMaterials.materials.Count; i++)
		{
			AvatarData.GeneratedMaterial generatedMaterial = generatedMaterials.materials.get_Item(i);
			if (generatedMaterial.avatarMaterial.materialType == AvatarMaterial.MaterialType.Atlas)
			{
				Vector2 vector = new Vector2((float)_generator.atlasResolution / generatedMaterial.cropResolution.x, (float)_generator.atlasResolution / generatedMaterial.cropResolution.y);
				for (int j = 0; j < generatedMaterial.materialFragments.Count; j++)
				{
					Rect atlasRegion = generatedMaterial.materialFragments.get_Item(j).atlasRegion;
					atlasRegion.xMin *= vector.x;
					atlasRegion.xMax *= vector.x;
					atlasRegion.yMin *= vector.y;
					atlasRegion.yMax *= vector.y;
					generatedMaterial.materialFragments.get_Item(j).atlasRegion = atlasRegion;
				}
			}
		}
	}
}
