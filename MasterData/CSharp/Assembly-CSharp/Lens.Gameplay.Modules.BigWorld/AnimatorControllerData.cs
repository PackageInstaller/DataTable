using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine.Rendering;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class AnimatorControllerData
{
	public class EntityPreloadPriority : IClass
	{
		public int overrideTypeId;

		public StateModeTypeMask modeTypeMask;

		public List<ReferenceClipLoadTaskHandle> handles = new List<ReferenceClipLoadTaskHandle>();

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Clear()
		{
			for (int i = 0; i < handles.Count; i++)
			{
				handles.get_Item(i).Release();
			}
			handles.Clear();
		}

		public void OnReset()
		{
			for (int i = 0; i < handles.Count; i++)
			{
				handles.get_Item(i).Release();
			}
			handles.Clear();
		}
	}

	public class EntityPreloadOtherPriority : IClass
	{
		public int overrideTypeId;

		public string[] stateNames;

		public List<ReferenceClipLoadTaskHandle> handles = new List<ReferenceClipLoadTaskHandle>();

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void Clear()
		{
			for (int i = 0; i < handles.Count; i++)
			{
				handles.get_Item(i).Release();
			}
			handles.Clear();
		}

		public void OnReset()
		{
			for (int i = 0; i < handles.Count; i++)
			{
				handles.get_Item(i).Release();
			}
			handles.Clear();
		}
	}

	public struct CollectionData
	{
		public string stateName;

		public ReferenceClip referenceClip;

		public List<ClipMotion> clipMotions;
	}

	private struct ReferenceClipKey : IEquatable<ReferenceClipKey>
	{
		public int overrideTypeId;

		public string stateName;

		public ReferenceClipKey(int overrideTypeId, string stateName)
		{
			this.overrideTypeId = overrideTypeId;
			this.stateName = string.Intern(stateName);
		}

		public ReferenceClipKey(string stateName)
		{
			overrideTypeId = 0;
			this.stateName = string.Intern(stateName);
		}

		public bool Equals(ReferenceClipKey other)
		{
			if (overrideTypeId == other.overrideTypeId)
			{
				return stateName.Equals(other.stateName, StringComparison.Ordinal);
			}
			return false;
		}

		public int GetHashCode(object obj)
		{
			return HashCode.Combine(overrideTypeId, stateName);
		}
	}

	private struct OverridePriorityKey : IEquatable<OverridePriorityKey>
	{
		public int entityId;

		public int overrideTypeId;

		public OverridePriorityKey(int overrideTypeId, int entityId)
		{
			this.overrideTypeId = overrideTypeId;
			this.entityId = entityId;
		}

		public OverridePriorityKey(int entityId)
		{
			overrideTypeId = 0;
			this.entityId = entityId;
		}

		public bool Equals(OverridePriorityKey other)
		{
			if (overrideTypeId == other.overrideTypeId)
			{
				return entityId == other.entityId;
			}
			return false;
		}

		public int GetHashCode(object obj)
		{
			return HashCode.Combine(overrideTypeId, entityId);
		}
	}

	public bool useLoadTaskPool = true;

	public List<int> marks = new List<int>();

	public AnimatorController animatorController;

	public float time;

	public AssetOperation handle;

	public Dictionary<long, CollectionData> tempReferenceClipDict = new Dictionary<long, CollectionData>();

	public Dictionary<long, ReferenceClipLoadTask> loadTaskReferenceIdDict = new Dictionary<long, ReferenceClipLoadTask>();

	private Dictionary<ReferenceClipKey, long> keyToIdDict = new Dictionary<ReferenceClipKey, long>();

	private Dictionary<ReferenceClipKey, ReferenceClipLoadTask> preloadTaskReferenceDict = new Dictionary<ReferenceClipKey, ReferenceClipLoadTask>();

	private Dictionary<int, EntityPreloadPriority> noOverridePriorities = new Dictionary<int, EntityPreloadPriority>();

	private Dictionary<OverridePriorityKey, EntityPreloadPriority> overridePriorities = new Dictionary<OverridePriorityKey, EntityPreloadPriority>();

	private EntityPreloadOtherPriority otherPrioritie;

	private Dictionary<int, EntityPreloadOtherPriority> otherPriorities = new Dictionary<int, EntityPreloadOtherPriority>();

	public PreloadComponent.EStoreStatus Status;

	public Dictionary<int, EventListHandler> OnStoreEnd = new Dictionary<int, EventListHandler>();

	public bool isCollectionLoadTask;

	public void CollectionLoadTask(Action callback = null, bool syncLod0 = false, LoadPriority entityFloor = LoadPriority.Low)
	{
		if (isCollectionLoadTask)
		{
			callback?.Invoke();
			return;
		}
		isCollectionLoadTask = true;
		foreach (ReferenceClip referenceClip in animatorController.referenceClips)
		{
			tempReferenceClipDict.Add(referenceClip.referenceId, new CollectionData
			{
				referenceClip = referenceClip,
				clipMotions = new List<ClipMotion>()
			});
		}
		foreach (AnimatorControllerLayer layer in animatorController.layers)
		{
			CollectionLoadTask(layer);
		}
		ReferenceCallback referenceCallback = ClassManager.Get<ReferenceCallback>();
		referenceCallback.AddRef();
		foreach (CollectionData value2 in tempReferenceClipDict.Values)
		{
			ReferenceClipLoadTask value = null;
			ReferenceClipKey key = new ReferenceClipKey(value2.referenceClip.overrideTypeId, value2.stateName);
			if (useLoadTaskPool)
			{
				if (!preloadTaskReferenceDict.TryGetValue(key, out value))
				{
					value = AnimatorControllerManager.GetLoadTask(value2.referenceClip, value2.stateName, value2.clipMotions);
				}
				else
				{
					value.SetData(value2.referenceClip, value2.stateName, value2.clipMotions);
				}
			}
			else if (!preloadTaskReferenceDict.TryGetValue(key, out value))
			{
				value = new ReferenceClipLoadTask();
				value.SetTask(value2.referenceClip, value2.stateName, value2.clipMotions);
			}
			else
			{
				value.SetData(value2.referenceClip, value2.stateName, value2.clipMotions);
			}
			loadTaskReferenceIdDict.Add(value2.referenceClip.referenceId, value);
			keyToIdDict.Add(key, value2.referenceClip.referenceId);
		}
		tempReferenceClipDict.Clear();
		UpdateAllPriorityPreload(referenceCallback, syncLod0, entityFloor);
		foreach (ReferenceClipLoadTask value3 in preloadTaskReferenceDict.Values)
		{
			if (value3.status == ReferenceClipLoadStatus.Preload)
			{
				value3.Completed();
				value3.version++;
			}
		}
		preloadTaskReferenceDict.Clear();
		referenceCallback.onCallback = callback;
		referenceCallback.DecRef();
	}

	private bool GetReferenceClipLoadTask(int overrideTypeId, string stateName, out ReferenceClipLoadTask referenceClipLoadTask)
	{
		referenceClipLoadTask = null;
		if (keyToIdDict.TryGetValue(new ReferenceClipKey(overrideTypeId, stateName), out var value))
		{
			return GetReferenceClipLoadTask(value, out referenceClipLoadTask);
		}
		return false;
	}

	private bool GetReferenceClipLoadTask(long referenceId, out ReferenceClipLoadTask referenceClipLoadTask)
	{
		return loadTaskReferenceIdDict.TryGetValue(referenceId, out referenceClipLoadTask);
	}

	private bool GetReferenceClipPreloadTask(ReferenceClipKey referenceClipKey, out ReferenceClipLoadTask referenceClipLoadTask)
	{
		return preloadTaskReferenceDict.TryGetValue(referenceClipKey, out referenceClipLoadTask);
	}

	public ReferenceClipLoadTask GetReferenceClipPreloadTask(int overrideTypeId, string stateName)
	{
		ReferenceClipLoadTask referenceClipLoadTask = null;
		if (!GetReferenceClipPreloadTask(new ReferenceClipKey(overrideTypeId, stateName), out referenceClipLoadTask))
		{
			referenceClipLoadTask = AnimatorControllerManager.GetPreloadTask(stateName, overrideTypeId);
			preloadTaskReferenceDict.Add(new ReferenceClipKey(overrideTypeId, stateName), referenceClipLoadTask);
		}
		return referenceClipLoadTask;
	}

	public void PreloadReferenceClipByPriority(ReferenceCallback refCallback, List<ReferenceClipLoadTaskHandle> handles, int overrideTypeId, bool syncLod0 = false, bool createHandles = true, LoadPriority entityFloor = LoadPriority.Low)
	{
		if (AnimatorControllerManager.CanPreload(StatePriority.Lod0))
		{
			for (int i = 0; i < AnimatorControllerManager.tempLod0StateNameList.Count; i++)
			{
				if (!GetReferenceClipLoadTask(overrideTypeId, AnimatorControllerManager.tempLod0StateNameList.get_Item(i), out var referenceClipLoadTask))
				{
					continue;
				}
				if (createHandles)
				{
					ReferenceClipLoadTaskHandle item = new ReferenceClipLoadTaskHandle(referenceClipLoadTask);
					if (item.status == ReferenceClipLoadStatus.UnLoad)
					{
						if (syncLod0 || Macro.isForceSyncLoadAsset)
						{
							referenceClipLoadTask.LoadSync();
						}
						else if (refCallback != null)
						{
							refCallback.AddRef();
							item.OnCompleted += () =>
							{
								refCallback.DecRef();
							};
							LoadPriority loadPriority = AnimatorControllerManager.GetPriority(StatePriority.Lod0);
							if (loadPriority < entityFloor)
							{
								loadPriority = entityFloor;
							}
							referenceClipLoadTask.LoadAsync(loadPriority);
						}
						else
						{
							AnimatorControllerManager.AddPriorityBuckets(StatePriority.Lod0, referenceClipLoadTask);
						}
					}
					handles.Add(item);
				}
				else if (referenceClipLoadTask.status == ReferenceClipLoadStatus.UnLoad)
				{
					if (syncLod0 || Macro.isForceSyncLoadAsset)
					{
						referenceClipLoadTask.LoadSync();
						continue;
					}
					LoadPriority priority = AnimatorControllerManager.GetPriority(StatePriority.Lod0);
					referenceClipLoadTask.LoadAsync(priority);
				}
			}
		}
		if (AnimatorControllerManager.CanPreload(StatePriority.Lod1))
		{
			for (int num = 0; num < AnimatorControllerManager.tempLod1StateNameList.Count; num++)
			{
				if (!GetReferenceClipLoadTask(overrideTypeId, AnimatorControllerManager.tempLod1StateNameList.get_Item(num), out var referenceClipLoadTask2))
				{
					continue;
				}
				if (createHandles)
				{
					ReferenceClipLoadTaskHandle item2 = new ReferenceClipLoadTaskHandle(referenceClipLoadTask2);
					if (item2.status == ReferenceClipLoadStatus.UnLoad)
					{
						if (Macro.isForceSyncLoadAsset)
						{
							referenceClipLoadTask2.LoadSync();
						}
						else if (refCallback != null)
						{
							refCallback.AddRef();
							item2.OnCompleted += () =>
							{
								refCallback.DecRef();
							};
							LoadPriority loadPriority2 = AnimatorControllerManager.GetPriority(StatePriority.Lod1);
							if (loadPriority2 < entityFloor)
							{
								loadPriority2 = entityFloor;
							}
							referenceClipLoadTask2.LoadAsync(loadPriority2);
						}
						else
						{
							AnimatorControllerManager.AddPriorityBuckets(StatePriority.Lod1, referenceClipLoadTask2);
						}
					}
					handles.Add(item2);
				}
				else if (referenceClipLoadTask2.status == ReferenceClipLoadStatus.UnLoad)
				{
					if (Macro.isForceSyncLoadAsset)
					{
						referenceClipLoadTask2.LoadSync();
						continue;
					}
					LoadPriority priority2 = AnimatorControllerManager.GetPriority(StatePriority.Lod1);
					referenceClipLoadTask2.LoadAsync(priority2);
				}
			}
		}
		if (AnimatorControllerManager.CanPreload(StatePriority.Lod2))
		{
			for (int num2 = 0; num2 < AnimatorControllerManager.tempLod2StateNameList.Count; num2++)
			{
				if (!GetReferenceClipLoadTask(overrideTypeId, AnimatorControllerManager.tempLod2StateNameList.get_Item(num2), out var referenceClipLoadTask3))
				{
					continue;
				}
				if (createHandles)
				{
					ReferenceClipLoadTaskHandle item3 = new ReferenceClipLoadTaskHandle(referenceClipLoadTask3);
					if (item3.status == ReferenceClipLoadStatus.UnLoad)
					{
						if (Macro.isForceSyncLoadAsset)
						{
							referenceClipLoadTask3.LoadSync();
						}
						else
						{
							AnimatorControllerManager.AddPriorityBuckets(StatePriority.Lod2, referenceClipLoadTask3);
						}
					}
					handles.Add(item3);
				}
				else if (referenceClipLoadTask3.status == ReferenceClipLoadStatus.UnLoad)
				{
					if (Macro.isForceSyncLoadAsset)
					{
						referenceClipLoadTask3.LoadSync();
					}
					else
					{
						AnimatorControllerManager.AddPriorityBuckets(StatePriority.Lod2, referenceClipLoadTask3);
					}
				}
			}
		}
		if (AnimatorControllerManager.CanPreload(StatePriority.Lod3))
		{
			for (int num3 = 0; num3 < AnimatorControllerManager.tempLod3StateNameList.Count; num3++)
			{
				if (!GetReferenceClipLoadTask(overrideTypeId, AnimatorControllerManager.tempLod3StateNameList.get_Item(num3), out var referenceClipLoadTask4))
				{
					continue;
				}
				if (createHandles)
				{
					ReferenceClipLoadTaskHandle item4 = new ReferenceClipLoadTaskHandle(referenceClipLoadTask4);
					if (item4.status == ReferenceClipLoadStatus.UnLoad)
					{
						if (Macro.isForceSyncLoadAsset)
						{
							referenceClipLoadTask4.LoadSync();
						}
						else
						{
							AnimatorControllerManager.AddPriorityBuckets(StatePriority.Lod3, referenceClipLoadTask4);
						}
					}
					handles.Add(item4);
				}
				else if (referenceClipLoadTask4.status == ReferenceClipLoadStatus.UnLoad)
				{
					if (Macro.isForceSyncLoadAsset)
					{
						referenceClipLoadTask4.LoadSync();
					}
					else
					{
						AnimatorControllerManager.AddPriorityBuckets(StatePriority.Lod3, referenceClipLoadTask4);
					}
				}
			}
		}
		if (!AnimatorControllerManager.CanPreload(StatePriority.Lod4))
		{
			return;
		}
		for (int num4 = 0; num4 < AnimatorControllerManager.tempLod4StateNameList.Count; num4++)
		{
			if (!GetReferenceClipLoadTask(overrideTypeId, AnimatorControllerManager.tempLod4StateNameList.get_Item(num4), out var referenceClipLoadTask5))
			{
				continue;
			}
			if (createHandles)
			{
				ReferenceClipLoadTaskHandle item5 = new ReferenceClipLoadTaskHandle(referenceClipLoadTask5);
				if (item5.status == ReferenceClipLoadStatus.UnLoad)
				{
					if (Macro.isForceSyncLoadAsset)
					{
						referenceClipLoadTask5.LoadSync();
					}
					else
					{
						AnimatorControllerManager.AddPriorityBuckets(StatePriority.Lod4, referenceClipLoadTask5);
					}
				}
				handles.Add(item5);
			}
			else if (referenceClipLoadTask5.status == ReferenceClipLoadStatus.UnLoad)
			{
				if (syncLod0 || Macro.isForceSyncLoadAsset)
				{
					referenceClipLoadTask5.LoadSync();
				}
				else
				{
					AnimatorControllerManager.AddPriorityBuckets(StatePriority.Lod4, referenceClipLoadTask5);
				}
			}
		}
	}

	public void AddPriority(int entityId, StateModeTypeMask modeTypeMask, int overrideTypeId = 0)
	{
		EntityPreloadPriority entityPreloadPriority = ClassManager.Get<EntityPreloadPriority>();
		entityPreloadPriority.modeTypeMask = modeTypeMask;
		entityPreloadPriority.overrideTypeId = overrideTypeId;
		if (overrideTypeId == 0)
		{
			if (!noOverridePriorities.ContainsKey(entityId))
			{
				noOverridePriorities.Add(entityId, entityPreloadPriority);
				if (Status == PreloadComponent.EStoreStatus.Success)
				{
					UpdatePriorityPreload(entityId, null);
				}
			}
		}
		else if (!overridePriorities.ContainsKey(new OverridePriorityKey(entityId, overrideTypeId)))
		{
			overridePriorities.Add(new OverridePriorityKey(entityId, overrideTypeId), entityPreloadPriority);
			if (Status == PreloadComponent.EStoreStatus.Success)
			{
				UpdateOverridePriorityPreload(entityId, overrideTypeId, null);
			}
		}
	}

	public void AddOtherPriority(int entityId, string[] stateNames)
	{
		EntityPreloadOtherPriority entityPreloadOtherPriority = ClassManager.Get<EntityPreloadOtherPriority>();
		entityPreloadOtherPriority.stateNames = stateNames;
		entityPreloadOtherPriority.overrideTypeId = 0;
		if (!otherPriorities.ContainsKey(entityId))
		{
			otherPriorities.Add(entityId, entityPreloadOtherPriority);
			if (Status == PreloadComponent.EStoreStatus.Success)
			{
				UpdateOtherPriorityPreload(entityId, null);
			}
		}
	}

	public void AddOtherPriority(string[] loadStateNames)
	{
		EntityPreloadOtherPriority entityPreloadOtherPriority = ClassManager.Get<EntityPreloadOtherPriority>();
		entityPreloadOtherPriority.stateNames = loadStateNames;
		otherPrioritie = entityPreloadOtherPriority;
	}

	public void SetPriority(int entityId, StateModeTypeMask modeTypeMask, int overrideTypeId = 0)
	{
		if (overrideTypeId == 0)
		{
			if (noOverridePriorities.TryGetValue(entityId, out var value))
			{
				value.modeTypeMask |= modeTypeMask;
			}
			else
			{
				value = ClassManager.Get<EntityPreloadPriority>();
				value.modeTypeMask = modeTypeMask;
				value.overrideTypeId = overrideTypeId;
				noOverridePriorities.Add(entityId, value);
			}
			if (Status == PreloadComponent.EStoreStatus.Success)
			{
				ClearPriorityPreload(entityId);
				UpdatePriorityPreload(entityId, null);
			}
		}
		else
		{
			if (overridePriorities.TryGetValue(new OverridePriorityKey(entityId, overrideTypeId), out var value2))
			{
				value2.modeTypeMask |= modeTypeMask;
			}
			else
			{
				value2 = ClassManager.Get<EntityPreloadPriority>();
				value2.modeTypeMask = modeTypeMask;
				value2.overrideTypeId = overrideTypeId;
				overridePriorities.Add(new OverridePriorityKey(entityId, overrideTypeId), value2);
			}
			if (Status == PreloadComponent.EStoreStatus.Success)
			{
				ClearOverridePriorityPreload(entityId, overrideTypeId);
				UpdateOverridePriorityPreload(entityId, overrideTypeId, null);
			}
		}
	}

	public void UnsetPriority(int entityId, StateModeTypeMask modeTypeMask, int overrideTypeId = 0)
	{
		EntityPreloadPriority value2;
		if (overrideTypeId == 0)
		{
			if (noOverridePriorities.TryGetValue(entityId, out var value))
			{
				StateModeTypeMask modeTypeMask2 = value.modeTypeMask;
				value.modeTypeMask &= ~modeTypeMask;
				if (value.modeTypeMask == StateModeTypeMask.None)
				{
					ClassManager.Free(value);
					noOverridePriorities.Remove(entityId);
				}
				else if (value.modeTypeMask != modeTypeMask2 && Status == PreloadComponent.EStoreStatus.Success)
				{
					ClearPriorityPreload(entityId);
					UpdatePriorityPreload(entityId, null);
				}
			}
		}
		else if (overridePriorities.TryGetValue(new OverridePriorityKey(entityId, overrideTypeId), out value2))
		{
			StateModeTypeMask modeTypeMask3 = value2.modeTypeMask;
			value2.modeTypeMask &= ~modeTypeMask;
			if (value2.modeTypeMask == StateModeTypeMask.None)
			{
				ClassManager.Free(value2);
				overridePriorities.Remove(new OverridePriorityKey(entityId, overrideTypeId));
			}
			else if (value2.modeTypeMask != modeTypeMask3 && Status == PreloadComponent.EStoreStatus.Success)
			{
				ClearPriorityPreload(entityId);
				UpdatePriorityPreload(entityId, null);
			}
		}
	}

	public void RemovePriority(int entityId)
	{
		if (noOverridePriorities.TryGetValue(entityId, out var value))
		{
			ClassManager.Free(value);
			noOverridePriorities.Remove(entityId);
		}
		if (otherPriorities.TryGetValue(entityId, out var value2))
		{
			ClassManager.Free(value2);
			otherPriorities.Remove(entityId);
		}
		List<OverridePriorityKey> list = ListPool<OverridePriorityKey>.Get();
		foreach (KeyValuePair<OverridePriorityKey, EntityPreloadPriority> overridePriority in overridePriorities)
		{
			if (overridePriority.Key.entityId == entityId)
			{
				list.Add(overridePriority.Key);
			}
		}
		foreach (OverridePriorityKey item in list)
		{
			ClassManager.Free(overridePriorities.get_Item(item));
			overridePriorities.Remove(item);
		}
		ListPool<OverridePriorityKey>.Release(list);
	}

	public void ClearPriorityPreload(int entityId)
	{
		if (noOverridePriorities.TryGetValue(entityId, out var value))
		{
			value.Clear();
		}
	}

	public void ClearOverridePriorityPreload(int entityId, int overrideTypeId)
	{
		if (overridePriorities.TryGetValue(new OverridePriorityKey(entityId, overrideTypeId), out var value))
		{
			value.Clear();
		}
	}

	public void ClearLodStateNameList()
	{
		AnimatorControllerManager.tempLod0StateNameList.Clear();
		AnimatorControllerManager.tempLod1StateNameList.Clear();
		AnimatorControllerManager.tempLod2StateNameList.Clear();
		AnimatorControllerManager.tempLod3StateNameList.Clear();
		AnimatorControllerManager.tempLod4StateNameList.Clear();
	}

	public void UpdateAllPriorityPreload(ReferenceCallback refCallback, bool syncLod0 = false, LoadPriority entityFloor = LoadPriority.Low)
	{
		foreach (EntityPreloadPriority value in noOverridePriorities.Values)
		{
			ClearLodStateNameList();
			TDPreloadStatePriorityTable.SetLodStateNames(AnimatorControllerManager.tempLod0StateNameList, AnimatorControllerManager.tempLod1StateNameList, AnimatorControllerManager.tempLod2StateNameList, AnimatorControllerManager.tempLod3StateNameList, AnimatorControllerManager.tempLod4StateNameList, value.modeTypeMask);
			PreloadReferenceClipByPriority(refCallback, value.handles, 0, syncLod0, createHandles: true, entityFloor);
		}
		foreach (EntityPreloadPriority value2 in overridePriorities.Values)
		{
			ClearLodStateNameList();
			TDPreloadStatePriorityTable.SetLodStateNames(AnimatorControllerManager.tempLod0StateNameList, AnimatorControllerManager.tempLod1StateNameList, AnimatorControllerManager.tempLod2StateNameList, AnimatorControllerManager.tempLod3StateNameList, AnimatorControllerManager.tempLod4StateNameList, value2.modeTypeMask);
			PreloadReferenceClipByPriority(refCallback, value2.handles, value2.overrideTypeId, syncLod0, createHandles: true, entityFloor);
		}
		if (otherPrioritie != null && otherPrioritie.stateNames != null)
		{
			ClearLodStateNameList();
			string[] stateNames = otherPrioritie.stateNames;
			foreach (string item in stateNames)
			{
				AnimatorControllerManager.tempLod0StateNameList.Add(item);
			}
			PreloadReferenceClipByPriority(refCallback, otherPrioritie.handles, 0, syncLod0, createHandles: true, entityFloor);
		}
		foreach (EntityPreloadOtherPriority value3 in otherPriorities.Values)
		{
			ClearLodStateNameList();
			string[] stateNames = value3.stateNames;
			foreach (string item2 in stateNames)
			{
				AnimatorControllerManager.tempLod0StateNameList.Add(item2);
			}
			PreloadReferenceClipByPriority(refCallback, value3.handles, 0, syncLod0, createHandles: true, entityFloor);
		}
		ClearLodStateNameList();
		foreach (ReferenceClipLoadTask value4 in preloadTaskReferenceDict.Values)
		{
			if (value4.status == ReferenceClipLoadStatus.UnLoad)
			{
				AnimatorControllerManager.tempLod0StateNameList.Add(value4.stateName);
			}
		}
		PreloadReferenceClipByPriority(refCallback, null, 0, syncLod0, createHandles: false, entityFloor);
		ClearLodStateNameList();
	}

	public void UpdatePriorityPreload(int entityId, ReferenceCallback refCallback, bool syncLod0 = false)
	{
		if (noOverridePriorities.TryGetValue(entityId, out var value))
		{
			ClearLodStateNameList();
			TDPreloadStatePriorityTable.SetLodStateNames(AnimatorControllerManager.tempLod0StateNameList, AnimatorControllerManager.tempLod1StateNameList, AnimatorControllerManager.tempLod2StateNameList, AnimatorControllerManager.tempLod3StateNameList, AnimatorControllerManager.tempLod4StateNameList, value.modeTypeMask);
			PreloadReferenceClipByPriority(refCallback, value.handles, 0, syncLod0);
			ClearLodStateNameList();
		}
	}

	public void UpdateOtherPriorityPreload(int entityId, ReferenceCallback refCallback, bool syncLod0 = false)
	{
		if (otherPriorities.TryGetValue(entityId, out var value))
		{
			ClearLodStateNameList();
			string[] stateNames = value.stateNames;
			foreach (string item in stateNames)
			{
				AnimatorControllerManager.tempLod0StateNameList.Add(item);
			}
			PreloadReferenceClipByPriority(refCallback, value.handles, 0, syncLod0);
			ClearLodStateNameList();
		}
	}

	public void UpdateOverridePriorityPreload(int entityId, int overrideTypeId, ReferenceCallback refCallback)
	{
		if (overridePriorities.TryGetValue(new OverridePriorityKey(entityId, overrideTypeId), out var value))
		{
			ClearLodStateNameList();
			TDPreloadStatePriorityTable.SetLodStateNames(AnimatorControllerManager.tempLod0StateNameList, AnimatorControllerManager.tempLod1StateNameList, AnimatorControllerManager.tempLod2StateNameList, AnimatorControllerManager.tempLod3StateNameList, AnimatorControllerManager.tempLod4StateNameList, value.modeTypeMask);
			PreloadReferenceClipByPriority(refCallback, value.handles, value.overrideTypeId);
			ClearLodStateNameList();
		}
	}

	public bool GetUsingLoadTask(string stateName, out ReferenceClipLoadTask loadTask)
	{
		return GetReferenceClipLoadTask(0, stateName, out loadTask);
	}

	public bool GetUsingLoadTask(string stateName, int overrideTypeId, out ReferenceClipLoadTask loadTask)
	{
		return GetReferenceClipLoadTask(overrideTypeId, stateName, out loadTask);
	}

	public bool GetUsingLoadTask(long referenceId, out ReferenceClipLoadTask loadTask)
	{
		return GetReferenceClipLoadTask(referenceId, out loadTask);
	}

	private void CollectionLoadTask(AnimatorControllerLayer layer)
	{
		if (layer.syncedLayerIndex == -1)
		{
			CollectionLoadTask(layer.stateMachine);
			return;
		}
		foreach (StateMotionPair overrideMotion in layer.overrideMotions)
		{
			if (overrideMotion.motion is ClipMotion clipMotion)
			{
				CollectionLoadTask(clipMotion, overrideMotion.state.stateName);
			}
			else if (overrideMotion.motion is BlendTree blendTree)
			{
				CollectionLoadTask(blendTree, overrideMotion.state.stateName);
			}
		}
	}

	private void CollectionLoadTask(Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateMachine stateMachine)
	{
		if (stateMachine == null)
		{
			return;
		}
		foreach (State state in stateMachine.states)
		{
			if (state.motion is ClipMotion clipMotion)
			{
				CollectionLoadTask(clipMotion, state.stateName);
			}
			else if (state.motion is BlendTree blendTree)
			{
				CollectionLoadTask(blendTree, state.stateName);
			}
		}
		foreach (Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateMachine subStateMachine in stateMachine.subStateMachines)
		{
			CollectionLoadTask(subStateMachine);
		}
	}

	private void CollectionLoadTask(BlendTree blendTree, string stateName)
	{
		if (blendTree == null)
		{
			return;
		}
		foreach (Motion childMotion in blendTree.childMotions)
		{
			if (childMotion is ClipMotion clipMotion)
			{
				CollectionLoadTask(clipMotion, stateName);
			}
			else if (childMotion is BlendTree blendTree2)
			{
				CollectionLoadTask(blendTree2, stateName);
			}
		}
	}

	private void CollectionLoadTask(ClipMotion clipMotion, string stateName)
	{
		if (clipMotion == null)
		{
			return;
		}
		if (clipMotion.hasReferenceClipGroup)
		{
			CollectionData value = tempReferenceClipDict.get_Item(clipMotion.referenceClipGroup.referenceId);
			value.clipMotions.Add(clipMotion);
			value.stateName = stateName;
			tempReferenceClipDict.set_Item(clipMotion.referenceClipGroup.referenceId, value);
		}
		if (clipMotion.overrideClipMotions != null)
		{
			OverrideClipMotion[] overrideClipMotions = clipMotion.overrideClipMotions;
			foreach (OverrideClipMotion overrideClipMotion in overrideClipMotions)
			{
				CollectionLoadTask(overrideClipMotion.clipMotion, stateName);
			}
		}
	}

	public void Free()
	{
		if (handle.IsValid)
		{
			handle.Dispose();
			handle = default;
		}
		tempReferenceClipDict.Clear();
		foreach (EntityPreloadPriority value in noOverridePriorities.Values)
		{
			ClassManager.Free(value);
		}
		noOverridePriorities.Clear();
		foreach (EntityPreloadPriority value2 in overridePriorities.Values)
		{
			ClassManager.Free(value2);
		}
		overridePriorities.Clear();
		foreach (EntityPreloadOtherPriority value3 in otherPriorities.Values)
		{
			ClassManager.Free(value3);
		}
		otherPriorities.Clear();
		preloadTaskReferenceDict.Clear();
		foreach (ReferenceClipLoadTask value4 in loadTaskReferenceIdDict.Values)
		{
			if (useLoadTaskPool)
			{
				AnimatorControllerManager.FreeLoadTask(value4);
			}
			else
			{
				value4.Free();
			}
		}
		loadTaskReferenceIdDict.Clear();
		keyToIdDict.Clear();
		OnStoreEnd.Clear();
		if (otherPrioritie != null)
		{
			ClassManager.Free(otherPrioritie);
			otherPrioritie = null;
		}
	}
}
