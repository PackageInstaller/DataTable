using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework.Extension;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class AvatarPart
{
	public PartAsset.PartType partType;

	public string partName;

	public bool isUpdateBone;

	public List<RendererData> renderers = new List<RendererData>();

	public BiologyAvatar biologyAvatar;

	private AvatarLodPool cachedLodMap;

	private AvatarLod curLod;

	public Action<AvatarPart> onPartPreUpdated;

	public Action<AvatarPart> onPartUpdated;

	private List<CustomBase> m_customMatParamList;

	private bool m_isEmpty;

	private PartAsset.LodLv m_nextLodLv;

	public AvatarLodPool tempCachedLodMap => cachedLodMap;

	public PartAsset partAsset => curLod?.partAsset;

	public MeshData[] meshDatas => curLod?.meshDatas;

	public PartAsset.LodLv theoryLodLv => curLod?.targetLod ?? PartAsset.LodLv.None;

	public PartAsset.LodLv practicalLodLv => curLod?.lodLv ?? PartAsset.LodLv.None;

	public int rendererUsedCount => curLod?.rendererUsedCount ?? 0;

	public bool isLoading => curLod?.isLoading ?? false;

	public bool isLoaded
	{
		get
		{
			if (!m_isEmpty)
			{
				return curLod?.isValid ?? false;
			}
			return true;
		}
	}

	public List<CustomBase> customMatParamList => m_customMatParamList ?? (m_customMatParamList = new List<CustomBase>());

	public int currentBlendShapeCount { get; private set; } = -1;

	public AvatarPart(BiologyAvatar biologyAvatar, string partName)
	{
		this.biologyAvatar = biologyAvatar;
		this.partName = partName;
		PartAssetItem descPartAssetItem = PartIndexerManager.Instance.GetDescPartAssetItem(partName, PartAsset.LodLv.lod0);
		if (descPartAssetItem != null)
		{
			partType = descPartAssetItem.partType;
		}
	}

	public bool IsValid()
	{
		return biologyAvatar;
	}

	public void ApplyEnable(bool enable, ERenderLayer layer)
	{
		for (int i = 0; i < rendererUsedCount; i++)
		{
			if (enable)
			{
				renderers.get_Item(i).CancelEnable(layer);
			}
			else
			{
				renderers.get_Item(i).ApplyEnable(enable, layer);
			}
		}
	}

	public bool UpdateLod(PartAsset.LodLv targetLodLv, bool isSync = false)
	{
		if (targetLodLv == practicalLodLv || theoryLodLv == targetLodLv)
		{
			return false;
		}
		PartAssetItem descPartAssetItem = PartIndexerManager.Instance.GetDescPartAssetItem(partName, targetLodLv, partType != PartAsset.PartType.shadowproxy);
		m_isEmpty = descPartAssetItem == null;
		if (m_isEmpty)
		{
			MJLog.LogError("LOD查询失败: part={0}, requestLod={1}", partName, targetLodLv);
		}
		if (curLod?.item == descPartAssetItem)
		{
			return false;
		}
		if (isLoading)
		{
			m_nextLodLv = targetLodLv;
			return true;
		}
		m_nextLodLv = PartAsset.LodLv.None;
		if (cachedLodMap == null)
		{
			cachedLodMap = new AvatarLodPool();
		}
		if (curLod != null)
		{
			cachedLodMap.Put(curLod.targetLod, curLod);
			curLod = null;
		}
		if (!cachedLodMap.Get(targetLodLv, out curLod))
		{
			curLod = new AvatarLod(descPartAssetItem, targetLodLv);
		}
		curLod.Load(isSync, biologyAvatar.assetLoadPriority, UpdatePart);
		return true;
	}

	private void UpdatePart(AvatarLod lod)
	{
		if (lod.isValid && renderers != null)
		{
			onPartPreUpdated?.Invoke(this);
			for (int i = 0; i < renderers.Count; i++)
			{
				renderers.get_Item(i).ClearRendererData();
			}
			for (int j = 0; j < lod.rendererUsedCount; j++)
			{
				UpdateRenderer(lod, j);
			}
			onPartUpdated?.Invoke(this);
		}
		if (m_nextLodLv != PartAsset.LodLv.None)
		{
			UpdateLod(m_nextLodLv);
		}
	}

	private void UpdateRenderer(AvatarLod lod, int index)
	{
		MeshData meshData = lod.meshDatas[index];
		SkinnedMeshRenderer renderer = biologyAvatar.GetRenderer(meshData.meshName);
		if (!renderer)
		{
			return;
		}
		RendererData rendererData = null;
		bool flag = index >= renderers.Count;
		bool activeSelf = renderer.gameObject.activeSelf;
		AdditionAsset additionAsset = biologyAvatar.addition.additionAsset;
		if (flag)
		{
			if (partType == PartAsset.PartType.shadowproxy)
			{
				renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
			}
			else
			{
				renderer.shadowCastingMode = ShadowCastingMode.Off;
			}
			renderer.gameObject.ActiveTrans(isActive: false);
			rendererData = new RendererData(renderer, additionAsset);
			renderers.Add(rendererData);
		}
		else
		{
			rendererData = renderers.get_Item(index);
			rendererData.SetRenderer(renderer, additionAsset);
		}
		if (biologyAvatar.skinRenderer.UseHighQuality)
		{
			rendererData.SetSkinQuality(SkinQuality.Auto);
		}
		else
		{
			SkinQuality skinQuality = lod.GetSkinQuality();
			rendererData.SetSkinQuality(skinQuality);
		}
		Material[] insMaterialsByIndex = lod.GetInsMaterialsByIndex(index);
		UpdateRendererProperties(meshData, insMaterialsByIndex, index);
		UpdateBlockData(rendererData);
		if (flag)
		{
			renderer.gameObject.ActiveTrans(activeSelf);
		}
	}

	private void UpdateRendererProperties(MeshData meshData, Material[] materials, int index)
	{
		bool isUpdateBonePos = !Application.isPlaying || (biologyAvatar.bone.isUpdateBone && partType == PartAsset.PartType.eyelash);
		for (int i = 0; i < meshData.bones.Length; i++)
		{
			biologyAvatar.AddBone(meshData.bones[i], isBaseBone: false, isUpdateBonePos);
		}
		isUpdateBone = true;
		renderers.get_Item(index).hasShadows = meshData.hasShadows;
		renderers.get_Item(index).shadowPassIndex = meshData.shadowPassIndex;
		if (biologyAvatar.GetBones(meshData.useBoneHashes, out var trans))
		{
			renderers.get_Item(index).SetRendererData(meshData.mesh, materials, trans);
		}
		else
		{
			MJLog.LogError("错误meshName[ {0} | {1} | {2}] 未找到节点!!!!", partName, meshData.meshName, practicalLodLv);
		}
	}

	public void UpdateMaterialData(List<CustomBase> paramList)
	{
		customMatParamList.AddRange(paramList);
		for (int i = 0; i < customMatParamList.Count; i++)
		{
			foreach (RendererData renderer in renderers)
			{
				if (customMatParamList.get_Item(i).isBlock)
				{
					renderer.SetMaterialBlockData(customMatParamList.get_Item(i));
				}
				else
				{
					renderer.SetSharedMaterialData(customMatParamList.get_Item(i));
				}
			}
		}
	}

	public void GetAllInsMaterialNoAlloc(List<Material> list)
	{
		curLod?.GetAllInsMaterialNoAlloc(list);
	}

	public void ResetAllRendererBlockData()
	{
		foreach (RendererData renderer in renderers)
		{
			UpdateBlockData(renderer);
		}
	}

	public void UpdateBlockData(RendererData rendererData)
	{
		rendererData.SetCustomMaterialData(customMatParamList);
	}

	public int RefreshBlendShapeCount()
	{
		int num = 0;
		if ((bool)partAsset)
		{
			for (int i = 0; i < partAsset.meshDatas.Length; i++)
			{
				Mesh mesh = partAsset.meshDatas[i].mesh;
				if ((bool)mesh)
				{
					num += mesh.blendShapeCount;
				}
			}
		}
		currentBlendShapeCount = num;
		return num;
	}

	public void ClearBlendShape()
	{
		for (int i = 0; i < rendererUsedCount; i++)
		{
			if (renderers.get_Item(i).enabled)
			{
				renderers.get_Item(i).ClearBlendShape();
			}
		}
	}

	public void UpdateBone()
	{
		if (curLod == null)
		{
			return;
		}
		for (int i = 0; i < partAsset.meshDatas.Length; i++)
		{
			MeshData meshData = partAsset.meshDatas[i];
			bool isUpdateBonePos = !Application.isPlaying || (biologyAvatar.bone.isUpdateBone && partType == PartAsset.PartType.eyelash);
			for (int j = 0; j < meshData.bones.Length; j++)
			{
				biologyAvatar.AddBone(meshData.bones[j], isBaseBone: false, isUpdateBonePos);
			}
			if (biologyAvatar.GetBones(meshData.useBoneHashes, out var trans))
			{
				renderers.get_Item(i).SetBones(trans);
			}
			else
			{
				MJLog.LogError("错误meshName[ {0} | {1} | {2}] 未找到节点!!!!", partName, meshData.meshName, partAsset.lodLv);
			}
		}
		isUpdateBone = true;
	}

	public void ResetBonePosAndRotate(BoneSerializeData boneSerializeData)
	{
		MeshData[] array = partAsset.meshDatas;
		for (int i = 0; i < array.Length; i++)
		{
			BoneData[] bones = array[i].bones;
			foreach (BoneData boneData in bones)
			{
				Transform bone = boneSerializeData.GetBone(boneData.boneHash);
				if ((bool)bone)
				{
					Transform transform = bone.transform;
					transform.localPosition = boneData.localPosition;
					transform.localEulerAngles = boneData.localEulerAngles;
					transform.localScale = boneData.localScale;
				}
			}
		}
	}

	public void SetDirection(Vector3 forwardWS, Vector3 leftWS)
	{
		if (!IsValid())
		{
			return;
		}
		foreach (RendererData renderer in renderers)
		{
			renderer.SetVector(MaterialPropId.ForwardWS, forwardWS);
			renderer.SetVector(MaterialPropId.LeftWS, leftWS);
		}
	}

	public void SetEyebrowScale(float eyebrowScale)
	{
		if (!IsValid())
		{
			return;
		}
		foreach (RendererData renderer in renderers)
		{
			renderer.SetFloat(MaterialPropId.EyebrowScale, eyebrowScale);
		}
	}

	public void ClearColor()
	{
		customMatParamList.Clear();
	}

	public void Dispose(bool useForceUnload = false)
	{
		if (renderers != null)
		{
			for (int i = 0; i < renderers.Count; i++)
			{
				renderers.get_Item(i).Dispose();
			}
		}
		if (curLod != null)
		{
			curLod.Dispose(useForceUnload);
			curLod = null;
		}
		if (cachedLodMap != null)
		{
			cachedLodMap.Dispose();
			cachedLodMap = null;
		}
		biologyAvatar = null;
	}
}
