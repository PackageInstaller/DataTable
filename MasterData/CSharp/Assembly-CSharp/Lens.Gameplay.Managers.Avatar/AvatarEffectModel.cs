using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.CustomBoneEffect;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[ExecuteAlways]
public class AvatarEffectModel : MonoBehaviour
{
	public List<GameObject> effectModels = new List<GameObject>();

	public List<Material> effectMaterials = new List<Material>();

	public List<string> effectLabel = new List<string>();

	public void CharacterUpdated(AvatarData avatarData)
	{
	}

	public void BiologyDataUpdated(BiologyAvatar biologyData)
	{
	}

	public void AddModelName(string modelName)
	{
		EffectData effectData = CustomBoneEffectIndexer.Instance.GetEffectData(modelName);
		if (!effectLabel.Contains(modelName) && effectData != null)
		{
			effectLabel.Add(modelName);
			effectModels.AddRange(LoadEffect(transform, effectData));
		}
	}

	public void Clear()
	{
		for (int i = 0; i < effectModels.Count; i++)
		{
			if (Application.isPlaying)
			{
				ExternalManager.Destroy(effectModels.get_Item(i));
			}
			else
			{
				Object.DestroyImmediate(effectModels.get_Item(i));
			}
		}
		for (int j = 0; j < effectMaterials.Count; j++)
		{
			if (Application.isPlaying)
			{
				ExternalManager.Destroy(effectMaterials.get_Item(j));
			}
			else
			{
				Object.DestroyImmediate(effectMaterials.get_Item(j));
			}
		}
		for (int k = 0; k < effectLabel.Count; k++)
		{
			CustomBoneEffectIndexer.Instance.ReleaseEffectData(effectLabel.get_Item(k));
		}
		effectLabel.Clear();
		effectModels.Clear();
		effectMaterials.Clear();
	}

	public static GameObject[] LoadEffect(Transform transform, EffectData effectData)
	{
		GameObject[] array = new GameObject[effectData.effectList.Count];
		for (int i = 0; i < effectData.effectList.Count; i++)
		{
			BoneEffectDataDic boneEffectDataDic = effectData.effectList.get_Item(i);
			Transform transform2 = transform.Find(boneEffectDataDic.bonePath);
			if (!transform2.Find(boneEffectDataDic.effectPrefabItem.name) && !transform2.IsNull())
			{
				EffectPrefabItem effectPrefabItem = boneEffectDataDic.effectPrefabItem;
				GameObject gameObject = null;
				if (Define.projectType != EProjectType.Editor)
				{
					gameObject = Object.Instantiate(effectPrefabItem.GetPrefab());
				}
				gameObject.hideFlags = HideFlags.DontSaveInEditor;
				Transform transform3 = gameObject.transform;
				transform3.SetParent(transform2);
				transform3.localPosition = boneEffectDataDic.effectPos;
				transform3.localRotation = boneEffectDataDic.effectRotation;
				transform3.localScale = boneEffectDataDic.effectScale;
				array[i] = gameObject;
			}
		}
		return array;
	}

	public static void LoadEffectMaterial(Renderer[] renderers, EffectData effectData)
	{
		Dictionary<Renderer, List<Material>> dictionary = new Dictionary<Renderer, List<Material>>();
		for (int i = 0; i < effectData.effectMaterialList.Count; i++)
		{
			RendererEffectMaterial rendererEffectMaterial = effectData.effectMaterialList.get_Item(i);
			for (int j = 0; j < renderers.Length; j++)
			{
				if (renderers[j].name.Contains(rendererEffectMaterial.meshRenderName) && 0 == 0)
				{
					if (dictionary.TryGetValue(renderers[j], out var value))
					{
						value.Add(rendererEffectMaterial.effectEffectItem.GetMaterial());
						break;
					}
					dictionary.Add(renderers[j], new List<Material> { rendererEffectMaterial.effectEffectItem.GetMaterial() });
					break;
				}
			}
		}
		foreach (KeyValuePair<Renderer, List<Material>> item in dictionary)
		{
			Material[] array = new Material[item.Key.sharedMaterials.Length + item.Value.Count];
			for (int k = 0; k < item.Key.sharedMaterials.Length; k++)
			{
				array[k] = item.Key.sharedMaterials[k];
			}
			for (int l = 0; l < item.Value.Count; l++)
			{
				array[item.Key.sharedMaterials.Length + l] = item.Value.get_Item(l);
			}
			item.Key.sharedMaterials = array;
		}
	}

	public void OnDestroy()
	{
		foreach (GameObject effectModel in effectModels)
		{
			if (effectModel != null)
			{
				if (Application.isPlaying)
				{
					ExternalManager.Destroy(effectModel);
				}
				else
				{
					Object.DestroyImmediate(effectModel);
				}
			}
		}
		foreach (Material effectMaterial in effectMaterials)
		{
			if (effectMaterial != null)
			{
				if (Application.isPlaying)
				{
					ExternalManager.Destroy(effectMaterial);
				}
				else
				{
					Object.DestroyImmediate(effectMaterial);
				}
			}
		}
	}
}
