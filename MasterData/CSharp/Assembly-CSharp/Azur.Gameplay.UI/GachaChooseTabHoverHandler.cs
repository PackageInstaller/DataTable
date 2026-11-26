using System;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Azur.Gameplay.UI;

internal sealed class GachaChooseTabHoverHandler : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	private Action m_onHover;

	private Action m_onHoverExit;

	public void SetHoverActions(Action onHover, Action onHoverExit)
	{
		m_onHover = onHover;
		m_onHoverExit = onHoverExit;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_onHover?.Invoke();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_onHoverExit?.Invoke();
		}
	}
}
