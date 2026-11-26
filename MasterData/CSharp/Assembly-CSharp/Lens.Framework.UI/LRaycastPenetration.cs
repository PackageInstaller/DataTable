using System;
using Lens.Framework.Extension;
using Lens.Framework.UI.Events;
using UnityEngine;

namespace Lens.Framework.UI;

public class LRaycastPenetration : MonoBehaviour, ICanvasRaycastFilter
{
	[Serializable]
	public class ButtonDownEvent : UnityEvent2
	{
	}

	public RectTransform filtration;

	[SerializeField]
	private ButtonDownEvent m_OnDown = new ButtonDownEvent();

	public bool isOtherAreaResist = true;

	private bool m_IsDown;

	public ButtonDownEvent onDown
	{
		get
		{
			return m_OnDown;
		}
		set
		{
			m_OnDown = value;
		}
	}

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		if (Input.GetMouseButtonDown(0))
		{
			if (!filtration.IsNull() && RectTransformUtility.RectangleContainsScreenPoint(filtration, sp, eventCamera))
			{
				return false;
			}
			m_IsDown = true;
		}
		if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
		{
			if (!filtration.IsNull() && RectTransformUtility.RectangleContainsScreenPoint(filtration, sp, eventCamera))
			{
				return false;
			}
			m_IsDown = true;
		}
		return isOtherAreaResist;
	}

	public void FixedUpdate()
	{
		if (m_IsDown)
		{
			m_OnDown.Invoke();
			m_IsDown = false;
		}
	}

	public void OnDestroy()
	{
		m_OnDown?.RemoveAllListeners();
	}
}
