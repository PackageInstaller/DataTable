using System;
using System.Collections;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Runtime.Extension;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

namespace Lens.Framework;

public class UpdateSource : SingletonMonoManager<UpdateSource>
{
	private struct UpdateAction : IDelegateAction, IEquatable<UpdateAction>
	{
		private Action m_action;

		private string m_remark;

		public Action Action => m_action;

		public string Remark => m_remark;

		public UpdateAction(Action act, string rmk)
		{
			m_action = act;
			m_remark = rmk;
		}

		public bool IsValid()
		{
			return Action != null;
		}

		public bool Equals(UpdateAction other)
		{
			return Action == other.Action;
		}
	}

	private static Coroutine _lateFixedUpdateCoroutine;

	private static IUpdateSourceManualUpdateBridge s_manualUpdateBridge;

	private static PlayerLoopSystem s_postLateUpdateRunner;

	private static bool s_postLateUpdateInjected;

	public static int UpdateCount = -1;

	private int m_UpdateIndex;

	private static float m_UpdatePercent = 1f;

	private DelegateList<UpdateAction> m_independentPreUpdateDelegates;

	private DelegateList<UpdateAction> m_independentUpdateDelegates;

	private DelegateList<UpdateAction> m_independentLateUpdateDelegates;

	private DelegateList<UpdateAction> m_updateDelegates;

	private DelegateList<UpdateAction> m_afterLastUpdateDelegates;

	private DelegateList<UpdateAction> m_fixedUpdateDelegates;

	private DelegateList<UpdateAction> m_lateUpdateDelegates;

	private DelegateList<UpdateAction> m_afterLateUpdateDelegates;

	public static MonoBehaviour mono => SingletonMonoManager<UpdateSource>.p_instance;

	public static int TotalUpdateCount => SingletonMonoManager<UpdateSource>.p_instance.m_updateDelegates?.Count ?? 0;

	public static float updatePercent
	{
		get
		{
			return m_UpdatePercent;
		}
		set
		{
			m_UpdatePercent = value;
			UpdateCount = Mathf.CeilToInt((float)TotalUpdateCount * m_UpdatePercent);
		}
	}

	private event Action m_lateFixedUpdateEventHandler;

	public static event Action lateFixedUpdateEventHandler
	{
		add
		{
			if (SingletonMonoManager<UpdateSource>.p_instance != null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_lateFixedUpdateEventHandler += value;
			}
		}
		remove
		{
			if (SingletonMonoManager<UpdateSource>.p_instance != null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_lateFixedUpdateEventHandler -= value;
			}
		}
	}

	public static void RegisterManualUpdateBridge(IUpdateSourceManualUpdateBridge bridge)
	{
		if (s_manualUpdateBridge != bridge)
		{
			s_manualUpdateBridge?.Dispose();
			s_manualUpdateBridge = bridge;
			if (SingletonMonoManager<UpdateSource>.p_instance != null)
			{
				s_manualUpdateBridge?.Initialize(SingletonMonoManager<UpdateSource>.p_instance);
			}
		}
	}

	public override void Initialize()
	{
		base.Initialize();
		m_UpdatePercent = 1f;
		s_manualUpdateBridge?.Initialize(this);
		EnsureAfterLateUpdateRunner();
	}

	private void OnDestroy()
	{
		s_manualUpdateBridge?.Dispose();
	}

	public void ForEachIndependentPreUpdateDelegate(Action<Action, string> visitor)
	{
		m_independentPreUpdateDelegates?.ForEach(visitor);
	}

	public void ForEachIndependentUpdateDelegate(Action<Action, string> visitor)
	{
		m_independentUpdateDelegates?.ForEach(visitor);
	}

	public void ForEachUpdateDelegate(Action<Action, string> visitor)
	{
		m_updateDelegates?.ForEach(visitor);
	}

	public void ForEachAfterLastUpdateDelegate(Action<Action, string> visitor)
	{
		m_afterLastUpdateDelegates?.ForEach(visitor);
	}

	public static void AddIndependentPreUpdate(Action action, string remark)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			if (SingletonMonoManager<UpdateSource>.p_instance.m_independentPreUpdateDelegates == null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_independentPreUpdateDelegates = DelegateList<UpdateAction>.CreateWithGlobalCache();
			}
			SingletonMonoManager<UpdateSource>.p_instance.m_independentPreUpdateDelegates.Add(new UpdateAction(action, remark));
			s_manualUpdateBridge?.RegisterIndependentPreUpdate(action, remark);
		}
		else
		{
			MJLog.LogError("UpdateSource is not initialized");
		}
	}

	public static void AddIndependentUpdate(Action action, string remark)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			if (SingletonMonoManager<UpdateSource>.p_instance.m_independentUpdateDelegates == null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_independentUpdateDelegates = DelegateList<UpdateAction>.CreateWithGlobalCache();
			}
			SingletonMonoManager<UpdateSource>.p_instance.m_independentUpdateDelegates.Add(new UpdateAction(action, remark));
			s_manualUpdateBridge?.RegisterIndependentUpdate(action, remark);
		}
		else
		{
			MJLog.LogError("UpdateSource is not initialized");
		}
	}

	public static void AddIndependentLateUpdate(Action onLateUpdate, string remark)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			if (SingletonMonoManager<UpdateSource>.p_instance.m_independentLateUpdateDelegates == null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_independentLateUpdateDelegates = DelegateList<UpdateAction>.CreateWithGlobalCache();
			}
			SingletonMonoManager<UpdateSource>.p_instance.m_independentLateUpdateDelegates.Add(new UpdateAction(onLateUpdate, remark));
		}
		else
		{
			MJLog.LogError("UpdateSource is not initialized");
		}
	}

	public static void RemoveIndependentLateUpdate(Action action)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.m_independentLateUpdateDelegates?.Remove(new UpdateAction(action, null));
		}
	}

	public static void RemovePreUpdateEventHandler(Action action)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.m_independentPreUpdateDelegates?.Remove(new UpdateAction(action, null));
		}
		s_manualUpdateBridge?.UnregisterIndependentPreUpdate(action);
	}

	public static void RemoveIndependentUpdate(Action action)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.m_independentUpdateDelegates?.Remove(new UpdateAction(action, null));
		}
		s_manualUpdateBridge?.UnregisterIndependentUpdate(action);
	}

	public static void AddUpdateEventHandler(Action action, string remark)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			if (SingletonMonoManager<UpdateSource>.p_instance.m_updateDelegates == null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_updateDelegates = DelegateList<UpdateAction>.CreateWithGlobalCache();
			}
			SingletonMonoManager<UpdateSource>.p_instance.m_updateDelegates.Add(new UpdateAction(action, remark));
			UpdateCount = Mathf.CeilToInt((float)TotalUpdateCount * m_UpdatePercent);
			s_manualUpdateBridge?.RegisterUpdate(action, remark);
		}
		else
		{
			MJLog.LogError("UpdateSource is not initialized");
		}
	}

	public static void RemoveUpdateEventHandler(Action action)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.m_updateDelegates?.Remove(new UpdateAction(action, null));
			UpdateCount = Mathf.CeilToInt((float)TotalUpdateCount * m_UpdatePercent);
		}
		s_manualUpdateBridge?.UnregisterUpdate(action);
	}

	public static void AddFixedUpdateEventHandler(Action action, string remark)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			if (SingletonMonoManager<UpdateSource>.p_instance.m_fixedUpdateDelegates == null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_fixedUpdateDelegates = DelegateList<UpdateAction>.CreateWithGlobalCache();
			}
			SingletonMonoManager<UpdateSource>.p_instance.m_fixedUpdateDelegates.Add(new UpdateAction(action, remark));
		}
		else
		{
			MJLog.LogError("UpdateSource is not initialized");
		}
	}

	public static void RemoveFixedUpdateEventHandler(Action action)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.m_fixedUpdateDelegates?.Remove(new UpdateAction(action, null));
		}
	}

	public static void AddLateUpdateEventHandler(Action action, string remark)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			if (SingletonMonoManager<UpdateSource>.p_instance.m_lateUpdateDelegates == null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_lateUpdateDelegates = DelegateList<UpdateAction>.CreateWithGlobalCache();
			}
			SingletonMonoManager<UpdateSource>.p_instance.m_lateUpdateDelegates.Add(new UpdateAction(action, remark));
		}
		else
		{
			MJLog.LogError("UpdateSource is not initialized");
		}
	}

	public static void RemoveLateUpdateEventHandler(Action action)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.m_lateUpdateDelegates?.Remove(new UpdateAction(action, null));
		}
	}

	public static void AddAfterLastUpdateEventHandler(Action action, string remark)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			if (SingletonMonoManager<UpdateSource>.p_instance.m_afterLastUpdateDelegates == null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_afterLastUpdateDelegates = DelegateList<UpdateAction>.CreateWithGlobalCache();
			}
			SingletonMonoManager<UpdateSource>.p_instance.m_afterLastUpdateDelegates.Add(new UpdateAction(action, remark));
			s_manualUpdateBridge?.RegisterAfterLastUpdate(action, remark);
		}
		else
		{
			MJLog.LogError("UpdateSource is not initialized");
		}
	}

	public static void RemoveAfterLastUpdateEventHandler(Action action)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.m_afterLastUpdateDelegates?.Remove(new UpdateAction(action, null));
		}
		s_manualUpdateBridge?.UnregisterAfterLastUpdate(action);
	}

	public static void AddAfterLateUpdateEventHandler(Action action, string remark)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			if (SingletonMonoManager<UpdateSource>.p_instance.m_afterLateUpdateDelegates == null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.m_afterLateUpdateDelegates = DelegateList<UpdateAction>.CreateWithGlobalCache();
			}
			SingletonMonoManager<UpdateSource>.p_instance.m_afterLateUpdateDelegates.Add(new UpdateAction(action, remark));
		}
		else
		{
			MJLog.LogError("UpdateSource is not initialized");
		}
	}

	public static void RemoveAfterLateUpdateEventHandler(Action action)
	{
		if (SingletonMonoManager<UpdateSource>.p_instance != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.m_afterLateUpdateDelegates?.Remove(new UpdateAction(action, null));
		}
	}

	private void Update()
	{
		if (s_manualUpdateBridge != null && s_manualUpdateBridge.IsEnabled)
		{
			s_manualUpdateBridge.Update();
			return;
		}
		if (m_independentPreUpdateDelegates != null)
		{
			m_independentPreUpdateDelegates.Invoke();
		}
		if (m_independentUpdateDelegates != null)
		{
			m_independentUpdateDelegates.Invoke();
		}
		if (m_updateDelegates != null && (s_manualUpdateBridge == null || !s_manualUpdateBridge.IsUpdateDelegatesRedirected))
		{
			m_updateDelegates.Invoke(m_UpdateIndex, UpdateCount);
			m_UpdateIndex += UpdateCount;
			if (m_UpdateIndex >= m_updateDelegates.Count)
			{
				m_UpdateIndex = 0;
			}
			if (m_afterLastUpdateDelegates != null)
			{
				m_afterLastUpdateDelegates.Invoke();
			}
		}
	}

	private void FixedUpdate()
	{
		m_fixedUpdateDelegates?.Invoke();
	}

	private void LateUpdate()
	{
		m_independentLateUpdateDelegates?.Invoke();
		if (m_lateUpdateDelegates != null)
		{
			m_lateUpdateDelegates.Invoke();
		}
	}

	private static void EnsureAfterLateUpdateRunner()
	{
		if (!s_postLateUpdateInjected)
		{
			s_postLateUpdateRunner = new PlayerLoopSystem
			{
				type = typeof(UpdateSource),
				updateDelegate = RunAfterLateUpdate
			};
			PlayerLoop.SetPlayerLoop(PlayerLoop.GetCurrentPlayerLoop().RemoveSystem(typeof(UpdateSource)).InsertSystem(typeof(PostLateUpdate), ref s_postLateUpdateRunner, insertAtFirst: true));
			s_postLateUpdateInjected = true;
		}
	}

	private static void RunAfterLateUpdate()
	{
		if (SingletonMonoManager<UpdateSource>.p_instance?.m_afterLateUpdateDelegates != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.m_afterLateUpdateDelegates.Invoke();
		}
	}

	public static void EnableLateFixedUpdate(bool enable)
	{
		if (enable)
		{
			if (_lateFixedUpdateCoroutine != null)
			{
				SingletonMonoManager<UpdateSource>.p_instance.StopCoroutine(_lateFixedUpdateCoroutine);
			}
			_lateFixedUpdateCoroutine = SingletonMonoManager<UpdateSource>.p_instance.StartCoroutine(SingletonMonoManager<UpdateSource>.p_instance.LateFixedUpdate());
		}
		else if (_lateFixedUpdateCoroutine != null)
		{
			SingletonMonoManager<UpdateSource>.p_instance.StopCoroutine(_lateFixedUpdateCoroutine);
		}
	}

	private IEnumerator LateFixedUpdate()
	{
		WaitForFixedUpdate waitTime = new WaitForFixedUpdate();
		while (true)
		{
			yield return waitTime;
			SingletonMonoManager<UpdateSource>.p_instance.m_lateFixedUpdateEventHandler?.Invoke();
		}
	}
}
