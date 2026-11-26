using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class AnimatorTimelineManager : Singleton<AnimatorTimelineManager>
{
	public class AnimatorTimelineData
	{
		public List<int> marks = new List<int>();

		public AnimatorStateTimeLineData animatorStateTimeLine;

		public float time;

		public AssetOperation handle;

		public Dictionary<int, EventListHandler> OnStoreEnd = new Dictionary<int, EventListHandler>();

		public PreloadComponent.EStoreStatus Status;

		public void Clear()
		{
			marks.Clear();
			animatorStateTimeLine = null;
			handle.Dispose();
			OnStoreEnd.Clear();
			Status = PreloadComponent.EStoreStatus.None;
		}
	}

	public delegate AssetOperation DGLoadAssetAsync(string path, Action<UnityEngine.Object, AssetOperation> obj, ExternalManager.ELoadMode mode, LoadPriority priority = LoadPriority.Low);

	public DGLoadAssetAsync loadHandler;

	private Dictionary<long, AnimatorTimelineData> m_dic = new Dictionary<long, AnimatorTimelineData>();

	private List<long> m_waitDelete = new List<long>();

	private const int s_release_time = 10;

	public override void LateUpdate()
	{
		using (new ProfilerScopeName("AnimatorTimelineManager::LateUpdate"))
		{
			m_waitDelete.Clear();
			foreach (KeyValuePair<long, AnimatorTimelineData> item in m_dic)
			{
				if (item.Value.marks.Count <= 0 && (Macro.isLoadingSceneClearPool || Time.time - item.Value.time > 10f))
				{
					m_waitDelete.Add(item.Key);
				}
			}
			for (int i = 0; i < m_waitDelete.Count; i++)
			{
				long key = m_waitDelete.get_Item(i);
				m_dic.get_Item(key).Clear();
				m_dic.Remove(m_waitDelete.get_Item(i));
			}
		}
	}

	public void ManualGC()
	{
		bool isLoadingSceneClearPool = Macro.isLoadingSceneClearPool;
		Macro.isLoadingSceneClearPool = true;
		Singleton<AnimatorTimelineManager>.p_instance?.Update();
		Singleton<AnimatorTimelineManager>.p_instance?.LateUpdate();
		Macro.isLoadingSceneClearPool = isLoadingSceneClearPool;
	}

	public static void Store(int markIndex, Dictionary<long, string> pathDic, Action onStoreOver, LoadPriority priority = LoadPriority.Low)
	{
		if (pathDic.Count <= 0)
		{
			onStoreOver?.Invoke();
			return;
		}
		int count = pathDic.Count;
		Action action = () =>
		{
			count--;
			if (count <= 0)
			{
				onStoreOver?.Invoke();
			}
		};
		foreach (KeyValuePair<long, string> item in pathDic)
		{
			if (!Singleton<AnimatorTimelineManager>.p_instance.m_dic.ContainsKey(item.Key))
			{
				AnimatorTimelineData animatorTimelineData = new AnimatorTimelineData();
				animatorTimelineData.animatorStateTimeLine = null;
				animatorTimelineData.OnStoreEnd = new Dictionary<int, EventListHandler>();
				Singleton<AnimatorTimelineManager>.p_instance.m_dic.Add(item.Key, animatorTimelineData);
			}
			MarkReference(item.Key, markIndex);
			PreloadComponent.EStoreStatus status = Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(item.Key).Status;
			if (status == PreloadComponent.EStoreStatus.Success || status == PreloadComponent.EStoreStatus.Failed)
			{
				action();
				continue;
			}
			Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(item.Key).OnStoreEnd.TryAdd(markIndex, new EventListHandler());
			Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(item.Key).OnStoreEnd.get_Item(markIndex).Add(action);
			if (status == PreloadComponent.EStoreStatus.Loading && Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(item.Key).handle.IsValid)
			{
				_ = Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(item.Key).marks.Count;
				continue;
			}
			Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(item.Key).Status = ((Singleton<AnimatorTimelineManager>.p_instance.loadHandler != null) ? PreloadComponent.EStoreStatus.Loading : PreloadComponent.EStoreStatus.Failed);
			Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(item.Key).handle = StoreOne(item.Key, item.Value, priority);
		}
	}

	private static AssetOperation StoreOne(long pathHash, string path, LoadPriority priority = LoadPriority.Low)
	{
		if (Singleton<AnimatorTimelineManager>.p_instance.loadHandler == null)
		{
			return default;
		}
		return Singleton<AnimatorTimelineManager>.p_instance.loadHandler(path, (UnityEngine.Object o, AssetOperation h) =>
		{
			Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(pathHash).Status = ((o == null) ? PreloadComponent.EStoreStatus.Failed : PreloadComponent.EStoreStatus.Success);
			if (!(o == null))
			{
				AnimatorStateTimeLineData animatorStateTimeLineData = o as AnimatorStateTimeLineData;
				if (animatorStateTimeLineData != null)
				{
					Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(pathHash).animatorStateTimeLine = animatorStateTimeLineData;
				}
			}
			foreach (EventListHandler value in Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(pathHash).OnStoreEnd.Values)
			{
				value.Invoke();
			}
		}, Macro.isForceSyncLoadAsset ? ExternalManager.ELoadMode.Sync : ExternalManager.ELoadMode.Async, priority);
	}

	public static void AddStateMode(string path, int markIndex, StateModeTypeMask modeTypeMask)
	{
		if (string.IsNullOrEmpty(path))
		{
			return;
		}
		List<string> modeStateNames = TDPreloadStatePriorityTable.GetModeStateNames(modeTypeMask);
		if (modeStateNames == null || modeStateNames.Count == 0)
		{
			return;
		}
		AnimatorStateTimeLineConfigPreloadData animatorStateTimeLineConfigPreloadData = CommonManager<AnimatorStateTimeLineConfigPreloadData>.Get(path);
		if (animatorStateTimeLineConfigPreloadData.timelinePaths == null)
		{
			return;
		}
		Dictionary<long, string> dictionary = new Dictionary<long, string>();
		for (int i = 0; i < animatorStateTimeLineConfigPreloadData.timelinePaths.Count; i++)
		{
			AnimatorStateTimeLineConfigPreloadData.TimelinePath timelinePath = animatorStateTimeLineConfigPreloadData.timelinePaths.get_Item(i);
			if (!modeStateNames.Contains(timelinePath.stateName))
			{
				continue;
			}
			int hashCode = animatorStateTimeLineConfigPreloadData.timelinePaths.get_Item(i).timelinePath.GetHashCode();
			dictionary.Add(hashCode, animatorStateTimeLineConfigPreloadData.timelinePaths.get_Item(i).timelinePath);
			UnpreloadComponent.AddAnimatorTimelineMark(hashCode, markIndex);
			List<AnimatorStateTimeLineConfigPreloadData.ResourceMapIndex> resourceMapIndex = timelinePath.resourceMapIndex;
			if (resourceMapIndex == null || resourceMapIndex.Count <= 0)
			{
				continue;
			}
			for (int j = 0; j < timelinePath.resourceMapIndex.Count; j++)
			{
				RuntimeResourceType type = timelinePath.resourceMapIndex.get_Item(j).Type;
				List<int> indexList = timelinePath.resourceMapIndex.get_Item(j).IndexList;
				switch (type)
				{
				case RuntimeResourceType.Effect:
					EffectManager.StoreAnimatorTimelineEffect(indexList, animatorStateTimeLineConfigPreloadData, markIndex);
					break;
				case RuntimeResourceType.Bullet:
					SkillConfigManager.StoreAnimatorTimelineBullets(indexList, animatorStateTimeLineConfigPreloadData, markIndex);
					break;
				case RuntimeResourceType.Model:
					ModelManager.StoreAnimatorTimelineModel(indexList, animatorStateTimeLineConfigPreloadData, markIndex);
					break;
				case RuntimeResourceType.Timeline:
					TimelineManager.StoreAnimatorTimelineTimeline(indexList, animatorStateTimeLineConfigPreloadData, markIndex);
					break;
				}
			}
		}
		Store(markIndex, dictionary, null);
	}

	public static void AddState(string configPath, string stateName, int markIndex)
	{
		AnimatorStateTimeLineConfigPreloadData animatorStateTimeLineConfigPreloadData = CommonManager<AnimatorStateTimeLineConfigPreloadData>.Get(configPath);
		if (animatorStateTimeLineConfigPreloadData.timelinePaths == null)
		{
			return;
		}
		Dictionary<long, string> dictionary = new Dictionary<long, string>();
		for (int i = 0; i < animatorStateTimeLineConfigPreloadData.timelinePaths.Count; i++)
		{
			if (stateName.Equals(animatorStateTimeLineConfigPreloadData.timelinePaths.get_Item(i).stateName))
			{
				int hashCode = animatorStateTimeLineConfigPreloadData.timelinePaths.get_Item(i).timelinePath.GetHashCode();
				dictionary.Add(hashCode, animatorStateTimeLineConfigPreloadData.timelinePaths.get_Item(i).timelinePath);
				UnpreloadComponent.AddAnimatorTimelineMark(hashCode, markIndex);
			}
		}
		Store(markIndex, dictionary, null);
	}

	public static AnimatorStateTimeLineData Get(long id)
	{
		if (Singleton<AnimatorTimelineManager>.p_instance.m_dic.TryGetValue(id, out var value))
		{
			return value.animatorStateTimeLine;
		}
		return null;
	}

	public static void SwitchAsyncToSync(string path, long pathHash)
	{
		if (Singleton<AnimatorTimelineManager>.p_instance.loadHandler == null)
		{
			return;
		}
		AnimatorTimelineData value = null;
		if (Singleton<AnimatorTimelineManager>.p_instance.m_dic.TryGetValue(pathHash, out value))
		{
			if (value.handle.IsDone)
			{
				return;
			}
			value.handle.Dispose();
			value.Status = PreloadComponent.EStoreStatus.Loading;
		}
		else
		{
			value = new AnimatorTimelineData();
			value.animatorStateTimeLine = null;
			value.OnStoreEnd = new Dictionary<int, EventListHandler>();
			value.Status = PreloadComponent.EStoreStatus.Loading;
			Singleton<AnimatorTimelineManager>.p_instance.m_dic.Add(pathHash, value);
		}
		value.handle = Singleton<AnimatorTimelineManager>.p_instance.loadHandler(path, (UnityEngine.Object o, AssetOperation h) =>
		{
			Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(pathHash).Status = ((o == null) ? PreloadComponent.EStoreStatus.Failed : PreloadComponent.EStoreStatus.Success);
			if (!(o == null))
			{
				AnimatorStateTimeLineData animatorStateTimeLineData = o as AnimatorStateTimeLineData;
				if (animatorStateTimeLineData != null)
				{
					Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(pathHash).animatorStateTimeLine = animatorStateTimeLineData;
				}
			}
			foreach (EventListHandler value2 in Singleton<AnimatorTimelineManager>.p_instance.m_dic.get_Item(pathHash).OnStoreEnd.Values)
			{
				value2.Invoke();
			}
		}, ExternalManager.ELoadMode.Sync, LoadPriority.Critical);
	}

	public static void MarkReference(long index, int markIndex)
	{
		if (Singleton<AnimatorTimelineManager>.p_instance.m_dic.TryGetValue(index, out var value) && !value.marks.Contains(markIndex))
		{
			value.marks.Add(markIndex);
			value.time = Time.time;
		}
	}

	public static void UnMarkReference(long index, int markIndex)
	{
		if (Singleton<AnimatorTimelineManager>.p_instance.m_dic.TryGetValue(index, out var value))
		{
			if (value.marks.Contains(markIndex))
			{
				value.marks.Remove(markIndex);
				value.time = Time.time;
			}
			value.OnStoreEnd.Remove(markIndex);
		}
	}

	public override void Reset()
	{
		base.Reset();
		AnimatorTimelineAudioGroupUtility.ResetSharedRuntime();
		foreach (KeyValuePair<long, AnimatorTimelineData> item in m_dic)
		{
			item.Value.handle.Dispose();
		}
		m_waitDelete.Clear();
		m_dic.Clear();
	}
}
