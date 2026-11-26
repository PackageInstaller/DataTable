using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HoverComponent : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Transform backGround;

	public LButton.ButtonClickedEvent onClick = new LButton.ButtonClickedEvent();

	private bool m_hovered;

	private void Start()
	{
		UIManager.Hide(backGround, hide: true);
		m_hovered = false;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		UIManager.Hide(backGround, hide: false);
		m_hovered = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		UIManager.Hide(backGround, hide: true);
		m_hovered = false;
	}

	public bool Hovered()
	{
		return m_hovered;
	}
}
