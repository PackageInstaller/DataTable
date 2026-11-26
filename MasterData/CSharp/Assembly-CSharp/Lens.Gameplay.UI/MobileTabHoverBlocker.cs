using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

internal class MobileTabHoverBlocker : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
	public Action onSuppressHover;

	private bool m_isPointerDown;

	private bool m_needsSuppressHover;

	public bool AllowLongPressHighlight { get; set; }

	private void LateUpdate()
	{
		if (m_needsSuppressHover && !m_isPointerDown && !AllowLongPressHighlight)
		{
			m_needsSuppressHover = false;
			onSuppressHover?.Invoke();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		m_needsSuppressHover = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		m_needsSuppressHover = true;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			m_isPointerDown = true;
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			m_isPointerDown = false;
			m_needsSuppressHover = true;
		}
	}
}
