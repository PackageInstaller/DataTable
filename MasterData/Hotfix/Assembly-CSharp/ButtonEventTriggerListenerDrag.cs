using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonEventTriggerListenerDrag : ButtonEventTriggerListener, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	public delegate void JIAMBAPPEPB(GameObject PJIBLJBPEAO);

	public JIAMBAPPEPB onBeginDrag;

	public JIAMBAPPEPB onEndDrag;

	public JIAMBAPPEPB onDrag;

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (onBeginDrag != null)
		{
			onBeginDrag(gameObject);
		}
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (onEndDrag != null)
		{
			onEndDrag(gameObject);
		}
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (onDrag != null)
		{
			onDrag(gameObject);
		}
	}

	public new static ButtonEventTriggerListenerDrag GMBACJEEACH(GameObject PJIBLJBPEAO, uint FIKGBNBAOAI = 0u)
	{
		ButtonEventTriggerListenerDrag buttonEventTriggerListenerDrag = PJIBLJBPEAO.GetComponent<ButtonEventTriggerListenerDrag>();
		if (buttonEventTriggerListenerDrag == null)
		{
			buttonEventTriggerListenerDrag = PJIBLJBPEAO.AddComponent<ButtonEventTriggerListenerDrag>();
		}
		if (!buttonEventTriggerListenerDrag.FMOEFMFJOOK)
		{
			buttonEventTriggerListenerDrag.BKLNOBHICGJ();
		}
		buttonEventTriggerListenerDrag.BBEMADFJCNO = FIKGBNBAOAI;
		return buttonEventTriggerListenerDrag;
	}
}
