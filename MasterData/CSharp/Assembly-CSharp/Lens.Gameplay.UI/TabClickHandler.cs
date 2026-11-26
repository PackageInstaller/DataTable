using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

internal class TabClickHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public Action onClick;

	public void OnPointerClick(PointerEventData eventData)
	{
		onClick?.Invoke();
	}
}
