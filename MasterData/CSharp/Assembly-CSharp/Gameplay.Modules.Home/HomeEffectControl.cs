using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using YooAsset;

namespace Gameplay.Modules.Home;

public class HomeEffectControl : MonoBehaviour
{
	public class EffectExample : IClass
	{
		public GameObject EffectObj;

		public bool IsHadEffect;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			EffectObj = null;
			IsHadEffect = false;
		}
	}

	[Serializable]
	public class EffectData
	{
		[SerializeField]
		private string effectPrefabPath;

		public Transform effectParent;

		public EHomeEffectModel effectModel = EHomeEffectModel.Low;

		private string tagEffect;

		private const string TAG_DEFAULT_EFFECT = "static_effect";

		public EffectData(string path, Transform parent, EHomeEffectModel model, string effectTag = "static_effect")
		{
			effectPrefabPath = path;
			effectParent = parent;
			effectModel = model;
			tagEffect = effectTag;
		}

		public EffectData()
		{
			tagEffect = "static_effect";
		}

		public string GetEffectPrefabPath()
		{
			return effectPrefabPath;
		}

		public void SetEffectPrefabPath(string path)
		{
			effectPrefabPath = path;
		}

		public EHomeEffectModel GetEffectModel()
		{
			return effectModel;
		}

		public bool IsDynamic()
		{
			if (tagEffect.Equals("static_effect"))
			{
				return false;
			}
			return true;
		}

		public string OnGetTagEffect()
		{
			return tagEffect;
		}
	}

	[SerializeField]
	private List<EffectData> effectList = new List<EffectData>();

	private Dictionary<int, EffectExample> runtimeEffects = new Dictionary<int, EffectExample>();

	private EHomeEffectModel effectModel;

	public void SpawnEffect(int effectIndex)
	{
		if (effectIndex < 0 || effectIndex >= effectList.Count)
		{
			return;
		}
		EffectData effectData = effectList.get_Item(effectIndex);
		if (string.IsNullOrEmpty(effectData.GetEffectPrefabPath()))
		{
			return;
		}
		if (runtimeEffects.TryGetValue(effectIndex, out var value))
		{
			if (value.IsHadEffect)
			{
				return;
			}
			OnRecycleEffectExample(effectIndex);
		}
		Transform transform = effectData.effectParent;
		if (transform == null)
		{
			Transform transform2 = base.transform.Find("effects");
			transform = ((transform2 != null) ? transform2 : base.transform);
		}
		string effectPath = effectData.GetEffectPrefabPath();
		HomeModule_Pool poolModule = AzurWorld.HomeMgr.PoolModule;
		if (poolModule != null)
		{
			LoadPriority priority = AssetLoadPriority.GetPriority("Home_Facilities_Crops");
			EffectExample effectExample = OnCreateEffectExample();
			effectExample.IsHadEffect = true;
			int targetEffectIndex = effectIndex;
			runtimeEffects.Add(targetEffectIndex, effectExample);
			poolModule.GetResFromPool(effectPath, transform, (GameObject obj) =>
			{
				if (obj != null)
				{
					if (runtimeEffects.TryGetValue(targetEffectIndex, out var value2))
					{
						value2.EffectObj = obj;
					}
					else
					{
						AzurWorld.HomeMgr.PoolModule?.ReturnResToPool(obj);
					}
				}
				else
				{
					MJLog.LogError("HomeEffectControl: 从池获取特效失败 索引:{0} 路径:{1}", targetEffectIndex, effectPath, ELogModule.Home);
				}
			}, priority);
		}
		else
		{
			MJLog.LogError("HomeEffectControl: 未找到 HomeModule_Effect 模块", ELogModule.Home);
		}
	}

	public void ClearEffect(int effectIndex, bool removeList = true)
	{
		if (runtimeEffects.TryGetValue(effectIndex, out var value))
		{
			if (value.EffectObj != null)
			{
				AzurWorld.HomeMgr.PoolModule?.ReturnResToPool(value.EffectObj);
			}
			OnRecycleEffectExample(effectIndex);
		}
		if (removeList && effectList.Count > effectIndex && effectIndex >= 0)
		{
			effectList.RemoveAt(effectIndex);
		}
	}

	public void HideAllEffects()
	{
		HomeModule_Pool poolModule = AzurWorld.HomeMgr.PoolModule;
		if (poolModule == null)
		{
			MJLog.LogError("HomeEffectControl: 未找到 HomeModule_Effect 模块", ELogModule.Home);
			return;
		}
		foreach (KeyValuePair<int, EffectExample> runtimeEffect in runtimeEffects)
		{
			if (runtimeEffect.Value.EffectObj != null)
			{
				poolModule.ReturnResToPool(runtimeEffect.Value.EffectObj);
			}
		}
		runtimeEffects.Clear();
	}

	public void ClearAllEffects()
	{
		HideAllEffects();
	}

	public int GetEffectCount(int effectIndex)
	{
		if (runtimeEffects.TryGetValue(effectIndex, out var value))
		{
			if (value.IsHadEffect)
			{
				return 1;
			}
			OnRecycleEffectExample(effectIndex);
		}
		return 0;
	}

	private bool ShouldCreateEffect(EHomeEffectModel aoiLodModel, EHomeEffectModel effectModel)
	{
		if (!OnIsCanShowEffect())
		{
			return false;
		}
		if (effectModel == EHomeEffectModel.None || aoiLodModel == EHomeEffectModel.None)
		{
			return false;
		}
		return (aoiLodModel & effectModel) != 0;
	}

	private EHomeEffectModel ConvertAOILodToEffectModel(EAOILodLevel lodLevel)
	{
		return lodLevel switch
		{
			EAOILodLevel.Low => EHomeEffectModel.Low, 
			EAOILodLevel.Medium => EHomeEffectModel.Medium, 
			EAOILodLevel.High => EHomeEffectModel.High, 
			_ => EHomeEffectModel.None, 
		};
	}

	public void OnRefreshEffect()
	{
		SetEffectModel(effectModel);
	}

	public void SetEffectModel(EHomeEffectModel aoiLodModel)
	{
		effectModel = aoiLodModel;
		if (aoiLodModel == EHomeEffectModel.None)
		{
			HideAllEffects();
			return;
		}
		for (int num = effectList.Count - 1; num >= 0; num--)
		{
			EffectData effectData = effectList.get_Item(num);
			EHomeEffectModel eHomeEffectModel = effectData.GetEffectModel();
			EffectExample value2;
			EffectExample value3;
			if (ShouldCreateEffect(aoiLodModel, eHomeEffectModel) && OnCheckEffectShow(effectData))
			{
				if (!runtimeEffects.TryGetValue(num, out var value) || !value.IsHadEffect)
				{
					SpawnEffect(num);
				}
				else if (value.EffectObj != null)
				{
					value.EffectObj.SetActive(value: true);
				}
			}
			else if (runtimeEffects.TryGetValue(num, out value2) && value2.IsHadEffect && runtimeEffects.TryGetValue(num, out value3))
			{
				if (value2.IsHadEffect)
				{
					AzurWorld.HomeMgr.PoolModule.ReturnResToPool(value2.EffectObj);
				}
				OnRecycleEffectExample(num);
			}
		}
	}

	public void SetEffectModelByAOILod(EAOILodLevel lodLevel)
	{
		EHomeEffectModel eHomeEffectModel = ConvertAOILodToEffectModel(lodLevel);
		SetEffectModel(eHomeEffectModel);
	}

	public bool OnIsCanShowEffect()
	{
		return AzurWorld.HomeMgr.IsShowEffect;
	}

	public bool OnCheckEffectShow(EffectData data)
	{
		if (AppConfigManager.IsMobilePlatform)
		{
			return data?.IsDynamic() ?? false;
		}
		return true;
	}

	private bool OnIsHadTagEffect(string targetTag, out int targetIndex)
	{
		targetIndex = -1;
		List<EffectData> list = effectList;
		if (list != null && list.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < effectList.Count; i++)
		{
			if (effectList.get_Item(i).OnGetTagEffect() == targetTag)
			{
				targetIndex = i;
				return true;
			}
		}
		return false;
	}

	private EffectExample OnCreateEffectExample()
	{
		EffectExample effectExample = ClassManager.Get<EffectExample>();
		effectExample.OnReset();
		return effectExample;
	}

	private void OnRecycleEffectExample(int effectIndex)
	{
		if (runtimeEffects.Remove(effectIndex, out var value))
		{
			ClassManager.Free(value);
		}
	}

	public bool OnRegisterDynamicEffect(string key, string effectPath, EHomeEffectModel effectModel)
	{
		return OnRegisterDynamicEffect(key, effectPath, effectModel, Vector3.zero, Vector3.zero, 1f);
	}

	public bool OnRegisterDynamicEffect(string key, string effectPath, EHomeEffectModel effectModel, Vector3 targetPos, Vector3 targetRot, float targetScale)
	{
		if (string.IsNullOrEmpty(key))
		{
			MJLog.LogError("HomeEffectControl: 动态特效注册失败，key为空", ELogModule.Home);
			return false;
		}
		if (string.IsNullOrEmpty(effectPath))
		{
			MJLog.LogError("HomeEffectControl: 动态特效注册失败，特效路径为空 key:{0}", key, ELogModule.Home);
			return false;
		}
		if (OnIsHadTagEffect(key, out var _))
		{
			return false;
		}
		Transform orCreateEffectsParent = GetOrCreateEffectsParent(targetPos, targetRot, targetScale);
		EffectData item = new EffectData(effectPath, orCreateEffectsParent, effectModel, key);
		effectList.Add(item);
		OnRefreshEffect();
		return true;
	}

	private Transform GetOrCreateEffectsParent(Vector3 targetPos, Vector3 targetRot, float targetScale)
	{
		Transform transform = base.transform.Find("effects");
		if (transform == null)
		{
			GameObject gameObject = new GameObject("effects");
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			transform = gameObject.transform;
		}
		GameObject gameObject2 = new GameObject($"effect_node_{effectList.Count + 1}");
		gameObject2.transform.SetParent(transform);
		gameObject2.transform.localPosition = targetPos;
		gameObject2.transform.localRotation = Quaternion.Euler(targetRot);
		gameObject2.transform.localScale = targetScale * Vector3.one;
		return gameObject2.transform;
	}

	public void OnUnregisterDynamicEffect(string key)
	{
		if (!string.IsNullOrEmpty(key) && OnIsHadTagEffect(key, out var targetIndex))
		{
			ClearEffect(targetIndex);
		}
	}

	private void ClearDynamicEffect(string key)
	{
		for (int num = effectList.Count - 1; num >= 0; num--)
		{
			EffectData effectData = effectList.get_Item(num);
			if (effectData.IsDynamic() && effectData.OnGetTagEffect() == key)
			{
				effectList.RemoveAt(num);
				break;
			}
		}
	}

	private void ClearAllDynamicEffects()
	{
		for (int num = effectList.Count - 1; num >= 0; num--)
		{
			if (effectList.get_Item(num).IsDynamic())
			{
				effectList.RemoveAt(num);
			}
		}
	}

	private void OnDestroy()
	{
		OnDisable();
	}

	private void OnDisable()
	{
		ClearAllEffects();
		runtimeEffects?.Clear();
		effectModel = EHomeEffectModel.None;
	}
}
