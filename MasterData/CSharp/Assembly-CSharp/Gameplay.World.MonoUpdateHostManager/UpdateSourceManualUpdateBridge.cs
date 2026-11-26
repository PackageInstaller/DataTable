using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.World.MonoUpdateHostManager;

public sealed class UpdateSourceManualUpdateBridge : IUpdateSourceManualUpdateBridge
{
	private sealed class ActionManualUpdateTarget : IManualUpdate
	{
		private readonly Action m_action;

		private readonly string m_className;

		private readonly int m_classNameHash;

		public string ClassName => m_className;

		public int ClassNameHash => m_classNameHash;

		public bool IsUpdateOnce => false;

		public bool ForceUpdateEveryFrame => true;

		public bool IsNeedUpdate { get; set; }

		public int CheckDirtyInterval => 1;

		public int UpdateInterval => 1;

		public int ManagedIndex { get; set; } = -1;

		public ActionManualUpdateTarget(Action action, string remark)
		{
			m_action = action;
			m_className = (string.IsNullOrEmpty(remark) ? "UpdateSource.Unknown" : remark);
			m_classNameHash = m_className.GetHashCode();
			IsNeedUpdate = true;
		}

		public bool CheckDirty()
		{
			return true;
		}

		public void ManualUpdate()
		{
			m_action?.Invoke();
		}
	}

	private static UpdateSourceManualUpdateBridge s_instance;

	private UpdateSource m_owner;

	private ManualUpdateHost m_independentPreUpdateHost;

	private ManualUpdateHost m_independentUpdateHost;

	private ManualUpdateHost m_updateHost;

	private ManualUpdateHost m_afterLastUpdateHost;

	private Dictionary<Action, ActionManualUpdateTarget> m_preUpdateTargets;

	private Dictionary<Action, ActionManualUpdateTarget> m_independentUpdateTargets;

	private Dictionary<Action, ActionManualUpdateTarget> m_updateTargets;

	private Dictionary<Action, ActionManualUpdateTarget> m_afterLastUpdateTargets;

	private Dictionary<Action, Action> m_logicCtrlWrappedUpdateActions;

	private Dictionary<Action, Action> m_logicCtrlWrappedAfterUpdateActions;

	public static UpdateSourceManualUpdateBridge Instance => s_instance;

	public bool IsEnabled
	{
		get
		{
			if (Macro.isUpdateSourceManualUpdate)
			{
				return Macro._OPEN_MANUALUPDATE;
			}
			return false;
		}
	}

	public bool IsUpdateDelegatesRedirected
	{
		get
		{
			if (Macro.isUpdateSourceToLogicUpdateCtrl)
			{
				return LogicUpdateCtrl.IsCreated;
			}
			return false;
		}
	}

	private bool IsOwnerActive
	{
		get
		{
			if (m_owner != null)
			{
				return m_owner.isActiveAndEnabled;
			}
			return false;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
		UpdateSource.RegisterManualUpdateBridge(s_instance = new UpdateSourceManualUpdateBridge());
	}

	public void Initialize(UpdateSource owner)
	{
		if ((object)m_owner != owner || m_independentPreUpdateHost == null)
		{
			Dispose();
			m_owner = owner;
			if (!(m_owner == null))
			{
				m_independentPreUpdateHost = CreateHost("UpdateSource_PreUpdateHost");
				m_independentUpdateHost = CreateHost("UpdateSource_IndependentUpdateHost");
				m_updateHost = CreateHost("UpdateSource_UpdateHost");
				m_afterLastUpdateHost = CreateHost("UpdateSource_AfterLastUpdateHost");
				m_preUpdateTargets = new Dictionary<Action, ActionManualUpdateTarget>(8);
				m_independentUpdateTargets = new Dictionary<Action, ActionManualUpdateTarget>(16);
				m_updateTargets = new Dictionary<Action, ActionManualUpdateTarget>(32);
				m_afterLastUpdateTargets = new Dictionary<Action, ActionManualUpdateTarget>(4);
				m_owner.ForEachIndependentPreUpdateDelegate(RegisterIndependentPreUpdate);
				m_owner.ForEachIndependentUpdateDelegate(RegisterIndependentUpdate);
				m_owner.ForEachUpdateDelegate(RegisterUpdate);
				m_owner.ForEachAfterLastUpdateDelegate(RegisterAfterLastUpdate);
			}
		}
	}

	public void RegisterAllToLogicUpdateCtrl()
	{
		if (LogicUpdateCtrl.IsCreated && !(m_owner == null))
		{
			if (m_logicCtrlWrappedUpdateActions == null)
			{
				m_logicCtrlWrappedUpdateActions = new Dictionary<Action, Action>(32);
			}
			if (m_logicCtrlWrappedAfterUpdateActions == null)
			{
				m_logicCtrlWrappedAfterUpdateActions = new Dictionary<Action, Action>(4);
			}
			m_owner.ForEachUpdateDelegate((Action action, string remark) =>
			{
				RegisterToLogicUpdateCtrl(action, remark);
			});
			m_owner.ForEachAfterLastUpdateDelegate((Action action, string remark) =>
			{
				RegisterAfterLastToLogicUpdateCtrl(action, remark);
			});
		}
	}

	private void RegisterToLogicUpdateCtrl(Action action, string remark)
	{
		if (!LogicUpdateCtrl.IsCreated || action == null)
		{
			return;
		}
		if (m_logicCtrlWrappedUpdateActions == null)
		{
			m_logicCtrlWrappedUpdateActions = new Dictionary<Action, Action>(32);
		}
		if (m_logicCtrlWrappedUpdateActions.ContainsKey(action))
		{
			return;
		}
		Action action2 = () =>
		{
			if (Macro.isUpdateSourceToLogicUpdateCtrl)
			{
				action();
			}
		};
		m_logicCtrlWrappedUpdateActions.set_Item(action, action2);
		LogicUpdateCtrl.Instance.AddLogicUpdateAction(action2, remark);
	}

	private void UnregisterFromLogicUpdateCtrl(Action action)
	{
		if (m_logicCtrlWrappedUpdateActions != null && action != null && m_logicCtrlWrappedUpdateActions.TryGetValue(action, out var value))
		{
			m_logicCtrlWrappedUpdateActions.Remove(action);
			if (LogicUpdateCtrl.IsCreated)
			{
				LogicUpdateCtrl.Instance.RemoveLogicUpdateAction(value);
			}
		}
	}

	private void RegisterAfterLastToLogicUpdateCtrl(Action action, string remark)
	{
		if (!LogicUpdateCtrl.IsCreated || action == null)
		{
			return;
		}
		if (m_logicCtrlWrappedAfterUpdateActions == null)
		{
			m_logicCtrlWrappedAfterUpdateActions = new Dictionary<Action, Action>(4);
		}
		if (m_logicCtrlWrappedAfterUpdateActions.ContainsKey(action))
		{
			return;
		}
		Action action2 = () =>
		{
			if (Macro.isUpdateSourceToLogicUpdateCtrl)
			{
				action();
			}
		};
		m_logicCtrlWrappedAfterUpdateActions.set_Item(action, action2);
		LogicUpdateCtrl.Instance.AddAfterLogicUpdate(action2, remark);
	}

	private void UnregisterAfterLastFromLogicUpdateCtrl(Action action)
	{
		if (m_logicCtrlWrappedAfterUpdateActions != null && action != null && m_logicCtrlWrappedAfterUpdateActions.TryGetValue(action, out var value))
		{
			m_logicCtrlWrappedAfterUpdateActions.Remove(action);
			if (LogicUpdateCtrl.IsCreated)
			{
				LogicUpdateCtrl.Instance.RemoveAfterLogicUpdate(value);
			}
		}
	}

	public void Update()
	{
		if (!(m_owner == null))
		{
			m_independentPreUpdateHost?.Update();
			m_independentUpdateHost?.Update();
			if (!IsUpdateDelegatesRedirected)
			{
				m_updateHost?.Update();
				m_afterLastUpdateHost?.Update();
			}
		}
	}

	public void RegisterIndependentPreUpdate(Action action, string remark)
	{
		RegisterTarget(m_independentPreUpdateHost, m_preUpdateTargets, action, remark);
	}

	public void UnregisterIndependentPreUpdate(Action action)
	{
		UnregisterTarget(m_independentPreUpdateHost, m_preUpdateTargets, action);
	}

	public void RegisterIndependentUpdate(Action action, string remark)
	{
		RegisterTarget(m_independentUpdateHost, m_independentUpdateTargets, action, remark);
	}

	public void UnregisterIndependentUpdate(Action action)
	{
		UnregisterTarget(m_independentUpdateHost, m_independentUpdateTargets, action);
	}

	public void RegisterUpdate(Action action, string remark)
	{
		RegisterTarget(m_updateHost, m_updateTargets, action, remark);
		RegisterToLogicUpdateCtrl(action, remark);
	}

	public void UnregisterUpdate(Action action)
	{
		UnregisterTarget(m_updateHost, m_updateTargets, action);
		UnregisterFromLogicUpdateCtrl(action);
	}

	public void RegisterAfterLastUpdate(Action action, string remark)
	{
		RegisterTarget(m_afterLastUpdateHost, m_afterLastUpdateTargets, action, remark);
		RegisterAfterLastToLogicUpdateCtrl(action, remark);
	}

	public void UnregisterAfterLastUpdate(Action action)
	{
		UnregisterTarget(m_afterLastUpdateHost, m_afterLastUpdateTargets, action);
		UnregisterAfterLastFromLogicUpdateCtrl(action);
	}

	public void Dispose()
	{
		if (LogicUpdateCtrl.IsCreated)
		{
			LogicUpdateCtrl instance = LogicUpdateCtrl.Instance;
			if (m_logicCtrlWrappedUpdateActions != null)
			{
				foreach (Action value in m_logicCtrlWrappedUpdateActions.Values)
				{
					instance.RemoveLogicUpdateAction(value);
				}
			}
			if (m_logicCtrlWrappedAfterUpdateActions != null)
			{
				foreach (Action value2 in m_logicCtrlWrappedAfterUpdateActions.Values)
				{
					instance.RemoveAfterLogicUpdate(value2);
				}
			}
		}
		m_logicCtrlWrappedUpdateActions?.Clear();
		m_logicCtrlWrappedAfterUpdateActions?.Clear();
		m_logicCtrlWrappedUpdateActions = null;
		m_logicCtrlWrappedAfterUpdateActions = null;
		ReleaseHost(ref m_independentPreUpdateHost);
		ReleaseHost(ref m_independentUpdateHost);
		ReleaseHost(ref m_updateHost);
		ReleaseHost(ref m_afterLastUpdateHost);
		m_preUpdateTargets?.Clear();
		m_independentUpdateTargets?.Clear();
		m_updateTargets?.Clear();
		m_afterLastUpdateTargets?.Clear();
		m_preUpdateTargets = null;
		m_independentUpdateTargets = null;
		m_updateTargets = null;
		m_afterLastUpdateTargets = null;
		m_owner = null;
	}

	private static ManualUpdateHost CreateHost(string name)
	{
		ManualUpdateHost manualUpdateHost = ClassManager.Get<ManualUpdateHost>();
		manualUpdateHost.Name = name;
		manualUpdateHost.Initialize(32);
		return manualUpdateHost;
	}

	private static void ReleaseHost(ref ManualUpdateHost host)
	{
		if (host != null)
		{
			ClassManager.Free(host);
			host = null;
		}
	}

	private static void RegisterTarget(ManualUpdateHost host, Dictionary<Action, ActionManualUpdateTarget> dict, Action action, string remark)
	{
		if (host != null && dict != null && action != null && !dict.ContainsKey(action))
		{
			ActionManualUpdateTarget actionManualUpdateTarget = new ActionManualUpdateTarget(action, remark);
			dict.set_Item(action, actionManualUpdateTarget);
			host.RegisterManualUpdate(actionManualUpdateTarget);
		}
	}

	private static void UnregisterTarget(ManualUpdateHost host, Dictionary<Action, ActionManualUpdateTarget> dict, Action action)
	{
		if (host != null && dict != null && action != null && dict.TryGetValue(action, out var value))
		{
			if (value.ManagedIndex != -1)
			{
				host.UnregisterManualUpdate(value.ManagedIndex);
			}
			dict.Remove(action);
		}
	}
}
