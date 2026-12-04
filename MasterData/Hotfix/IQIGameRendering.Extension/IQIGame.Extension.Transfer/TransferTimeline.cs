using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;

namespace IQIGame.Extension.Transfer;

[ExecuteAlways]
public class TransferTimeline : IDisposable
{
	private class RunningGroups
	{
		public List<TransferPlayableGroup> runningGroups;

		public List<TransferPlayableGroup> finishedGroups;

		private Action onFinishedCall;

		public RunningGroups(Action call = null)
		{
			onFinishedCall = call;
			runningGroups = new List<TransferPlayableGroup>();
			finishedGroups = new List<TransferPlayableGroup>();
		}

		public bool AddRunningGroup(TransferPlayableGroup g)
		{
			if (runningGroups.Contains(g))
			{
				return false;
			}
			runningGroups.Add(g);
			return true;
		}

		public void AddFinishedGroup(TransferPlayableGroup g)
		{
			if (!finishedGroups.Contains(g))
			{
				finishedGroups.Add(g);
			}
		}

		public bool RemoveFinishedGroups(out Action finishedCall)
		{
			for (int i = 0; i < finishedGroups.Count; i++)
			{
				runningGroups.Remove(finishedGroups.get_Item(i));
			}
			finishedGroups.Clear();
			if (runningGroups.Count > 0)
			{
				finishedCall = null;
				return false;
			}
			finishedCall = onFinishedCall;
			onFinishedCall = null;
			return true;
		}
	}

	private GameObject root;

	private string shaderTitleDefine;

	private DataTransferHandle transferBehavior;

	private Dictionary<TimelineAsset, List<TransferPlayableGroup>> playbleGroupBatch;

	private Dictionary<TimelineAsset, RunningGroups> busyGroupMap;

	private readonly List<TimelineAsset> finishedAssetCache = new List<TimelineAsset>();

	private readonly List<Action> finishedCallbackCache = new List<Action>();

	private bool initialized;

	private DataTransferHandle BehaviorAction
	{
		get
		{
			if (transferBehavior == null)
			{
				transferBehavior = new DataTransferHandle(shaderTitleDefine, root);
			}
			return transferBehavior;
		}
	}

	private bool InValid
	{
		get
		{
			if (!initialized)
			{
				Debug.LogError("Transfer Timeline未初始化");
				return true;
			}
			return false;
		}
	}

	public bool Pause { get; set; }

	public TransferTimeline(GameObject go, string title = null)
	{
		root = go;
		shaderTitleDefine = title;
	}

	public void Prepare()
	{
		transferBehavior = null;
		playbleGroupBatch = new Dictionary<TimelineAsset, List<TransferPlayableGroup>>();
		busyGroupMap = new Dictionary<TimelineAsset, RunningGroups>();
		initialized = true;
	}

	public void Dispose()
	{
		ClearTimelineAssets();
		transferBehavior?.Dispose();
		transferBehavior = null;
		finishedAssetCache.Clear();
		finishedCallbackCache.Clear();
	}

	public void AddTimelineAsset(TimelineAsset asset)
	{
		if (!InValid)
		{
			playbleGroupBatch.set_Item(asset, DataTransferUtility.GetPlayableGroupList(asset));
			for (int i = 0; i < playbleGroupBatch.get_Item(asset).Count; i++)
			{
				playbleGroupBatch.get_Item(asset).get_Item(i).Record(BehaviorAction);
			}
		}
	}

	public void RemoveTimelineAsset(TimelineAsset asset, bool remove = true)
	{
		if (InValid || asset == null)
		{
			return;
		}
		if (playbleGroupBatch.TryGetValue(asset, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i).Stop(BehaviorAction, restore: true);
			}
		}
		if (remove)
		{
			playbleGroupBatch.Remove(asset);
			busyGroupMap.Remove(asset);
		}
	}

	public void ClearTimelineAssets()
	{
		if (playbleGroupBatch == null || playbleGroupBatch.Count < 1)
		{
			return;
		}
		foreach (KeyValuePair<TimelineAsset, List<TransferPlayableGroup>> item in playbleGroupBatch)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				item.Value.get_Item(i).Dispose(BehaviorAction);
			}
		}
		playbleGroupBatch.Clear();
		busyGroupMap.Clear();
	}

	public void PlayTimeline(TimelineAsset asset, Action onFinished = null)
	{
		if (!InValid && playbleGroupBatch.TryGetValue(asset, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				OnGroupPlay(asset, value.get_Item(i), onFinished);
			}
		}
	}

	public void PlayTimeline(TimelineAsset asset, string group, Action onFinished = null)
	{
		if (InValid || !playbleGroupBatch.TryGetValue(asset, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).Equal(group))
			{
				OnGroupPlay(asset, value.get_Item(i), onFinished);
				break;
			}
		}
	}

	public void PlayTimeline(string group, Action onFinished = null)
	{
		if (InValid)
		{
			return;
		}
		foreach (KeyValuePair<TimelineAsset, List<TransferPlayableGroup>> item in playbleGroupBatch)
		{
			TimelineAsset key = item.Key;
			List<TransferPlayableGroup> value = item.Value;
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).Equal(group))
				{
					OnGroupPlay(key, value.get_Item(i), onFinished);
					return;
				}
			}
		}
	}

	public void ResotreTimeline(TimelineAsset asset)
	{
		if (!InValid && playbleGroupBatch.TryGetValue(asset, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				OnGroupRestore(asset, value.get_Item(i));
			}
		}
	}

	public void ResotreTimeline(TimelineAsset asset, string group)
	{
		if (InValid || !playbleGroupBatch.TryGetValue(asset, out var value))
		{
			return;
		}
		for (int i = 0; i < value.Count; i++)
		{
			if (value.get_Item(i).Equal(group))
			{
				OnGroupRestore(asset, value.get_Item(i));
				break;
			}
		}
	}

	private void OnGroupPlay(TimelineAsset asset, TransferPlayableGroup group, Action finishedCall = null)
	{
		if (!busyGroupMap.ContainsKey(asset))
		{
			busyGroupMap.set_Item(asset, new RunningGroups(finishedCall));
		}
		if (busyGroupMap.get_Item(asset).AddRunningGroup(group))
		{
			group.Prepare(BehaviorAction);
		}
	}

	private void OnGroupRestore(TimelineAsset asset, TransferPlayableGroup group)
	{
		group.Stop(BehaviorAction, restore: true);
		if (busyGroupMap.TryGetValue(asset, out var value))
		{
			value.AddFinishedGroup(group);
			if (value.RemoveFinishedGroups(out var finishedCall))
			{
				busyGroupMap.Remove(asset);
				finishedCall?.Invoke();
			}
		}
	}

	public void SetTime(TimelineAsset asset, float time)
	{
		if (playbleGroupBatch.TryGetValue(asset, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i).SetTime(time);
			}
		}
	}

	public void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (Pause)
		{
			return;
		}
		foreach (KeyValuePair<TimelineAsset, RunningGroups> item in busyGroupMap)
		{
			List<TransferPlayableGroup> runningGroups = item.Value.runningGroups;
			for (int i = 0; i < runningGroups.Count; i++)
			{
				if (runningGroups.get_Item(i).Run(deltaTime, unscaledDeltaTime, BehaviorAction))
				{
					item.Value.AddFinishedGroup(runningGroups.get_Item(i));
				}
			}
		}
		finishedAssetCache.Clear();
		finishedCallbackCache.Clear();
		foreach (KeyValuePair<TimelineAsset, RunningGroups> item2 in busyGroupMap)
		{
			if (item2.Value.RemoveFinishedGroups(out var finishedCall))
			{
				finishedAssetCache.Add(item2.Key);
				if (finishedCall != null)
				{
					finishedCallbackCache.Add(finishedCall);
				}
			}
		}
		for (int j = 0; j < finishedAssetCache.Count; j++)
		{
			busyGroupMap.Remove(finishedAssetCache.get_Item(j));
		}
		for (int k = 0; k < finishedCallbackCache.Count; k++)
		{
			finishedCallbackCache.get_Item(k)();
		}
	}
}
