using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public abstract class SingleCamera : ICamera
{
	protected GameObject m_root;

	public Camera m_MainCamera;

	protected CinemachineVirtualCamera m_virtualCamera;

	public GameObject Root => m_root;

	public Camera MainCamera
	{
		get
		{
			if (m_MainCamera == null)
			{
				m_MainCamera = Camera.main;
			}
			return m_MainCamera;
		}
	}

	protected SingleCamera(GameObject _1)
	{
		if (_1 != null)
		{
			m_root = _1;
			m_virtualCamera = m_root.GetComponentInChildren<CinemachineVirtualCamera>();
		}
		else
		{
			Debug.LogError("ErrorMsg: CinemachineVirtualCamera == null");
		}
	}

	public virtual void Initialize()
	{
	}

	public virtual void UnInitialize()
	{
		Disable();
	}

	public virtual void Tick(float _1)
	{
	}

	public virtual void Enable()
	{
		m_virtualCamera.gameObject.SetActiveSafely(_1: true);
	}

	public virtual void Disable()
	{
		m_virtualCamera.gameObject.SetActiveSafely(_1: false);
	}

	public virtual void Reset()
	{
	}

	public virtual void SetVirtualCameraFar(float _1)
	{
		if (m_virtualCamera != null)
		{
			m_virtualCamera.m_Lens.FarClipPlane = _1;
		}
	}
}
