using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Core;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityPreloadManager : Singleton<EntityPreloadManager>
{
	public enum EEntityPreloadMaxCount
	{
		Low,
		Med,
		High
	}

	public struct LoadInfo
	{
		public string Name;

		public double Duration;
	}

	public enum EFrameActionTaskGroup
	{
		NULL,
		createEntity
	}

	public class FrameActionTaskGroupData
	{
		public class ActionTaskData : IClass
		{
			public int id;

			public CancellationToken cancellationToken;

			public uint objIndex { get; set; }

			public int version { get; set; }

			public void OnReset()
			{
				id = 0;
				cancellationToken = default;
			}
		}

		private static int _idGen;

		public EFrameActionTaskGroup FrameActionTaskGroup;

		public int oneFrameActionWeightLimit;

		public int curFrameActionWeight;

		private List<ActionTaskData> m_vActionTask = new List<ActionTaskData>();

		public int dynamicActionWeightLimit => _GetDynamicActionWeightLimit(oneFrameActionWeightLimit, taskCount);

		public int taskCount => m_vActionTask.Count;

		public static int _GenID()
		{
			return ++_idGen;
		}

		private static int _GetDynamicActionWeightLimit(int _oneFrameActionLimit, int _taskCount)
		{
			int num = _GetTargetFrameRate();
			return Mathf.Clamp(Mathf.CeilToInt((float)_taskCount / (float)num), 1, 2) * _oneFrameActionLimit;
		}

		public int PushTaskID(int id, CancellationToken cancellationToken = default(CancellationToken))
		{
			ActionTaskData actionTaskData = ClassManager.Get<ActionTaskData>();
			actionTaskData.id = id;
			actionTaskData.cancellationToken = cancellationToken;
			m_vActionTask.Add(actionTaskData);
			return id;
		}

		public int CurTask()
		{
			int result = 0;
			ActionTaskData actionTaskData = ((m_vActionTask.Count > 0) ? m_vActionTask.get_Item(0) : null);
			while (actionTaskData != null && actionTaskData.cancellationToken.IsCancellationRequested)
			{
				m_vActionTask.RemoveAt(0);
				ClassManager.Free(actionTaskData);
				actionTaskData = ((m_vActionTask.Count > 0) ? m_vActionTask.get_Item(0) : null);
			}
			if (actionTaskData != null)
			{
				result = actionTaskData.id;
			}
			return result;
		}

		public bool RemoveTask(int id)
		{
			bool result = false;
			for (int i = 0; i < m_vActionTask.Count; i++)
			{
				if (m_vActionTask.get_Item(i).id == id)
				{
					ActionTaskData obj = m_vActionTask.get_Item(i);
					m_vActionTask.RemoveAt(i);
					ClassManager.Free(obj);
					result = true;
					break;
				}
			}
			return result;
		}
	}

	public delegate bool DGCheckIsStored<in TKey>(TKey key);

	public static bool EnablePreload;

	public static bool EntitySplit;

	public static int MaxPreloadCount = 3;

	public static List<PreloadComponent> PreloadComponentsQueue = new List<PreloadComponent>();

	public static List<PreloadComponent> RunningPreloadComponents = new List<PreloadComponent>();

	public static List<LoadInfo> LoadInfos = new List<LoadInfo>();

	private static Dictionary<EFrameActionTaskGroup, FrameActionTaskGroupData> m_mFrameActionTaskGroupData = new Dictionary<EFrameActionTaskGroup, FrameActionTaskGroupData>();

	public static int PreloadCount => RunningPreloadComponents.Count;

	public override void Reset()
	{
		base.Reset();
		MaxPreloadCount = 3;
	}

	public override void Update()
	{
		base.Update();
		EntitySplit = BattleConfigManager.EntityPreloadConfig.EntitySplit;
		EnablePreload = BattleConfigManager.EntityPreloadConfig.EnablePreload;
		SetMaxPreloadCount(EEntityPreloadMaxCount.Low);
		int val = MaxPreloadCount - PreloadCount;
		val = Math.Max(val, 0);
		for (int i = 0; i < val; i++)
		{
			if (PreloadComponentsQueue.Count == 0)
			{
				break;
			}
			PreloadComponent component = PreloadComponentsQueue.get_Item(0);
			PreloadComponentsQueue.RemoveAt(0);
			RunPreloadComponent(component);
		}
	}

	public static void SetMaxPreloadCount(EEntityPreloadMaxCount entityPreloadMaxCount)
	{
		switch (entityPreloadMaxCount)
		{
		case EEntityPreloadMaxCount.Low:
			MaxPreloadCount = BattleConfigManager.EntityPreloadConfig.LowMaxPreloadCount;
			break;
		case EEntityPreloadMaxCount.Med:
			MaxPreloadCount = BattleConfigManager.EntityPreloadConfig.MedMaxPreloadCount;
			break;
		case EEntityPreloadMaxCount.High:
			MaxPreloadCount = BattleConfigManager.EntityPreloadConfig.HighMaxPreloadCount;
			break;
		}
	}

	public static void AddPreloadComponent(PreloadComponent component)
	{
		foreach (PreloadComponent runningPreloadComponent in RunningPreloadComponents)
		{
			if (!(component is PreloadMonsterComponent))
			{
				if (!(component is PreloadSkillComponent))
				{
					if (component is PreloadAsyncComponent && runningPreloadComponent.ConfigID == component.ConfigID && runningPreloadComponent.preloadName == component.preloadName && runningPreloadComponent is PreloadAsyncComponent)
					{
						runningPreloadComponent.onPreloadFinish = (Action)System.Delegate.Combine(runningPreloadComponent.onPreloadFinish, component.onPreloadFinish);
						return;
					}
				}
				else if (runningPreloadComponent.ConfigID == component.ConfigID && runningPreloadComponent is PreloadSkillComponent)
				{
					runningPreloadComponent.onPreloadFinish = (Action)System.Delegate.Combine(runningPreloadComponent.onPreloadFinish, component.onPreloadFinish);
					return;
				}
			}
			else if (runningPreloadComponent.ConfigID == component.ConfigID && runningPreloadComponent is PreloadMonsterComponent)
			{
				runningPreloadComponent.onPreloadFinish = (Action)System.Delegate.Combine(runningPreloadComponent.onPreloadFinish, component.onPreloadFinish);
				return;
			}
		}
		foreach (PreloadComponent item in PreloadComponentsQueue)
		{
			if (!(component is PreloadMonsterComponent))
			{
				if (!(component is PreloadSkillComponent))
				{
					if (component is PreloadAsyncComponent && item.ConfigID == component.ConfigID && item.preloadName == component.preloadName && item is PreloadAsyncComponent)
					{
						item.onPreloadFinish = (Action)System.Delegate.Combine(item.onPreloadFinish, component.onPreloadFinish);
						return;
					}
				}
				else if (item.ConfigID == component.ConfigID && item is PreloadSkillComponent)
				{
					item.onPreloadFinish = (Action)System.Delegate.Combine(item.onPreloadFinish, component.onPreloadFinish);
					return;
				}
			}
			else if (item.ConfigID == component.ConfigID && item is PreloadMonsterComponent)
			{
				item.onPreloadFinish = (Action)System.Delegate.Combine(item.onPreloadFinish, component.onPreloadFinish);
				return;
			}
		}
		component.priority = BattleConfigManager.GetPreloadPriority(component);
		if (!EntitySplit && component.priority <= BattleConfigManager.GetPreloadPriority(typeof(PreloadComponent)))
		{
			RunPreloadComponent(component);
			return;
		}
		for (int i = 0; i < PreloadComponentsQueue.Count; i++)
		{
			if (component.priority < PreloadComponentsQueue.get_Item(i).priority)
			{
				PreloadComponentsQueue.Insert(i, component);
				return;
			}
		}
		PreloadComponentsQueue.Add(component);
	}

	private static void RunPreloadComponent(PreloadComponent component)
	{
		RunningPreloadComponents.Add(component);
		PreloadComponent preloadComponent = component;
		preloadComponent.onPreloadFinish = (Action)System.Delegate.Combine(preloadComponent.onPreloadFinish, (Action)(() =>
		{
			RunningPreloadComponents.Remove(component);
		}));
		component.Build();
	}

	public static int _GetTargetFrameRate()
	{
		int num = (Application.isMobilePlatform ? 30 : 60);
		int targetFrameRate = Application.targetFrameRate;
		int b = ((targetFrameRate > 0 && targetFrameRate <= 120) ? (Application.targetFrameRate / 2) : num);
		return Mathf.Max(num / 2, b);
	}

	public static float _GetTargetFrameCost()
	{
		int num = _GetTargetFrameRate();
		return 1f / (float)num;
	}

	private static FrameActionTaskGroupData GetFrameActionTaskGroupData(EFrameActionTaskGroup frameActionTaskGroup)
	{
		m_mFrameActionTaskGroupData.TryGetValue(frameActionTaskGroup, out var value);
		return value;
	}

	public static FrameActionTaskGroupData GetOrCreateFrameActionTaskGroupData(EFrameActionTaskGroup taskGroup)
	{
		FrameActionTaskGroupData frameActionTaskGroupData = GetFrameActionTaskGroupData(taskGroup);
		if (frameActionTaskGroupData == null)
		{
			frameActionTaskGroupData = new FrameActionTaskGroupData();
			frameActionTaskGroupData.FrameActionTaskGroup = taskGroup;
			if (taskGroup == EFrameActionTaskGroup.createEntity)
			{
				frameActionTaskGroupData.oneFrameActionWeightLimit = 3;
			}
			m_mFrameActionTaskGroupData.Add(taskGroup, frameActionTaskGroupData);
		}
		return frameActionTaskGroupData;
	}

	public static async UniTaskVoid FrameActionTask(EFrameActionTaskGroup emTaskGroup, Action onAction, int weight = 1, CancellationToken? _token = null)
	{
		_token?.ThrowIfCancellationRequested();
		FrameActionTaskGroupData taskGroupData = null;
		int taskID = 0;
		if (Macro.OPEN_ENTITY_FRAMES_LOAD)
		{
			taskGroupData = GetOrCreateFrameActionTaskGroupData(emTaskGroup);
			taskID = taskGroupData.PushTaskID(FrameActionTaskGroupData._GenID(), _token ?? CancellationToken.None);
			if (taskGroupData.CurTask() != taskID)
			{
				await UniTask.WaitUntil(() => taskGroupData.CurTask() == taskID, PlayerLoopTiming.Update, _token ?? CancellationToken.None);
			}
			while (taskGroupData.curFrameActionWeight >= taskGroupData.dynamicActionWeightLimit)
			{
				await UniTask.Yield(PlayerLoopTiming.Update, _token ?? CancellationToken.None);
				taskGroupData.curFrameActionWeight = Mathf.Max(0, taskGroupData.curFrameActionWeight - taskGroupData.dynamicActionWeightLimit);
			}
			taskGroupData.curFrameActionWeight += weight;
		}
		try
		{
			onAction?.Invoke();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
		if (taskGroupData != null && taskID != 0)
		{
			taskGroupData.RemoveTask(taskID);
		}
	}

	private static async UniTaskVoid _FrameStoreTask<TKey, TValue>(Dictionary<TKey, TValue> pathDic, EFrameActionTaskGroup emTaskGroup, Action<KeyValuePair<TKey, TValue>> onActionPair, DGCheckIsStored<TKey> checkIsStored, int weight = 1, CancellationTokenSource cts = null)
	{
		if (cts != null && cts.Token.IsCancellationRequested)
		{
			return;
		}
		FrameActionTaskGroupData taskGroupData = GetOrCreateFrameActionTaskGroupData(emTaskGroup);
		int taskID = taskGroupData.PushTaskID(FrameActionTaskGroupData._GenID(), cts?.Token ?? CancellationToken.None);
		int _oneFrameLimit = int.MaxValue;
		if (Macro.OPEN_ENTITY_FRAMES_LOAD)
		{
			_oneFrameLimit = taskGroupData.oneFrameActionWeightLimit;
		}
		foreach (KeyValuePair<TKey, TValue> item in pathDic)
		{
			if (checkIsStored != null && checkIsStored(item.Key))
			{
				continue;
			}
			if (Macro.OPEN_ENTITY_FRAMES_LOAD)
			{
				if (taskGroupData.CurTask() != taskID)
				{
					await UniTask.WaitUntil(() => taskGroupData.CurTask() == taskID, PlayerLoopTiming.Update, cts?.Token ?? CancellationToken.None);
				}
				while (taskGroupData.curFrameActionWeight >= _oneFrameLimit)
				{
					await UniTask.Yield(PlayerLoopTiming.Update, cts?.Token ?? CancellationToken.None);
					taskGroupData.curFrameActionWeight = Mathf.Max(0, taskGroupData.curFrameActionWeight - _oneFrameLimit);
				}
				taskGroupData.curFrameActionWeight += weight;
			}
			onActionPair(item);
		}
		taskGroupData.RemoveTask(taskID);
	}
}
