using Lens.Framework.UI;
using Lens.Framework.UI.Events;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
[AddComponentMenu("LUI/LDropZone", 36)]
public class LDropZone : LImage, IDropHandler, IEventSystemHandler
{
	public class ButtonDropEvent : UnityEvent2<int>
	{
	}

	private ButtonDropEvent m_OnDrop = new ButtonDropEvent();

	public ButtonDropEvent onDrop
	{
		get
		{
			return m_OnDrop;
		}
		set
		{
			m_OnDrop = value;
		}
	}

	public void OnDrop(PointerEventData eventData)
	{
		GameObject pointerDrag = eventData.pointerDrag;
		ILDropZoneItem obj = (pointerDrag ? pointerDrag.GetComponent<ILDropZoneItem>() : null);
		m_OnDrop.Invoke(obj?.DropIndex ?? 0);
	}

	protected override void OnDestroy()
	{
		m_OnDrop?.RemoveAllListeners();
		base.OnDestroy();
	}
}
