using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Gameplay.Manager.AvatarManager.Runtime.Core;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class MeshCombiner : MonoBehaviour
{
	protected List<SkinnedMeshCombiner.CombineInstance> combinedMeshList;

	protected List<AvatarData.GeneratedMaterial> combinedMaterialList;

	private AvatarData _avatarData;

	private int atlasResolution;

	private int currentRendererIndex;

	private SkinnedMeshRenderer[] renderers;

	protected void EnsureAvatarDataSetup(AvatarData avatarData)
	{
		if (avatarData.umaRecipe != null)
		{
			avatarData.umaRecipe.UpdateMeshHideMasks();
		}
		if (avatarData.umaRoot == null)
		{
			avatarData.SetupSkeleton();
		}
		if (!(avatarData.umaRoot != null))
		{
			return;
		}
		avatarData.CleanMesh(destroyRenderer: false);
		if (avatarData.rendererCount == avatarData.generatedMaterials.rendererAssets.Count && avatarData.AreRenderersEqual(avatarData.generatedMaterials.rendererAssets))
		{
			renderers = avatarData.GetRenderers();
			return;
		}
		SkinnedMeshRenderer[] array = avatarData.GetRenderers();
		Transform globalTransform = avatarData.GetGlobalTransform();
		renderers = new SkinnedMeshRenderer[avatarData.generatedMaterials.rendererAssets.Count];
		for (int i = 0; i < avatarData.generatedMaterials.rendererAssets.Count; i++)
		{
			if (array != null && array.Length > i)
			{
				renderers[i] = array[i];
				if (avatarData.generatedMaterials.rendererAssets.get_Item(i) != null)
				{
					avatarData.generatedMaterials.rendererAssets.get_Item(i).ApplySettingsToRenderer(renderers[i]);
				}
				else
				{
					avatarData.ResetRendererSettings(i);
				}
				continue;
			}
			RendererAsset rendererAsset = avatarData.generatedMaterials.rendererAssets.get_Item(i);
			if (rendererAsset == null)
			{
				rendererAsset = avatarData.defaultRendererAsset;
			}
			renderers[i] = MakeRenderer(i, globalTransform, rendererAsset);
		}
		if (array != null)
		{
			for (int j = avatarData.generatedMaterials.rendererAssets.Count; j < array.Length; j++)
			{
				array[j].bones = new Transform[0];
				AvatarUtils.DestroySceneObject(array[j].sharedMesh);
			}
		}
		avatarData.SetRenderers(renderers);
		avatarData.SetRendererAssets(avatarData.generatedMaterials.rendererAssets.ToArray());
	}

	private SkinnedMeshRenderer MakeRenderer(int i, Transform rootBone, RendererAsset rendererAsset = null)
	{
		Transform transform = _avatarData.transform.Find((i == 0) ? "SkinnedRenderer" : ("SkinnedRenderer " + i));
		if (transform == null)
		{
			transform = new GameObject((i == 0) ? "SkinnedRenderer" : ("SkinnedRenderer " + i)).transform;
		}
		transform.parent = _avatarData.transform;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
		transform.localScale = Vector3.one;
		transform.gameObject.layer = _avatarData.gameObject.layer;
		SkinnedMeshRenderer skinnedMeshRenderer = transform.gameObject.GetComponent<SkinnedMeshRenderer>();
		if (skinnedMeshRenderer == null)
		{
			skinnedMeshRenderer = transform.gameObject.AddComponent<SkinnedMeshRenderer>();
		}
		skinnedMeshRenderer.enabled = false;
		skinnedMeshRenderer.sharedMesh = AssetManager.Instance.NewMesh("MeshCombiner");
		skinnedMeshRenderer.updateWhenOffscreen = true;
		skinnedMeshRenderer.rootBone = rootBone;
		skinnedMeshRenderer.quality = SkinQuality.Auto;
		skinnedMeshRenderer.sharedMesh.name = ((i == 0) ? "SkinnedMesh" : ("SkinnedMesh " + i));
		if (rendererAsset != null)
		{
			rendererAsset.ApplySettingsToRenderer(skinnedMeshRenderer);
		}
		return skinnedMeshRenderer;
	}

	public void UpdateUMAMesh(bool updatedAtlas, AvatarData avatarData, int atlasResolution)
	{
		_avatarData = avatarData;
		this.atlasResolution = atlasResolution;
		combinedMeshList = new List<SkinnedMeshCombiner.CombineInstance>(avatarData.umaRecipe.slotDataList.Length);
		combinedMaterialList = new List<AvatarData.GeneratedMaterial>();
		EnsureAvatarDataSetup(avatarData);
		avatarData.skeleton.BeginSkeletonUpdate();
		for (currentRendererIndex = 0; currentRendererIndex < avatarData.generatedMaterials.rendererAssets.Count; currentRendererIndex++)
		{
			combinedMeshList.Clear();
			combinedMaterialList.Clear();
			BuildCombineInstances();
			if (combinedMeshList.Count == 1)
			{
				SkinnedMeshCombiner.ShallowInstanceMesh(combinedMeshList.get_Item(0).meshData, combinedMeshList.get_Item(0).triangleMask).ApplyDataToUnityMesh(renderers[currentRendererIndex], avatarData.skeleton);
				if (avatarData.recipe.raceData.customBoneNames != null)
				{
					for (int i = 0; i < avatarData.recipe.raceData.customBoneNames.Length; i++)
					{
						CustomBoneData customBoneData = avatarData.recipe.raceData.customBoneNames[i];
						avatarData.skeleton.AddCustomBone(customBoneData.parent, customBoneData.boneName);
					}
				}
			}
			else
			{
				MeshData meshData = new MeshData();
				meshData.ClaimSharedBuffers();
				meshData.subMeshCount = 0;
				meshData.vertexCount = 0;
				SkinnedMeshCombiner.CombineMeshes(meshData, combinedMeshList.ToArray(), avatarData.blendShapeSettings);
				if (updatedAtlas)
				{
					RecalculateUV(meshData);
				}
				meshData.ApplyDataToUnityMesh(renderers[currentRendererIndex], avatarData.skeleton);
				if (avatarData.recipe.raceData.customBoneNames != null)
				{
					for (int j = 0; j < avatarData.recipe.raceData.customBoneNames.Length; j++)
					{
						CustomBoneData customBoneData2 = avatarData.recipe.raceData.customBoneNames[j];
						avatarData.skeleton.AddCustomBone(customBoneData2.parent, customBoneData2.boneName);
					}
				}
				for (int k = 0; k < avatarData.recipe.slotDataList.Length; k++)
				{
					if (avatarData.recipe.slotDataList[k].EyeData != null && avatarData.recipe.slotDataList[k].EyeData.isEnable)
					{
						for (int l = 0; l < avatarData.recipe.slotDataList[k].EyeData.eyeBones.Length; l++)
						{
							EyeBone eyeBone = avatarData.recipe.slotDataList[k].EyeData.eyeBones[l];
							avatarData.skeleton.AddCustomBone(eyeBone.parentName, eyeBone.boneName);
							int nameHash = AvatarUtils.StringToHash(eyeBone.boneName);
							avatarData.skeleton.Set(nameHash, eyeBone.pos, Vector3.one, eyeBone.rotation);
						}
					}
				}
				meshData.ReleaseSharedBuffers();
			}
			Material[] array = new Material[combinedMaterialList.Count];
			for (int m = 0; m < combinedMaterialList.Count; m++)
			{
				array[m] = combinedMaterialList.get_Item(m).material;
				combinedMaterialList.get_Item(m).skinnedMeshRenderer = renderers[currentRendererIndex];
			}
			renderers[currentRendererIndex].sharedMaterials = array;
		}
		avatarData.umaRecipe.ClearDNAConverters();
		for (int n = 0; n < avatarData.umaRecipe.slotDataList.Length; n++)
		{
			SlotData slotData = avatarData.umaRecipe.slotDataList[n];
			if (slotData != null)
			{
				avatarData.umaRecipe.AddDNAUpdater(slotData.asset.slotDNA);
			}
		}
		avatarData.firstBake = false;
	}

	protected void BuildCombineInstances()
	{
		int num = 0;
		for (int i = 0; i < _avatarData.generatedMaterials.materials.Count; i++)
		{
			RendererAsset rendererAsset = _avatarData.GetRendererAsset(currentRendererIndex);
			AvatarData.GeneratedMaterial generatedMaterial = _avatarData.generatedMaterials.materials.get_Item(i);
			if (generatedMaterial.rendererAsset != rendererAsset)
			{
				continue;
			}
			combinedMaterialList.Add(generatedMaterial);
			generatedMaterial.materialIndex = i;
			for (int j = 0; j < generatedMaterial.materialFragments.Count; j++)
			{
				AvatarData.MaterialFragment materialFragment = generatedMaterial.materialFragments.get_Item(j);
				SlotData slotData = materialFragment.slotData;
				SkinnedMeshCombiner.CombineInstance combineInstance = new SkinnedMeshCombiner.CombineInstance();
				combineInstance.meshData = slotData.asset.meshData;
				combineInstance.submeshIndex = slotData.asset.subMeshIndex;
				if (slotData.meshHideMask != null)
				{
					combineInstance.triangleMask = slotData.meshHideMask;
				}
				combineInstance.targetSubmeshIndices = new int[combineInstance.meshData.subMeshCount];
				for (int k = 0; k < combineInstance.meshData.subMeshCount; k++)
				{
					combineInstance.targetSubmeshIndices[k] = -1;
				}
				combineInstance.targetSubmeshIndices[slotData.asset.subMeshIndex] = num;
				combinedMeshList.Add(combineInstance);
				if (slotData.asset.SlotAtlassed != null)
				{
					slotData.asset.SlotAtlassed.Invoke(_avatarData, slotData, generatedMaterial.material, materialFragment.atlasRegion);
				}
			}
			num++;
		}
	}

	protected void RecalculateUV(MeshData mesh)
	{
		int num = 0;
		for (int i = 0; i < _avatarData.generatedMaterials.materials.Count; i++)
		{
			AvatarData.GeneratedMaterial generatedMaterial = _avatarData.generatedMaterials.materials.get_Item(i);
			if (generatedMaterial.rendererAsset != _avatarData.GetRendererAsset(currentRendererIndex))
			{
				continue;
			}
			if (generatedMaterial.avatarMaterial.materialType != AvatarMaterial.MaterialType.Atlas)
			{
				foreach (AvatarData.MaterialFragment materialFragment2 in generatedMaterial.materialFragments)
				{
					int num2 = materialFragment2.slotData.asset.meshData.vertices.Length;
					num += num2;
				}
				continue;
			}
			for (int j = 0; j < generatedMaterial.materialFragments.Count; j++)
			{
				AvatarData.MaterialFragment materialFragment = generatedMaterial.materialFragments.get_Item(j);
				Rect atlasRegion = materialFragment.atlasRegion;
				int num3 = materialFragment.slotData.asset.meshData.vertices.Length;
				float num4 = atlasRegion.xMin / (float)atlasResolution;
				float num5 = atlasRegion.xMax / (float)atlasResolution - num4;
				float num6 = atlasRegion.yMin / (float)atlasResolution;
				float num7 = atlasRegion.yMax / (float)atlasResolution - num6;
				if (materialFragment.isRectShared && materialFragment.slotData.useAtlasOverlay)
				{
					OverlayData overlayData = null;
					if (materialFragment.slotData.slotName != null)
					{
						foreach (OverlayData overlay in materialFragment.overlayList)
						{
							if (overlay.overlayName.Contains(materialFragment.slotData.slotName))
							{
								overlayData = overlay;
								break;
							}
						}
					}
					if (null != overlayData && overlayData.rect != Rect.zero)
					{
						Vector2 vector = overlayData.rect.size * generatedMaterial.resolutionScale;
						float num8 = overlayData.rect.x * generatedMaterial.resolutionScale.x;
						float num9 = overlayData.rect.y * generatedMaterial.resolutionScale.x;
						num4 += num8 / generatedMaterial.cropResolution.x;
						num5 = vector.x / generatedMaterial.cropResolution.x;
						num6 += num9 / generatedMaterial.cropResolution.y;
						num7 = vector.y / generatedMaterial.cropResolution.y;
					}
				}
				while (num3-- > 0)
				{
					mesh.uv[num].x = num4 + num5 * mesh.uv[num].x;
					mesh.uv[num].y = num6 + num7 * mesh.uv[num].y;
					num++;
				}
			}
		}
	}

	public void Preprocess(AvatarData avatarData)
	{
	}
}
