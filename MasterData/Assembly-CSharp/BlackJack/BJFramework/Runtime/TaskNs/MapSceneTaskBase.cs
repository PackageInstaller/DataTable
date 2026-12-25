using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.ProjectU.Scene;
using BlackJack.Utils;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.TaskNs;

public class MapSceneTaskBase : Task, IDynamicAssetProvider
{
	public struct LayerDesc
	{
		public string m_layerName;

		public string m_layerResPath;

		public bool m_isUILayer;
	}

	public class DynamicResCacheItem
	{
		public UnityEngine.Object m_res;

		public uint m_ref;

		public bool m_waitForRelease;

		public bool m_isLocked;
	}

	protected MapSceneUpdatePipeLineCtxBase m_pipeCtxDefault;

	protected List<MapSceneUpdatePipeLineCtxBase> m_runingPipeLineCtxList = new List<MapSceneUpdatePipeLineCtxBase>();

	protected List<MapSceneUpdatePipeLineCtxBase> m_unusingPipeLineCtxList = new List<MapSceneUpdatePipeLineCtxBase>();

	protected List<MapSceneUpdatePipeLineCtxBase> m_pipeLineWait2Start = new List<MapSceneUpdatePipeLineCtxBase>();

	protected SceneLayerBase[] m_layerArray;

	protected Dictionary<string, DynamicResCacheItem> m_dynamicResCacheDict = new Dictionary<string, DynamicResCacheItem>();

	protected List<string> m_wait2ReleaseResList = new List<string>();

	protected TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	private int m_unloadDynamicResTimeInterval = 1;

	private DateTime m_nextUnLoadDynamicResTime;

	protected NewCharacterManager m_newCharacterManager;

	public bool IsAllLoaded { get; protected set; }

	protected SceneLayerBase m_mainLayer
	{
		get
		{
			if (m_layerArray != null && m_layerArray.Length != 0)
			{
				return m_layerArray[0];
			}
			return null;
		}
	}

	protected virtual LayerDesc[] LayerDescArray
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public NewCharacterManager NewCharacterManager
	{
		get
		{
			if (m_newCharacterManager == null)
			{
				m_newCharacterManager = new NewCharacterManager();
			}
			return m_newCharacterManager;
		}
	}

	public event Action<MapSceneTaskBase> EventLoadOnCompleted;

	public MapSceneTaskBase(string p1)
		: base(p1)
	{
		InitPipeCtxDefault();
	}

	protected virtual void InitPipeCtxDefault()
	{
		m_pipeCtxDefault = new MapSceneUpdatePipeLineCtxBase();
	}

	protected override bool OnStart(object p1, Action<bool> p2)
	{
		return StartUpdatePipeLine();
	}

	protected override void OnStop()
	{
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Clear();
		}
		m_newCharacterManager = null;
		ClearAllContextAndRes();
	}

	protected override void OnPause()
	{
		HideAllView();
		ClearContextOnPause();
	}

	protected virtual bool StartUpdatePipeLine(MapSceneUpdatePipeLineCtxBase p1 = null)
	{
		if (m_pipeCtxDefault.IsRunning())
		{
			m_pipeLineWait2Start.Add(p1);
			return true;
		}
		p1 = ((p1 == null) ? m_pipeCtxDefault : p1);
		if (!StartPipeLineCtx(p1))
		{
			Debug.LogError($"StartPipeLineCtx fail maybe is already runing ctx={p1}");
			return false;
		}
		if (IsNeedUpdateDataCache(p1))
		{
			UpdateDataCache(p1);
		}
		bool flag = p1 == m_pipeCtxDefault && IsNeedLoadStaticRes();
		bool flag2 = IsNeedCollectAllDynamicResForLoad(p1);
		List<string> p2 = null;
		if (IsNeedCollectAllDynamicResForLoad(p1))
		{
			p2 = CollectAllDynamicResForLoad(p1);
		}
		PreProcessBeforeResLoad(p1);
		if (flag | flag2)
		{
			if (flag)
			{
				StartLoadStaticRes(p1);
			}
			if (flag2)
			{
				StartLoadDynamicRes(p2, p1);
			}
			return true;
		}
		StartUpdateView(p1);
		ReleasePipeLineCtx(p1);
		return true;
	}

	protected virtual MapSceneUpdatePipeLineCtxBase AllocPipeLineCtx()
	{
		MapSceneUpdatePipeLineCtxBase mapSceneUpdatePipeLineCtxBase;
		if (m_unusingPipeLineCtxList.Count != 0)
		{
			mapSceneUpdatePipeLineCtxBase = m_unusingPipeLineCtxList.get_Item(0);
			m_unusingPipeLineCtxList.Remove(mapSceneUpdatePipeLineCtxBase);
		}
		else
		{
			mapSceneUpdatePipeLineCtxBase = CreatePipeLineCtx();
		}
		return mapSceneUpdatePipeLineCtxBase;
	}

	protected virtual MapSceneUpdatePipeLineCtxBase CreatePipeLineCtx()
	{
		return new MapSceneUpdatePipeLineCtxBase();
	}

	protected virtual bool StartPipeLineCtx(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (p1 == null || !p1.Start())
		{
			return false;
		}
		m_runingPipeLineCtxList.Add(p1);
		return true;
	}

	protected virtual void ReleasePipeLineCtx(MapSceneUpdatePipeLineCtxBase p1)
	{
		p1.Clear();
		m_runingPipeLineCtxList.Remove(p1);
		if (p1 != m_pipeCtxDefault)
		{
			m_unusingPipeLineCtxList.Add(p1);
		}
	}

	protected virtual bool IsNeedUpdateDataCache(MapSceneUpdatePipeLineCtxBase p1)
	{
		return false;
	}

	protected virtual void UpdateDataCache(MapSceneUpdatePipeLineCtxBase p1)
	{
	}

	protected virtual void PreProcessBeforeResLoad(MapSceneUpdatePipeLineCtxBase p1)
	{
	}

	protected virtual bool IsNeedLoadStaticRes()
	{
		return m_mainLayer == null;
	}

	protected virtual void StartLoadStaticRes(MapSceneUpdatePipeLineCtxBase p1)
	{
		LayerDesc[] layerDescArray = LayerDescArray;
		if (layerDescArray == null || layerDescArray.Length == 0)
		{
			Debug.LogError($"StartLoadStaticRes fail LayerDescArray size error");
			throw new Exception($"StartLoadStaticRes fail LayerDescArray size error");
		}
		m_layerArray = new SceneLayerBase[layerDescArray.Length];
		for (int i = 0; i < layerDescArray.Length; i++)
		{
			string layerName = layerDescArray[i].m_layerName;
			string layerResPath = layerDescArray[i].m_layerResPath;
			bool isUILayer = layerDescArray[i].m_isUILayer;
			p1.m_loadingStaticResCorutineCount++;
			int index = i;
			if (!isUILayer)
			{
				if (layerResPath.EndsWith(".unity"))
				{
					SceneManager.Instance.CreateLayer(typeof(UnitySceneLayer), layerName, layerResPath, (SceneLayerBase sceneLayerBase) =>
					{
						if (sceneLayerBase == null)
						{
							Debug.LogError($"Load Layer fail task={ToString()} layer={layerName}");
						}
						else
						{
							m_layerArray[index] = sceneLayerBase;
							p1.m_loadingStaticResCorutineCount--;
							HandleResourceInLoading4Stop(sceneLayerBase);
							OnLoadStaticResCompleted(p1);
						}
					});
					continue;
				}
				SceneManager.Instance.CreateLayer(typeof(ThreeDSceneLayer), layerName, layerResPath, (SceneLayerBase sceneLayerBase) =>
				{
					if (sceneLayerBase == null)
					{
						Debug.LogError($"Load Layer fail task={ToString()} layer={layerName}");
					}
					else
					{
						m_layerArray[index] = sceneLayerBase;
						p1.m_loadingStaticResCorutineCount--;
						OnLoadStaticResCompleted(p1);
					}
				});
				continue;
			}
			SceneManager.Instance.CreateLayer(typeof(UISceneLayer), layerName, layerResPath, (SceneLayerBase sceneLayerBase) =>
			{
				if (sceneLayerBase == null)
				{
					Debug.LogError($"Load Layer fail task={ToString()} layer={layerName}");
				}
				else
				{
					m_layerArray[index] = sceneLayerBase;
					p1.m_loadingStaticResCorutineCount--;
					OnLoadStaticResCompleted(p1);
				}
			});
		}
	}

	protected virtual void OnLoadStaticResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (IsLoadAllResCompleted(p1))
		{
			OnLoadAllResCompleted(p1);
		}
	}

	protected virtual bool IsNeedCollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase p1)
	{
		return false;
	}

	protected virtual List<string> CollectAllDynamicResForLoad(MapSceneUpdatePipeLineCtxBase p1)
	{
		return null;
	}

	protected virtual void StartLoadDynamicRes(List<string> p1, MapSceneUpdatePipeLineCtxBase p2)
	{
		HashSet<string> hashSet = CalculateDynamicResReallyNeedLoad(p1);
		if (hashSet == null || hashSet.Count == 0)
		{
			OnLoadDynamicResCompleted(null, p2);
			return;
		}
		Dictionary<string, UnityEngine.Object> resDict = new Dictionary<string, UnityEngine.Object>();
		p2.m_loadingDynamicResCorutineCount++;
		ResourceManager.Instance.StartLoadAssetsCorutine(hashSet, resDict, () =>
		{
			p2.m_loadingDynamicResCorutineCount--;
			OnLoadDynamicResCompleted(resDict, p2);
		}, p4: true);
	}

	protected HashSet<string> CalculateDynamicResReallyNeedLoad(List<string> p1)
	{
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < p1.Count; i++)
		{
			string text = p1.get_Item(i);
			if (!m_dynamicResCacheDict.TryGetValue(text, out var _))
			{
				hashSet.Add(text);
			}
		}
		return hashSet;
	}

	protected virtual void OnLoadDynamicResCompleted(Dictionary<string, UnityEngine.Object> p1, MapSceneUpdatePipeLineCtxBase p2)
	{
		if (p1 != null && p1.Count != 0)
		{
			foreach (KeyValuePair<string, UnityEngine.Object> item in p1)
			{
				if (item.Value != null)
				{
					if (!m_dynamicResCacheDict.TryGetValue(item.Key, out var value))
					{
						value = new DynamicResCacheItem();
						m_dynamicResCacheDict.Add(item.Key, value);
					}
					value.m_res = item.Value;
					value.m_isLocked = p2.m_lockResCache;
				}
			}
		}
		if (IsLoadAllResCompleted(p2))
		{
			OnLoadAllResCompleted(p2);
		}
	}

	protected virtual bool IsLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (p1.m_loadingStaticResCorutineCount == 0)
		{
			return p1.m_loadingDynamicResCorutineCount == 0;
		}
		return false;
	}

	protected virtual void OnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (State == TaskState.Stopped)
		{
			ClearAllContextAndRes();
			if (p1.m_updateViewAction != null)
			{
				p1.m_updateViewAction();
			}
			return;
		}
		if (p1 == m_pipeCtxDefault)
		{
			InitLayerStateOnLoadAllResCompleted(p1);
		}
		StartUpdateView(p1);
		ReleasePipeLineCtx(p1);
		IsAllLoaded = true;
	}

	protected virtual void InitLayerStateOnLoadAllResCompleted(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (m_mainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_mainLayer);
		}
	}

	protected virtual void StartUpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		UpdateView(p1);
		PostUpdateView(p1);
	}

	protected virtual void UpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (p1.m_updateViewAction != null)
		{
			p1.m_updateViewAction();
		}
	}

	protected virtual void PostUpdateView(MapSceneUpdatePipeLineCtxBase p1)
	{
		if (EventLoadOnCompleted != null)
		{
			EventLoadOnCompleted(this);
		}
	}

	protected virtual void HideAllView()
	{
		if (m_layerArray != null && m_layerArray.Length != 0)
		{
			SceneLayerBase[] layerArray = m_layerArray;
			foreach (SceneLayerBase p in layerArray)
			{
				SceneManager.Instance.PopLayer(p);
			}
		}
	}

	protected virtual void ClearAllContextAndRes()
	{
		if (m_layerArray != null)
		{
			SceneLayerBase[] layerArray = m_layerArray;
			foreach (SceneLayerBase p in layerArray)
			{
				SceneManager.Instance.FreeLayer(p);
			}
		}
		m_dynamicResCacheDict.Clear();
	}

	protected virtual void ClearContextOnPause()
	{
	}

	protected virtual void OnUpdate()
	{
		if (m_newCharacterManager != null)
		{
			m_newCharacterManager.Update();
		}
	}

	protected override void OnTick()
	{
		TickDynamicResCache();
		if (!m_pipeCtxDefault.IsRunning())
		{
			while (m_pipeLineWait2Start.Count != 0)
			{
				MapSceneUpdatePipeLineCtxBase mapSceneUpdatePipeLineCtxBase = m_pipeLineWait2Start.get_Item(0);
				StartUpdatePipeLine(mapSceneUpdatePipeLineCtxBase);
				m_pipeLineWait2Start.Remove(mapSceneUpdatePipeLineCtxBase);
			}
		}
		if (IsAllLoaded)
		{
			OnUpdate();
		}
		m_corutineHelper.Tick();
	}

	protected virtual void HandleResourceInLoading4Stop(SceneLayerBase p1)
	{
		if (State == TaskState.Stopped)
		{
			SceneManager.Instance.FreeLayer(p1);
		}
	}

	protected void ReleaseDynamicResCache(string p1)
	{
		if (m_dynamicResCacheDict.TryGetValue(p1, out var value))
		{
			value.m_ref--;
			if (value.m_ref == 0 && !value.m_isLocked)
			{
				value.m_waitForRelease = true;
			}
		}
	}

	protected void LockDynamicResCache(string p1)
	{
		if (m_dynamicResCacheDict.TryGetValue(p1, out var value))
		{
			value.m_isLocked = true;
		}
	}

	protected void UnlockDynamicResCache(string p1)
	{
		if (m_dynamicResCacheDict.TryGetValue(p1, out var value))
		{
			value.m_isLocked = false;
			if (value.m_ref == 0)
			{
				value.m_waitForRelease = true;
			}
		}
	}

	protected void UnlockAllDynamicResCache()
	{
		foreach (KeyValuePair<string, DynamicResCacheItem> item in m_dynamicResCacheDict)
		{
			item.Value.m_isLocked = false;
			if (item.Value.m_ref == 0)
			{
				item.Value.m_waitForRelease = true;
			}
		}
	}

	protected void TickDynamicResCache()
	{
		if (!(m_nextUnLoadDynamicResTime <= Timer.m_currTime))
		{
			return;
		}
		m_nextUnLoadDynamicResTime = Timer.m_currTime.AddSeconds(m_unloadDynamicResTimeInterval);
		foreach (KeyValuePair<string, DynamicResCacheItem> item in m_dynamicResCacheDict)
		{
			if (item.Value.m_waitForRelease && !item.Value.m_isLocked)
			{
				m_wait2ReleaseResList.Add(item.Key);
			}
			else if (item.Value.m_ref == 0 && !item.Value.m_isLocked)
			{
				item.Value.m_waitForRelease = true;
			}
		}
		foreach (string wait2ReleaseRes in m_wait2ReleaseResList)
		{
			m_dynamicResCacheDict.Remove(wait2ReleaseRes);
		}
		m_wait2ReleaseResList.Clear();
	}

	UnityEngine.Object IDynamicAssetProvider.AllocDynamicAsset(string p1)
	{
		if (m_dynamicResCacheDict.TryGetValue(p1, out var value))
		{
			value.m_ref++;
			value.m_waitForRelease = false;
			return value.m_res;
		}
		return null;
	}

	T IDynamicAssetProvider.AllocDynamicAsset<T>(string p1)
	{
		if (!string.IsNullOrEmpty(p1) && m_dynamicResCacheDict.TryGetValue(p1, out var value))
		{
			T val = value.m_res as T;
			if (val != null)
			{
				value.m_ref++;
				value.m_waitForRelease = false;
			}
			return val;
		}
		return null;
	}

	void IDynamicAssetProvider.ReleaseDynamicAsset(string p1)
	{
		ReleaseDynamicResCache(p1);
	}

	bool IDynamicAssetProvider.CheckAsset(string p1)
	{
		DynamicResCacheItem value;
		return m_dynamicResCacheDict.TryGetValue(p1, out value);
	}
}
