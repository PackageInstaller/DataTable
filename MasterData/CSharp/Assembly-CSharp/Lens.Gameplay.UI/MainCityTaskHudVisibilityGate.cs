using UnityEngine;

namespace Lens.Gameplay.UI;

[DisallowMultipleComponent]
internal sealed class MainCityTaskHudVisibilityGate : MonoBehaviour
{
	private CanvasGroup m_canvasGroup;

	private bool m_hidden;

	public void SetHidden(bool hidden)
	{
		if (m_canvasGroup == null)
		{
			m_canvasGroup = gameObject.AddComponent<CanvasGroup>();
		}
		if (m_hidden != hidden)
		{
			m_hidden = hidden;
			m_canvasGroup.alpha = (hidden ? 0f : 1f);
			m_canvasGroup.interactable = !hidden;
			m_canvasGroup.blocksRaycasts = !hidden;
		}
	}
}
