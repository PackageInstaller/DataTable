using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

public class ModelMgr : MonoBehaviour
{
	private class ModelCache
	{
		public string assetPath;

		public GameObject asset;

		public List<CommonModel> instances = new List<CommonModel>();

		public List<CommonModel> recycles = new List<CommonModel>();
	}

	public string[] suffix;

	public string mountPointPrefix;

	public LayerMask charLayerMask;

	[HideInInspector]
	public int charDefaultLayer;

	private Dictionary<string, ModelCache> _modelCacheTable = new Dictionary<string, ModelCache>();

	private List<CommonModel> _active = new List<CommonModel>();

	public bool IsModel(GameObject go)
	{
		return ((1 << go.layer) & (int)charLayerMask) != 0;
	}

	public CommonModel GetModel(string basePath, int suffixIndex, bool playStage, string stageAction)
	{
		string path = GetPath(basePath, suffixIndex);
		ModelCache modelCache = null;
		if (!string.IsNullOrEmpty(path))
		{
			modelCache = FindAndCacheModel(path);
		}
		if (modelCache == null && suffixIndex != 0)
		{
			path = GetPath(basePath, 0);
			if (!string.IsNullOrEmpty(path))
			{
				modelCache = FindAndCacheModel(path);
			}
		}
		CommonModel commonModel = null;
		if (modelCache != null)
		{
			if (modelCache.recycles.Count != 0)
			{
				commonModel = modelCache.recycles.get_Item(modelCache.recycles.Count - 1);
				modelCache.recycles.RemoveAt(modelCache.recycles.Count - 1);
				if (commonModel != null)
				{
					commonModel.gameObject.SetActive(value: true);
					commonModel.StopMove(withAction: false);
					commonModel.ResetModel();
				}
			}
			else
			{
				commonModel = Object.Instantiate(modelCache.asset, Vector3.zero, Quaternion.identity, transform).GetComponent<CommonModel>();
				if (commonModel != null)
				{
					modelCache.instances.Add(commonModel);
					commonModel.Path = modelCache.assetPath;
					commonModel.InitUnbonedMountPoint(mountPointPrefix);
				}
				if (!IsModel(commonModel.gameObject))
				{
					Misc.SetLayer(commonModel.ListNodeNeedChangelayer, charDefaultLayer);
				}
			}
		}
		if (commonModel != null)
		{
			commonModel.Recycled = false;
			commonModel.StagePlayed = false;
			commonModel.BornTime = GLMisc.GetFrameTime();
			if (playStage)
			{
				commonModel.PlayStageAction(stageAction);
			}
		}
		return commonModel;
	}

	public void Terminate(CommonModel model, float time = 0f)
	{
		if (!(model != null))
		{
			return;
		}
		if (model.CanRecycle)
		{
			if (!model.Recycled)
			{
				model.Recycled = true;
				model.ClearEffects();
				model.ResetAllMatProperty();
				model.EnableShadow(enable: false);
				model.transform.parent = transform;
				RecycleModel(model);
			}
		}
		else
		{
			DestroyModel(model);
		}
	}

	public void ClearCache()
	{
		foreach (KeyValuePair<string, ModelCache> item in _modelCacheTable)
		{
			List<CommonModel> instances = item.Value.instances;
			for (int i = 0; i < instances.Count; i++)
			{
				if (instances.get_Item(i) != null)
				{
					Object.Destroy(instances.get_Item(i).gameObject);
				}
			}
			Singleton<AssetsManager>.Get().UnloadResBundleByResPath(item.Value.assetPath);
		}
		_modelCacheTable.Clear();
	}

	public void QueryActiveModel(List<CommonModel> models)
	{
		for (int i = 0; i < _active.Count; i++)
		{
			if (_active.get_Item(i) != null && _active.get_Item(i).gameObject.activeSelf)
			{
				models.Add(_active.get_Item(i));
			}
		}
	}

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_ModelCreate>(Callback_ModelCreate);
		Singleton<SignalManager>.Get().Subscribe<Signal_ModelDestroy>(Callback_ModelDestroy);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ModelCreate>(Callback_ModelCreate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ModelDestroy>(Callback_ModelDestroy);
	}

	private string GetPath(string basePath, int suffixType)
	{
		if (suffixType >= 0 && suffixType < suffix.Length)
		{
			return basePath + suffix[suffixType];
		}
		return string.Empty;
	}

	private void RecycleModel(CommonModel cm)
	{
		if (!string.IsNullOrEmpty(cm.Path) && _modelCacheTable.TryGetValue(cm.Path, out var value))
		{
			if ((bool)cm)
			{
				cm.gameObject.SetActive(value: false);
				value.recycles.Add(cm);
			}
			else
			{
				value.instances.Remove(cm);
			}
		}
		else if ((bool)cm)
		{
			Object.Destroy(cm.gameObject);
		}
	}

	private void DestroyModel(CommonModel cm)
	{
		if (!string.IsNullOrEmpty(cm.Path) && _modelCacheTable.TryGetValue(cm.Path, out var value))
		{
			value.instances.Remove(cm);
			if (value.instances.Count == 0)
			{
				_modelCacheTable.Remove(value.assetPath);
				Singleton<AssetsManager>.Get().UnloadResBundleByResPath(value.assetPath);
			}
		}
		if ((bool)cm)
		{
			Object.Destroy(cm.gameObject);
		}
	}

	private ModelCache FindAndCacheModel(string path)
	{
		if (!_modelCacheTable.TryGetValue(path, out var value))
		{
			GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(path);
			if (gameObject != null)
			{
				value = new ModelCache
				{
					assetPath = path,
					asset = gameObject
				};
				_modelCacheTable.Add(path, value);
			}
		}
		return value;
	}

	private void Callback_ModelCreate(CommonModel model)
	{
		_active.Add(model);
	}

	private void Callback_ModelDestroy(CommonModel model)
	{
		_active.Remove(model);
	}
}
