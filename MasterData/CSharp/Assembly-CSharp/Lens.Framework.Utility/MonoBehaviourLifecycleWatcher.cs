using System;
using System.Text;
using UnityEngine;

namespace Lens.Framework.Utility;

public class MonoBehaviourLifecycleWatcher : MonoBehaviour
{
	[SerializeField]
	private MonoBehaviour m_TargetBehaviour;

	[SerializeField]
	private string m_LogTag;

	[SerializeField]
	private bool m_PrintToConsole = true;

	[SerializeField]
	private bool m_LogFrameCallbacks;

	[SerializeField]
	private bool m_LogApplicationCallbacks = true;

	[SerializeField]
	private bool m_LogTransformCallbacks = true;

	[SerializeField]
	private bool m_UseWarningLog;

	private bool m_HasStarted;

	public MonoBehaviour targetBehaviour
	{
		get
		{
			if (!m_TargetBehaviour)
			{
				return this;
			}
			return m_TargetBehaviour;
		}
		set
		{
			m_TargetBehaviour = value;
		}
	}

	public bool printToConsole
	{
		get
		{
			return m_PrintToConsole;
		}
		set
		{
			m_PrintToConsole = value;
		}
	}

	public static event Action<MonoBehaviourLifecycleEventArgs> AnyLifecycleChanged;

	public event Action<MonoBehaviourLifecycleEventArgs> LifecycleChanged;

	public void AddListener(Action<MonoBehaviourLifecycleEventArgs> listener)
	{
		LifecycleChanged += listener;
	}

	public void RemoveListener(Action<MonoBehaviourLifecycleEventArgs> listener)
	{
		LifecycleChanged -= listener;
	}

	private void Reset()
	{
		m_TargetBehaviour = this;
		Dispatch(EMonoBehaviourLifecycleEvent.Reset);
	}

	private void Awake()
	{
		Dispatch(EMonoBehaviourLifecycleEvent.Awake);
	}

	private void OnEnable()
	{
		Dispatch(EMonoBehaviourLifecycleEvent.OnEnable);
	}

	private void Start()
	{
		m_HasStarted = true;
		Dispatch(EMonoBehaviourLifecycleEvent.Start);
	}

	private void FixedUpdate()
	{
		if (m_LogFrameCallbacks)
		{
			Dispatch(EMonoBehaviourLifecycleEvent.FixedUpdate);
		}
	}

	private void Update()
	{
		if (m_LogFrameCallbacks)
		{
			Dispatch(EMonoBehaviourLifecycleEvent.Update);
		}
	}

	private void LateUpdate()
	{
		if (m_LogFrameCallbacks)
		{
			Dispatch(EMonoBehaviourLifecycleEvent.LateUpdate);
		}
	}

	private void OnDisable()
	{
		Dispatch(EMonoBehaviourLifecycleEvent.OnDisable);
	}

	private void OnDestroy()
	{
		Dispatch(EMonoBehaviourLifecycleEvent.OnDestroy);
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (m_LogApplicationCallbacks)
		{
			Dispatch(EMonoBehaviourLifecycleEvent.OnApplicationFocus, "hasFocus=" + hasFocus);
		}
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (m_LogApplicationCallbacks)
		{
			Dispatch(EMonoBehaviourLifecycleEvent.OnApplicationPause, "pauseStatus=" + pauseStatus);
		}
	}

	private void OnApplicationQuit()
	{
		if (m_LogApplicationCallbacks)
		{
			Dispatch(EMonoBehaviourLifecycleEvent.OnApplicationQuit);
		}
	}

	private void OnTransformParentChanged()
	{
		if (m_LogTransformCallbacks)
		{
			string text = ((transform.parent == null) ? "null" : GetHierarchyPath(transform.parent));
			Dispatch(EMonoBehaviourLifecycleEvent.OnTransformParentChanged, "parent=" + text);
		}
	}

	private void OnTransformChildrenChanged()
	{
		if (m_LogTransformCallbacks)
		{
			Dispatch(EMonoBehaviourLifecycleEvent.OnTransformChildrenChanged, "childCount=" + transform.childCount);
		}
	}

	private void Dispatch(EMonoBehaviourLifecycleEvent eventType, string extraInfo = null)
	{
		MonoBehaviourLifecycleEventArgs e = new MonoBehaviourLifecycleEventArgs(this, targetBehaviour, eventType, m_HasStarted, GetHierarchyPath(transform), extraInfo);
		LifecycleChanged?.Invoke(e);
		AnyLifecycleChanged?.Invoke(e);
		if (m_PrintToConsole)
		{
			Print(e);
		}
	}

	private void Print(MonoBehaviourLifecycleEventArgs args)
	{
		string arg = (string.IsNullOrEmpty(m_LogTag) ? "MonoBehaviourLifecycleWatcher" : m_LogTag);
		string message = $"[{arg}] {args}";
		if (m_UseWarningLog)
		{
			Debug.LogWarning(message, this);
		}
		else
		{
			Debug.Log(message, this);
		}
	}

	private static string GetHierarchyPath(Transform target)
	{
		if (target == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder(target.name);
		Transform parent = target.parent;
		while (parent != null)
		{
			stringBuilder.Insert(0, parent.name + "/");
			parent = parent.parent;
		}
		return stringBuilder.ToString();
	}
}
