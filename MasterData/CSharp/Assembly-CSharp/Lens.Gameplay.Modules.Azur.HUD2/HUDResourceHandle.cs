using System;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public sealed class HUDResourceHandle
{
	[NonSerialized]
	private HUDResources m_Resources;

	[NonSerialized]
	private Transform m_Parent;

	[NonSerialized]
	internal InstantiateHandle m_Actual;

	[NonSerialized]
	internal GameObject m_PendingInstance;

	[NonSerialized]
	internal int m_ReadyFrame;

	[NonSerialized]
	private GameObject m_Instance;

	[field: SerializeField]
	public string Path { get; private set; }

	[field: SerializeField]
	public EHUDResourceHandleState State { get; private set; }

	public GameObject Instance => m_Instance;

	public bool IsDone => State != EHUDResourceHandleState.Loading;

	public bool IsValid
	{
		get
		{
			if (State == EHUDResourceHandleState.Succeed)
			{
				return m_Instance != null;
			}
			return false;
		}
	}

	private HUDResourceHandle()
	{
	}

	internal HUDResourceHandle(HUDResources _resources, string _path, Transform _parent)
	{
		m_Resources = _resources;
		m_Parent = _parent;
		Path = _path;
		State = EHUDResourceHandleState.Loading;
		m_ReadyFrame = Time.frameCount + 1;
	}

	public void Cancel()
	{
		m_Resources?.Cancel(this);
	}

	public void Release()
	{
		if (m_Resources != null)
		{
			m_Resources.Release(this);
		}
		else if (State != EHUDResourceHandleState.Released)
		{
			Finish(EHUDResourceHandleState.Released);
		}
	}

	internal void Complete(EHUDResourceHandleState _state, GameObject _instance = null)
	{
		State = _state;
		m_Instance = _instance;
		if (_state == EHUDResourceHandleState.Succeed && !(_instance == null))
		{
			if (_instance.activeSelf)
			{
				_instance.SetActive(value: false);
			}
			if (m_Parent != null && _instance.transform.parent != m_Parent)
			{
				_instance.transform.SetParent(m_Parent, worldPositionStays: false);
			}
		}
	}

	internal void Finish(EHUDResourceHandleState _state)
	{
		State = _state;
		m_Instance = null;
		m_Actual = null;
		m_PendingInstance = null;
		m_ReadyFrame = 0;
		m_Resources = null;
		m_Parent = null;
	}

	internal bool IsOwnedBy(HUDResources _resources)
	{
		return m_Resources == _resources;
	}
}
