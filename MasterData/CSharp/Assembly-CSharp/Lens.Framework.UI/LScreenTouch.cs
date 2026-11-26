using System;
using Lens.Framework.UI.Events;
using UnityEngine;

namespace Lens.Framework.UI;

public class LScreenTouch : MonoBehaviour
{
	[Serializable]
	public class ScreenTouchEventInt : UnityEvent2<int>
	{
	}

	[Serializable]
	public class ScreenTouchEvent2 : UnityEvent2<int, Vector2>
	{
	}

	protected Vector2 m_touchPoint;

	protected int m_touchCount;

	[SerializeField]
	protected Canvas m_uiCanvas;

	[Tooltip("使用新版InputSystem？")]
	[SerializeField]
	protected bool m_useInputSystem;

	[SerializeField]
	protected ScreenTouchEventInt m_onTouchCount = new ScreenTouchEventInt();

	[SerializeField]
	protected ScreenTouchEvent2 m_onTouch = new ScreenTouchEvent2();

	public Vector2 TouchPoint => m_touchPoint;

	public int TouchCount => m_touchCount;

	public Canvas UICanvas
	{
		get
		{
			return m_uiCanvas;
		}
		set
		{
			m_uiCanvas = value;
		}
	}

	public bool UseInputSystem
	{
		get
		{
			return m_useInputSystem;
		}
		set
		{
			m_useInputSystem = value;
		}
	}

	public ScreenTouchEventInt onTouchCount
	{
		get
		{
			return m_onTouchCount;
		}
		set
		{
			m_onTouchCount = value;
		}
	}

	public ScreenTouchEvent2 onTouch
	{
		get
		{
			return m_onTouch;
		}
		set
		{
			m_onTouch = value;
		}
	}

	protected virtual void OnEnable()
	{
		if (m_useInputSystem)
		{
			RegisterToInputSystem();
		}
	}

	protected virtual void OnDisable()
	{
		if (m_useInputSystem)
		{
			UnregisterToInputSystem();
		}
	}

	protected virtual void Update()
	{
		if (!m_useInputSystem)
		{
			LegacyTouchCheck();
		}
	}

	protected virtual void RegisterToInputSystem()
	{
	}

	protected virtual void UnregisterToInputSystem()
	{
	}

	private void LegacyTouchCheck()
	{
		if (Application.isMobilePlatform)
		{
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (touch.phase == TouchPhase.Began)
				{
					if ((bool)m_uiCanvas)
					{
						RectTransformUtility.ScreenPointToLocalPointInRectangle(m_uiCanvas.transform as RectTransform, touch.position, m_uiCanvas.worldCamera, out m_touchPoint);
					}
					m_touchCount++;
					OnTouch();
				}
			}
		}
		else if (Input.GetMouseButtonDown(0))
		{
			if ((bool)m_uiCanvas)
			{
				RectTransformUtility.ScreenPointToLocalPointInRectangle(m_uiCanvas.transform as RectTransform, Input.mousePosition, m_uiCanvas.worldCamera, out m_touchPoint);
			}
			m_touchCount++;
			OnTouch();
		}
	}

	protected virtual void OnTouch()
	{
		m_onTouch.Invoke(m_touchCount, m_touchPoint);
		m_onTouchCount.Invoke(m_touchCount);
	}

	public void ResetTouchCount()
	{
		m_touchCount = 0;
	}

	private void OnDestroy()
	{
		m_onTouch?.RemoveAllListeners();
		m_onTouchCount?.RemoveAllListeners();
	}
}
