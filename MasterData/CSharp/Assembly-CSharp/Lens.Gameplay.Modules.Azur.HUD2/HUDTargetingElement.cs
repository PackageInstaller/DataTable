using System;
using Lens.Framework;
using Lens.Framework.Extension;
using Runtime;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

[Serializable]
public class HUDTargetingElement : IClass
{
	[SerializeField]
	[Readonly]
	private HUDResourceHandle m_LoadHandle;

	[SerializeField]
	private HUDAnchorInfo m_AnchorInfo;

	[SerializeField]
	private Damper m_ScreenPosDamper;

	[SerializeField]
	[Readonly]
	private GameObject m_Instance;

	[SerializeField]
	[Readonly]
	private RectTransform m_RectTransform;

	[SerializeField]
	[Readonly]
	private CanvasGroup m_CanvasGroup;

	public Vector2 NormalizedPosition => m_ScreenPosDamper.value.xy;

	public bool IsLoadFailed
	{
		get
		{
			if (m_LoadHandle != null)
			{
				if (m_LoadHandle.IsDone)
				{
					if (!(m_Instance == null) && !(m_RectTransform == null))
					{
						return m_CanvasGroup == null;
					}
					return true;
				}
				return false;
			}
			return true;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void Initialize(HUDResourceHandle _loadHandle, HUDAnchorInfo _anchorInfo, Damper _damper = default(Damper))
	{
		m_LoadHandle = _loadHandle;
		m_AnchorInfo = _anchorInfo;
		m_ScreenPosDamper = _damper;
		m_Instance = null;
		m_RectTransform = null;
		m_CanvasGroup = null;
	}

	private void OnLoadCompleted()
	{
		if (m_LoadHandle.IsValid)
		{
			m_Instance = m_LoadHandle.Instance;
			m_Instance.name += " [HUDTarget]";
			m_RectTransform = m_Instance.GetComponent<RectTransform>();
			m_CanvasGroup = m_Instance.GetOrAddComponent<CanvasGroup>();
			if (m_RectTransform == null || m_CanvasGroup == null)
			{
				Debug.LogError("[HUDTargetingElement] Target prefab is missing required UI components. Path:" + m_LoadHandle.Path);
			}
		}
	}

	public void Tick(IHUDContainer _container, Camera _camera, float _deltaTime)
	{
		if (m_Instance == null)
		{
			if (m_LoadHandle == null || !m_LoadHandle.IsDone)
			{
				return;
			}
			OnLoadCompleted();
			if (m_Instance != null)
			{
				_deltaTime = -1f;
			}
		}
		if (m_Instance == null || m_RectTransform == null || m_CanvasGroup == null)
		{
			return;
		}
		float visibility = _container.GetVisibility();
		Transform transform = ((visibility <= 0f) ? null : _container.ResolveBone(m_AnchorInfo.boneName));
		if (transform == null)
		{
			m_CanvasGroup.alpha = 0f;
			m_Instance.SetActive(value: false);
			return;
		}
		Vector3 vector = _camera.WorldToViewportPoint(transform.position);
		Vector2 vector2 = new Vector2(vector.x, vector.y) + m_AnchorInfo.offset;
		if (_deltaTime < 0f)
		{
			m_ScreenPosDamper.Initialize(vector2);
		}
		else
		{
			m_ScreenPosDamper.Tick(_deltaTime, vector2);
		}
		RectTransform rectTransform = m_RectTransform;
		Vector2 anchorMin = (m_RectTransform.anchorMax = m_ScreenPosDamper.value.xy);
		rectTransform.anchorMin = anchorMin;
		m_RectTransform.anchoredPosition = Vector2.zero;
		m_CanvasGroup.alpha = visibility;
		m_Instance.SetActive(vector.z > 0f && visibility > 0f);
	}

	public void Recycle()
	{
		HUDResourceHandle loadHandle = m_LoadHandle;
		try
		{
			loadHandle?.Release();
		}
		catch (Exception exception)
		{
			Debug.LogError(string.Format("[{0}] Resource release failed. Element:{1}", "HUDTargetingElement", this));
			Debug.LogException(exception);
		}
		finally
		{
			OnReset();
		}
	}

	public void OnReset()
	{
		m_LoadHandle = null;
		m_Instance = null;
		m_CanvasGroup = null;
		m_AnchorInfo = default;
		m_RectTransform = null;
		m_ScreenPosDamper = default;
	}
}
