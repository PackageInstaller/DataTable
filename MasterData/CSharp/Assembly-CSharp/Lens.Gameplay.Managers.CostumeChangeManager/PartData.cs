using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

[Serializable]
public class PartData
{
	public PartAsset.PartType partType;

	public string partName;

	public bool isUpdateBone;

	[NonSerialized]
	public PartAsset.LodLv theoryLodLv = PartAsset.LodLv.None;

	public PartAsset.LodLv practicalLodLv = PartAsset.LodLv.None;

	public PartAsset.LodLv hideLodMin = PartAsset.LodLv.lod3;

	[NonSerialized]
	public bool hide;

	public Dictionary<PartAsset.LodLv, AssetOperation> handleDict = new Dictionary<PartAsset.LodLv, AssetOperation>();

	public Dictionary<PartAsset.LodLv, PartAsset> partAssetDict = new Dictionary<PartAsset.LodLv, PartAsset>();

	public Dictionary<PartAsset.LodLv, Material[]> partMaterialDict = new Dictionary<PartAsset.LodLv, Material[]>();

	public List<RendererData> renderers = new List<RendererData>();

	private Vector3 m_ForwardWS;

	private Vector3 m_LeftWS;

	private float m_Fade;

	private float m_DissolveValue;

	private float m_outlineFadeValue = 1f;

	private bool m_fadeOn;

	private List<CustomBase> m_customMatParamList = new List<CustomBase>();

	private PartIKConfig m_IKConfig;

	private AssetOperation m_IKConfigHandle;

	private GrounderIK m_GrounderIK;

	[NonSerialized]
	public bool isLoaded;

	public BiologyData biologyData;

	public bool isPreLoading;

	private bool m_fadeOpen;

	public int rendererUsedCount;

	private int m_lastCurrentBlendShapeCount;

	private int m_currentBlendShapeCount;

	private bool m_iceOpen;

	public List<CustomBase> customMatParamList => m_customMatParamList ?? (m_customMatParamList = new List<CustomBase>());

	private bool fadeOpen
	{
		get
		{
			return m_fadeOpen;
		}
		set
		{
			SetFadeOpen(value);
		}
	}

	private bool iceOpen
	{
		get
		{
			return m_iceOpen;
		}
		set
		{
			SetIceOpen(value);
		}
	}

	public void SetIceOpen(bool value)
	{
		if (m_iceOpen != value)
		{
			m_iceOpen = value;
		}
	}

	public void SetFadeOpen(bool value)
	{
		if (m_fadeOpen != value)
		{
			m_fadeOpen = value;
		}
	}

	public MeshData[] GetMeshData()
	{
		if (partAssetDict == null || !partAssetDict.TryGetValue(practicalLodLv, out var value))
		{
			return null;
		}
		return value.meshDatas;
	}

	public void UpdateBone()
	{
		if (!partAssetDict.TryGetValue(practicalLodLv, out var value))
		{
			return;
		}
		for (int i = 0; i < value.meshDatas.Length; i++)
		{
			MeshData meshData = value.meshDatas[i];
			bool isUpdateBonePos = !Application.isPlaying || (biologyData.isUpdateBone && partType == PartAsset.PartType.eyelash);
			for (int j = 0; j < meshData.bones.Length; j++)
			{
				biologyData.AddBone(meshData.bones[j], isBaseBone: false, isUpdateBonePos);
			}
			if (biologyData.GetBones(meshData.useBoneHashes, out var trans))
			{
				renderers.get_Item(i).SetBones(trans);
			}
			else
			{
				Debug.LogError($"错误meshName[ {partName} | {meshData.meshName} | {value.lodLv}] 未找到节点!!!!");
			}
		}
		UpdateIKConfig();
		isUpdateBone = true;
	}

	public void ClearColor()
	{
		UpdatePropertyBlock();
		customMatParamList.Clear();
	}

	public void SetFade(float fade)
	{
		if (!IsValid())
		{
			return;
		}
		m_Fade = fade;
		fadeOpen = m_Fade < 1f || m_DissolveValue > 0f || m_fadeOn || m_outlineFadeValue < 1f;
		foreach (RendererData renderer in renderers)
		{
			renderer.SetFloat(MaterialPropId.FadeClip, m_Fade);
		}
	}

	public void SetDissolveValue(float dissolveValue)
	{
		if (!IsValid())
		{
			return;
		}
		m_DissolveValue = dissolveValue;
		fadeOpen = m_Fade < 1f || m_DissolveValue > 0f || m_fadeOn || m_outlineFadeValue < 1f;
		foreach (RendererData renderer in renderers)
		{
			renderer.SetFloat(MaterialPropId.TexDissolveValue, m_DissolveValue);
			renderer.SetFloat(MaterialPropId.FadeControl, Mathf.Pow(1f - dissolveValue, 5f), checkProperty: true);
		}
	}

	public void SetOutlineFade(float outlineFadeValue)
	{
		if (!IsValid())
		{
			return;
		}
		m_outlineFadeValue = outlineFadeValue;
		fadeOpen = m_Fade < 1f || m_DissolveValue > 0f || m_fadeOn || m_outlineFadeValue < 1f;
		foreach (RendererData renderer in renderers)
		{
			renderer.SetFloat(MaterialPropId.OutlineFadeAlphaLerp, (m_outlineFadeValue < 1f) ? 1 : 0);
			renderer.SetFloat(MaterialPropId.OutlineFadeAlpha, m_outlineFadeValue);
		}
	}

	public void SetFadeOn(bool fadeOn)
	{
		if (IsValid())
		{
			m_fadeOn = fadeOn;
			fadeOpen = m_Fade < 1f || m_DissolveValue > 0f || m_fadeOn || m_outlineFadeValue < 1f;
		}
	}

	public void SetIceOn(bool iceOn)
	{
		if (IsValid())
		{
			iceOpen = iceOn;
		}
	}

	public void SetDirection(Vector3 forwardWS, Vector3 leftWS)
	{
		m_ForwardWS = forwardWS;
		m_LeftWS = leftWS;
		if (!IsValid())
		{
			return;
		}
		foreach (RendererData renderer in renderers)
		{
			renderer.SetVector(MaterialPropId.ForwardWS, m_ForwardWS);
			renderer.SetVector(MaterialPropId.LeftWS, m_LeftWS);
		}
	}

	public void UpdatePropertyBlock()
	{
	}

	public PartData(BiologyData biologyData, string partName)
	{
		this.biologyData = biologyData;
		this.partName = partName;
		PartAssetItem descPartAssetItem = PartIndexerManager.Instance.GetDescPartAssetItem(partName, PartAsset.LodLv.lod0);
		if (!descPartAssetItem.IsNull())
		{
			partType = descPartAssetItem.partType;
		}
	}

	public bool IsValid()
	{
		if (!biologyData.IsNull())
		{
			return !biologyData.isDestroy;
		}
		return false;
	}

	public void UpdateHide(bool isHide)
	{
	}

	public AssetOperation LoadAsset<TObject>(string location, Action<AssetOperation> callback, ExternalManager.ELoadMode loadMode) where TObject : UnityEngine.Object
	{
		AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<TObject>(location, EAssetOperationModule.Battle);
		callback(assetOperation);
		return assetOperation;
	}

	public void UpdateLod(PartAsset.LodLv targetLodLv, bool isPreLoad = false, bool isSync = false)
	{
		if (!Application.isPlaying || AssetManager.Instance == null)
		{
			return;
		}
		if (isPreLoad)
		{
			isPreLoading = true;
			theoryLodLv = targetLodLv;
			targetLodLv = PartIndexerManager.Instance.GetBottomLod(partName);
		}
		else
		{
			theoryLodLv = targetLodLv;
		}
		renderers.IsNull();
		if (!isPreLoad && (isPreLoading || theoryLodLv == practicalLodLv))
		{
			return;
		}
		PartAssetItem descPartAssetItem = PartIndexerManager.Instance.GetDescPartAssetItem(partName, targetLodLv);
		if (descPartAssetItem.IsNull())
		{
			UpdateHide(isHide: true);
		}
		else
		{
			if (practicalLodLv == descPartAssetItem.lodLv)
			{
				return;
			}
			practicalLodLv = descPartAssetItem.lodLv;
			if (handleDict == null)
			{
				handleDict = new Dictionary<PartAsset.LodLv, AssetOperation>();
			}
			if (partAssetDict == null)
			{
				partAssetDict = new Dictionary<PartAsset.LodLv, PartAsset>();
			}
			if (!handleDict.ContainsKey(practicalLodLv))
			{
				if (isSync || Macro.isForceSyncLoadAsset)
				{
					handleDict.set_Item(practicalLodLv, AssetManager.Instance.LoadAssetSync<PartAsset>(descPartAssetItem.addressablePath, EAssetOperationModule.Battle));
					LoadCompletedPart(handleDict.get_Item(practicalLodLv));
				}
				else
				{
					handleDict.set_Item(practicalLodLv, AssetManager.Instance.LoadAssetAsync<PartAsset>(descPartAssetItem.addressablePath, EAssetOperationModule.Battle, LoadCompletedPart));
				}
			}
			else if (handleDict.get_Item(practicalLodLv).IsDone)
			{
				UpdatePart(partAssetDict.get_Item(practicalLodLv));
			}
		}
	}

	private void LoadCompletedPart(AssetOperation handle)
	{
		if (!handle.IsDone)
		{
			return;
		}
		PartAsset asset = handle.GetAsset<PartAsset>();
		if (asset != null)
		{
			partAssetDict.set_Item(asset.lodLv, asset);
			if (asset.lodLv == practicalLodLv)
			{
				UpdatePart(asset);
			}
			if (isPreLoading)
			{
				isPreLoading = false;
				UpdateLod(theoryLodLv);
			}
		}
	}

	private void UpdateBlendShapeCount(PartAsset partAsset)
	{
		m_lastCurrentBlendShapeCount = m_currentBlendShapeCount;
		m_currentBlendShapeCount = 0;
		for (int i = 0; i < partAsset.meshDatas.Length; i++)
		{
			if (partAsset.meshDatas[i].mesh != null)
			{
				m_currentBlendShapeCount += partAsset.meshDatas[i].mesh.blendShapeCount;
			}
		}
	}

	private void UpdatePart(PartAsset partAsset)
	{
		biologyData.SetUpdateWhenScreenOff(val: true, BiologyData.EUpdateWhenScreenOffLayer.Lod);
		if (!(partAsset == null) && renderers != null)
		{
			isLoaded = true;
			UpdateBlendShapeCount(partAsset);
			if (m_lastCurrentBlendShapeCount != m_currentBlendShapeCount)
			{
				biologyData.DestroyAnimationClipPlayable(partType);
			}
			for (int i = 0; i < renderers.Count; i++)
			{
				renderers.get_Item(i).ClearRendererData();
			}
			rendererUsedCount = partAsset.meshDatas.Length;
			for (int j = 0; j < rendererUsedCount; j++)
			{
				UpdateRenderer(partAsset, j);
			}
			if (m_lastCurrentBlendShapeCount != m_currentBlendShapeCount)
			{
				biologyData.ResetAnimationClipPlayable(partType);
			}
			biologyData.UpdateRendererUnit();
			UpdateIKConfig();
			biologyData.updateLodAction?.Invoke(partType, partAsset.lodLv);
		}
	}

	private void UpdateRenderer(PartAsset partAsset, int index)
	{
		MeshData meshData = partAsset.meshDatas[index];
		if (biologyData.GetRenderer(meshData.meshName) == null)
		{
			return;
		}
		RendererData rendererData = null;
		_ = renderers.Count;
		if (!Application.isPlaying)
		{
			rendererData.SetSkinQuality(SkinQuality.Bone4);
		}
		else if (Application.isMobilePlatform)
		{
			switch (partAsset.lodLv)
			{
			case PartAsset.LodLv.extra:
			case PartAsset.LodLv.lod0:
			case PartAsset.LodLv.lod1:
			case PartAsset.LodLv.lod2:
				rendererData.SetSkinQuality(SkinQuality.Bone4);
				break;
			case PartAsset.LodLv.lod3:
				rendererData.SetSkinQuality(SkinQuality.Bone2);
				break;
			}
		}
		else
		{
			switch (partAsset.lodLv)
			{
			case PartAsset.LodLv.extra:
			case PartAsset.LodLv.lod0:
			case PartAsset.LodLv.lod1:
				rendererData.SetSkinQuality(SkinQuality.Bone4);
				break;
			case PartAsset.LodLv.lod2:
				rendererData.SetSkinQuality(SkinQuality.Bone2);
				break;
			case PartAsset.LodLv.lod3:
				rendererData.SetSkinQuality(SkinQuality.Bone1);
				break;
			}
		}
		if (partMaterialDict == null)
		{
			partMaterialDict = new Dictionary<PartAsset.LodLv, Material[]>();
		}
		if (!partMaterialDict.ContainsKey(partAsset.lodLv))
		{
			partMaterialDict.Add(partAsset.lodLv, new Material[partAsset.meshDatas.Length]);
		}
		if (partMaterialDict.get_Item(partAsset.lodLv)[index] == null && meshData.material != null)
		{
			Material material = AssetManager.Instance.Instantiate("PartData", meshData.material);
			meshData.shadowPassIndex = material.FindPass("ShadowCaster");
			partMaterialDict.get_Item(partAsset.lodLv)[index] = material;
			if ((partAsset.partType & PartAsset.PartType.biologyFace) > PartAsset.PartType.none)
			{
				EffectUtility.SetScriptable(material, val: true);
			}
		}
		UpdateRendererProperties(meshData, partMaterialDict.get_Item(partAsset.lodLv)[index], index);
		UpdateBlockData(rendererData);
	}

	private void UpdateRendererProperties(MeshData meshData, Material material, int index)
	{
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

	private void UpdateBlockData(RendererData rendererData)
	{
		rendererData.SetCustomMaterialData(customMatParamList);
		rendererData.SetVector(MaterialPropId.ForwardWS, m_ForwardWS);
		rendererData.SetVector(MaterialPropId.LeftWS, m_LeftWS);
		rendererData.SetFloat(MaterialPropId.FadeClip, m_Fade);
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

	private void UpdateIKConfig()
	{
		if (partType != PartAsset.PartType.cloth || (m_GrounderIK == null && !biologyData.TryGetComponent<GrounderIK>(out m_GrounderIK)))
		{
			return;
		}
		if (m_IKConfig != null)
		{
			UpdateIKConfig(m_IKConfig);
			return;
		}
		string address = "Assets/ResourcesAssets/Character/IKConfig/ast_ik_" + partName + ".asset";
		if (!AssetManager.Instance.HasAsset(address))
		{
			return;
		}
		if (!m_IKConfigHandle.IsValid)
		{
			if (biologyData.isSync)
			{
				m_IKConfigHandle = AssetManager.Instance.LoadAssetSync<PartIKConfig>(address, EAssetOperationModule.Battle);
				LoadCompletedPartIKConfig(m_IKConfigHandle);
			}
			else
			{
				m_IKConfigHandle = AssetManager.Instance.LoadAssetAsync<PartIKConfig>(address, EAssetOperationModule.Battle, LoadCompletedPartIKConfig);
			}
		}
		else
		{
			LoadCompletedPartIKConfig(m_IKConfigHandle);
		}
	}

	private void LoadCompletedPartIKConfig(AssetOperation handle)
	{
		if (handle.IsDone)
		{
			UpdateIKConfig(handle.GetAsset<PartIKConfig>());
		}
	}

	private void UpdateIKConfig(PartIKConfig ikConfig)
	{
		if (!(m_GrounderIK == null))
		{
			AvatarIK.Apply(ikConfig, m_GrounderIK, (int hash) =>
			{
				biologyData.GetBone(hash, out var tran);
				return tran;
			});
		}
	}

	public void Dispose()
	{
		if (handleDict != null)
		{
			foreach (AssetOperation value in handleDict.Values)
			{
				if (value.IsValid)
				{
					value.Dispose();
				}
			}
			handleDict.Clear();
		}
		partAssetDict?.Clear();
		if (renderers != null)
		{
			for (int i = 0; i < renderers.Count; i++)
			{
				if (renderers.get_Item(i).IsValid())
				{
					renderers.get_Item(i).Dispose();
				}
			}
		}
		if (partMaterialDict != null)
		{
			foreach (Material[] value2 in partMaterialDict.Values)
			{
				foreach (Material material in value2)
				{
					if (!(material == null))
					{
						AssetManager.Instance.DestroyInstantiatedObj(material);
					}
				}
			}
		}
		if (m_IKConfigHandle.IsValid)
		{
			m_IKConfigHandle.Dispose();
			m_IKConfigHandle = default;
		}
		UpdateIKConfig(null);
		biologyData = null;
	}
}
