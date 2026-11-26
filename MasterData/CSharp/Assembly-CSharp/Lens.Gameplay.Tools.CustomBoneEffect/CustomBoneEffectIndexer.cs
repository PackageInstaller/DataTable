using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Tools.CustomBoneEffect;

[CreateAssetMenu(fileName = "ast_boneEffect", menuName = "CreateCustomAsset/创建骨骼特效引用")]
public class CustomBoneEffectIndexer : ScriptableObject, ISerializationCallbackReceiver
{
	private static string assetPath = "Effect/BoneEffect/ast_boneEffect.asset";

	public Dictionary<string, CustomBoneEffectItem> data = new Dictionary<string, CustomBoneEffectItem>();

	[NonReorderable]
	[SerializeField]
	public List<CustomBoneEffectItem> list = new List<CustomBoneEffectItem>();

	private static CustomBoneEffectIndexer theIndexer = null;

	public static CustomBoneEffectIndexer Instance
	{
		get
		{
			if (theIndexer == null)
			{
				if (Define.projectType == EProjectType.Bundle)
				{
					AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<CustomBoneEffectIndexer>(assetPath, EAssetOperationModule.World);
					if (assetOperation.Success)
					{
						theIndexer = assetOperation.GetAsset<CustomBoneEffectIndexer>();
					}
					else
					{
						Debug.LogError("Dont has BoneEffect/CustomBoneEffectIndexer.asset");
					}
				}
				if (theIndexer == null)
				{
					return null;
				}
			}
			return theIndexer;
		}
	}

	public void UpdateEffectData(EffectData effectData)
	{
		data.set_Item(effectData.name, new CustomBoneEffectItem(effectData.name, effectData));
		UpdateList();
	}

	public bool HasEffectData(string effectName)
	{
		return data.ContainsKey(effectName);
	}

	public EffectData GetEffectData(string effectName, bool isNewReference = true)
	{
		if (data.ContainsKey(effectName))
		{
			return data.get_Item(effectName).GetEffectData(isNewReference);
		}
		return null;
	}

	public void ReleaseEffectData(string effectName)
	{
		if (data.ContainsKey(effectName))
		{
			data.get_Item(effectName).Release();
		}
	}

	public void UpdateList()
	{
		list.Clear();
		foreach (CustomBoneEffectItem value in data.Values)
		{
			if (value != null)
			{
				list.Add(value);
			}
		}
	}

	public void UpdateDict()
	{
		data.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) != null)
			{
				data.Add(list.get_Item(i).name, list.get_Item(i));
			}
		}
	}

	public void Clear()
	{
		data.Clear();
		list.Clear();
	}

	public void OnBeforeSerialize()
	{
		UpdateList();
	}

	public void OnAfterDeserialize()
	{
		UpdateDict();
	}
}
