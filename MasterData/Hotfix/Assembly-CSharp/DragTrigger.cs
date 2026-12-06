using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragTrigger : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler
{
	public Action onPointerDown;

	public Action onPointerUp;

	public Action<Vector2> onDrag;

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		onPointerDown?.Invoke();
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		onPointerUp?.Invoke();
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		onDrag?.Invoke(IKDKPBFGCLO.position);
	}

	public DragTrigger()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
