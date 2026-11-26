using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Serialization;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class GraphManager : Singleton<GraphManager>
{
	public enum UpdateMode
	{
		NormalUpdate,
		LateUpdate,
		FixedUpdate
	}

	public class GraphData
	{
		public List<int> marks = new List<int>();

		public Graph graph;

		public float time;

		public AssetOperation handle;

		public string path;

		public Dictionary<int, EventListHandler> OnStoreEnd = new Dictionary<int, EventListHandler>();

		public PreloadComponent.EStoreStatus Status;

		public void Clear()
		{
			marks.Clear();
			graph = null;
			time = 0f;
			path = string.Empty;
			handle.Dispose();
			OnStoreEnd.Clear();
			Status = PreloadComponent.EStoreStatus.None;
		}
	}

	public delegate AssetOperation DGLoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> obj, ExternalManager.ELoadMode mode, LoadPriority priority = LoadPriority.Low);

	private Dictionary<long, GraphData> m_dic = new Dictionary<long, GraphData>();

	private List<long> m_waitDelete = new List<long>();

	public DGLoadAssetAsync loadHandler;

	public event Action onUpdate;

	public event Action onLateUpdate;

	public event Action onFixedUpdate;

	public override void Update()
	{
		if (onUpdate != null)
		{
			onUpdate();
		}
	}

	public override void LateUpdate()
	{
		using (new ProfilerScopeName("GraphManager::LateUpdate"))
		{
			if (onLateUpdate != null)
			{
				onLateUpdate();
			}
			m_waitDelete.Clear();
			foreach (KeyValuePair<long, GraphData> item in m_dic)
			{
				if (item.Value.marks.Count <= 0 && (Macro.isLoadingSceneClearPool || Time.time - item.Value.time > ResStrategyMgr.battleConfig.graphAssetsClearTime))
				{
					m_waitDelete.Add(item.Key);
				}
			}
			for (int i = 0; i < m_waitDelete.Count; i++)
			{
				long key = m_waitDelete.get_Item(i);
				m_dic.get_Item(key).handle.Dispose();
				m_dic.Remove(key);
			}
		}
	}

	public new void FixedUpdate()
	{
		if (onFixedUpdate != null)
		{
			onFixedUpdate();
		}
	}

	public void ManualGC()
	{
		bool isLoadingSceneClearPool = Macro.isLoadingSceneClearPool;
		Macro.isLoadingSceneClearPool = true;
		Singleton<GraphManager>.p_instance?.Update();
		Singleton<GraphManager>.p_instance?.LateUpdate();
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
		GraphShellPool.Clear();
	}

	public static void AddUpdateCall(UpdateMode mode, Action call)
	{
		switch (mode)
		{
		case UpdateMode.NormalUpdate:
			Singleton<GraphManager>.p_instance.onUpdate += call;
			break;
		case UpdateMode.LateUpdate:
			Singleton<GraphManager>.p_instance.onLateUpdate += call;
			break;
		case UpdateMode.FixedUpdate:
			Singleton<GraphManager>.p_instance.onFixedUpdate += call;
			break;
		}
	}

	public static void RemoveUpdateCall(UpdateMode mode, Action call)
	{
		if (Singleton<GraphManager>.p_instance != null)
		{
			switch (mode)
			{
			case UpdateMode.NormalUpdate:
				Singleton<GraphManager>.p_instance.onUpdate -= call;
				break;
			case UpdateMode.LateUpdate:
				Singleton<GraphManager>.p_instance.onLateUpdate -= call;
				break;
			case UpdateMode.FixedUpdate:
				Singleton<GraphManager>.p_instance.onFixedUpdate -= call;
				break;
			}
		}
	}

	public static Graph Get(string path)
	{
		int hashCode = path.GetHashCode();
		Singleton<GraphManager>.p_instance.m_dic.TryGetValue(hashCode, out var value);
		if (value == null)
		{
			return null;
		}
		if (value.graph == null || !value.handle.IsValid)
		{
			MJLog.LogError("[{0}]GraphManager 资源正在加载 但是有其他地方在获取 path = {1}-{2} graph:{3} IsValid:{4}-{5}-{6}", Time.frameCount, value.path, hashCode, (value.graph != null) ? value.graph.name : "null", ACF.AssetOperationGetHashCode(value.handle), value.handle.addressKey, value.handle.IsValid, ELogModule.Asset);
		}
		return value.graph;
	}

	public static Graph GetDebugExist(string path)
	{
		int hashCode = path.GetHashCode();
		if (Singleton<GraphManager>.p_instance.m_dic.TryGetValue(hashCode, out var value) && value.graph != null)
		{
			return value.graph;
		}
		return null;
	}

	public static void Store(int markIndex, Dictionary<long, GraphStoreData> pathDic, Action onStoreOver, ExternalManager.ELoadMode loadMode = ExternalManager.ELoadMode.Async, LoadPriority priority = LoadPriority.Low)
	{
		if (pathDic.Count <= 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		int count = pathDic.Count;
		Action onStoreOneOver = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		foreach (KeyValuePair<long, GraphStoreData> item in pathDic)
		{
			LoadPriority priority2 = item.Value.priority;
			_StoreOne(markIndex, item.Key, item.Value.path, onStoreOneOver, loadMode, priority2);
		}
	}

	public static void StoreOne(EntityHandle entityHandle, long hash, string path, Action onStoreOneOver, ExternalManager.ELoadMode loadMode)
	{
		if (entityHandle == null || !entityHandle.IsValid())
		{
			MJLog.LogError("ModelManager.StoreOne[{0}] EntityHandle is null", path, ELogModule.Asset);
		}
		else
		{
			_StoreOne(entityHandle.entity.data.entityId, hash, path, onStoreOneOver, loadMode);
		}
	}

	private static void _StoreOne(int markIndex, long hash, string path, Action onStoreOneOver, ExternalManager.ELoadMode loadMode, LoadPriority priority = LoadPriority.Low)
	{
		if (!Singleton<GraphManager>.p_instance.m_dic.ContainsKey(hash))
		{
			GraphData graphData = new GraphData();
			graphData.graph = null;
			graphData.path = path;
			graphData.Status = PreloadComponent.EStoreStatus.None;
			Singleton<GraphManager>.p_instance.m_dic.Add(hash, graphData);
		}
		MarkReference(hash, markIndex);
		PreloadComponent.EStoreStatus status = Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).Status;
		if (status == PreloadComponent.EStoreStatus.Success || status == PreloadComponent.EStoreStatus.Failed)
		{
			onStoreOneOver?.Invoke();
			return;
		}
		Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).OnStoreEnd.TryAdd(markIndex, new EventListHandler());
		Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).OnStoreEnd.get_Item(markIndex).Add(onStoreOneOver);
		if (status == PreloadComponent.EStoreStatus.Loading && Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).handle.IsValid)
		{
			_ = Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).marks.Count;
			return;
		}
		Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).Status = PreloadComponent.EStoreStatus.Loading;
		Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).handle = Singleton<GraphManager>.p_instance.loadHandler(path, null, Macro.isForceSyncLoadAsset ? ExternalManager.ELoadMode.Sync : loadMode, priority);
		Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).handle.Completed += (AssetHandle handle) =>
		{
			UnityEngine.Object obj = null;
			obj = ((!Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).handle.ReloadOperation) ? handle.AssetObject : Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).handle.GetAsset<UnityEngine.Object>());
			Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).Status = ((obj == null) ? PreloadComponent.EStoreStatus.Failed : PreloadComponent.EStoreStatus.Success);
			if (!(obj == null))
			{
				Graph graph = obj as Graph;
				if (graph != null)
				{
					Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).graph = graph;
				}
			}
			foreach (EventListHandler value in Singleton<GraphManager>.p_instance.m_dic.get_Item(hash).OnStoreEnd.Values)
			{
				value.Invoke();
			}
		};
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<GraphManager>.p_instance.m_dic.TryGetValue(index, out var value) && !value.marks.Contains(markIndex))
		{
			value.marks.Add(markIndex);
			value.time = Time.time;
		}
	}

	public static void UnmarkReference(long index, int markIndex)
	{
		if (Singleton<GraphManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			if (value.marks.Contains(markIndex))
			{
				value.marks.Remove(markIndex);
				value.time = Time.time;
			}
			value.OnStoreEnd.Remove(markIndex);
		}
	}

	public override void ExitGame()
	{
		base.ExitGame();
		foreach (KeyValuePair<long, GraphData> item in m_dic)
		{
			item.Value.Clear();
		}
		m_dic.Clear();
		m_waitDelete.Clear();
	}

	public static void Clear()
	{
		if (Singleton<GraphManager>.p_instance == null)
		{
			return;
		}
		foreach (KeyValuePair<long, GraphData> item in Singleton<GraphManager>.p_instance.m_dic)
		{
			item.Value.Clear();
		}
		Singleton<GraphManager>.p_instance.m_dic.Clear();
		Singleton<GraphManager>.p_instance.m_waitDelete.Clear();
		MJLog.LogError("GM使用忽略，非GM看到需要告知程序", ELogModule.Graph);
	}
}
