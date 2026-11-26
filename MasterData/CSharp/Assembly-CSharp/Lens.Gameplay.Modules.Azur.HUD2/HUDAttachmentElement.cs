using System;
using Lens.Framework;
using Runtime;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public sealed class HUDAttachmentElement : IClass
{
	[SerializeField]
	[Readonly]
	private HUDResourceHandle m_LoadHandle;

	[SerializeField]
	[Readonly]
	private Damper m_LayoutDamper;

	[SerializeField]
	[Readonly]
	private bool m_LayoutInitialized;

	[NonSerialized]
	private Action m_OnLoadedAction;

	public string Path => m_LoadHandle?.Path;

	internal bool IsLoadFailed
	{
		get
		{
			HUDResourceHandle loadHandle = m_LoadHandle;
			if (loadHandle == null)
			{
				return false;
			}
			return loadHandle.State == EHUDResourceHandleState.Failed;
		}
	}

	[field: SerializeField]
	[field: Readonly]
	public GameObject m_Instance { get; private set; }

	[field: SerializeField]
	[field: Readonly]
	public RectTransform m_RectTransform { get; private set; }

	[field: SerializeReference]
	[field: Readonly]
	public IHUDAttachmentControl m_Control { get; private set; }

	[field: SerializeField]
	[field: Readonly]
	public bool m_RecycleRequested { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Initialize(HUDResourceHandle _loadHandle, IHUDAttachmentControl _control = null)
	{
		m_LoadHandle = _loadHandle;
		m_Control = _control ?? ClassManager.Get<EmptyControl>();
		m_Control.m_Element = this;
		m_Instance = null;
		m_RectTransform = null;
		m_OnLoadedAction = null;
		m_RecycleRequested = false;
		ResetLayout();
	}

	internal void SetOnLoadedAction(Action _onLoadedAction)
	{
		if (_onLoadedAction != null && !m_RecycleRequested)
		{
			m_OnLoadedAction = _onLoadedAction;
			if (m_Instance != null)
			{
				InvokeOnLoadedAction();
			}
		}
	}

	private void InvokeOnLoadedAction()
	{
		Action onLoadedAction = m_OnLoadedAction;
		m_OnLoadedAction = null;
		try
		{
			onLoadedAction?.Invoke();
		}
		catch (Exception exception)
		{
			Debug.LogError(string.Format("[{0}] Control configure failed. Element:{1}", "HUDAttachmentElement", this));
			Debug.LogException(exception);
			RequestRecycle();
		}
	}

	private void OnLoadCompleted()
	{
		if (!m_LoadHandle.IsValid)
		{
			RequestRecycle();
			return;
		}
		m_Instance = m_LoadHandle.Instance;
		m_RectTransform = m_Instance.transform as RectTransform;
		if (m_RectTransform != null)
		{
			m_RectTransform.pivot = new Vector2(0.5f, 0f);
		}
		try
		{
			m_Control.OnAttach();
			if (!m_RecycleRequested)
			{
				InvokeOnLoadedAction();
			}
		}
		catch (Exception exception)
		{
			Debug.LogError(string.Format("[{0}] Control attach failed. Element:{1}", "HUDAttachmentElement", this));
			Debug.LogException(exception);
			RequestRecycle();
		}
	}

	public void Tick(float _deltaTime)
	{
		if (m_RecycleRequested)
		{
			return;
		}
		if (m_Instance == null)
		{
			if (!m_LoadHandle.IsDone)
			{
				return;
			}
			OnLoadCompleted();
		}
		if (!m_RecycleRequested && _deltaTime >= 0f)
		{
			m_Control?.Tick(_deltaTime);
		}
	}

	public void Recycle()
	{
		IHUDAttachmentControl control = m_Control;
		HUDResourceHandle loadHandle = m_LoadHandle;
		if (m_Instance != null && control != null)
		{
			try
			{
				control.OnDetach();
			}
			catch (Exception exception)
			{
				Debug.LogError(string.Format("[{0}] Control detach failed. Element:{1}", "HUDAttachmentElement", this));
				Debug.LogException(exception);
			}
		}
		if (control != null)
		{
			control.m_Element = null;
			try
			{
				ClassManager.Free(control);
			}
			catch (Exception exception2)
			{
				Debug.LogError(string.Format("[{0}] Control pool recycle failed. Element:{1}", "HUDAttachmentElement", this));
				Debug.LogException(exception2);
			}
		}
		try
		{
			loadHandle?.Release();
		}
		catch (Exception exception3)
		{
			Debug.LogError(string.Format("[{0}] Resource release failed. Element:{1}", "HUDAttachmentElement", this));
			Debug.LogException(exception3);
		}
		OnReset();
	}

	public void OnReset()
	{
		m_LoadHandle = null;
		m_OnLoadedAction = null;
		m_Control = null;
		m_Instance = null;
		m_RectTransform = null;
		m_RecycleRequested = false;
		ResetLayout();
	}

	[InspectorButton(false, "")]
	public void RequestRecycle()
	{
		m_RecycleRequested = true;
	}

	public bool TryGetLayoutHeight(out float _height)
	{
		_height = 0f;
		RectTransform rectTransform = m_RectTransform;
		if (rectTransform == null)
		{
			return false;
		}
		_height = Mathf.Abs(rectTransform.rect.height * rectTransform.lossyScale.y);
		return true;
	}

	public bool IsVisible()
	{
		if (m_Control != null)
		{
			return m_Control.IsVisible();
		}
		return true;
	}

	public bool IgnoreLayout(out HUDAnchorInfo _anchorData)
	{
		if (m_Control != null)
		{
			return m_Control.IgnoreLayout(out _anchorData);
		}
		_anchorData = default;
		return false;
	}

	public Vector3 TickLayoutOffset(Vector3 _targetOffset, float _deltaTime)
	{
		if (!m_LayoutInitialized || _deltaTime < 0f)
		{
			m_LayoutDamper = Damper.kDefault;
			m_LayoutDamper.Initialize(_targetOffset);
			m_LayoutInitialized = true;
			return m_LayoutDamper.value.xyz;
		}
		return m_LayoutDamper.Tick(_deltaTime, _targetOffset);
	}

	public void ResetLayout()
	{
		m_LayoutDamper = default;
		m_LayoutInitialized = false;
	}

	public override string ToString()
	{
		return Path + "|" + (m_Control?.GetType().Name ?? "null");
	}
}
