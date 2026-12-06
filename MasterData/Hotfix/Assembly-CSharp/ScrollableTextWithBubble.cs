using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollableTextWithBubble : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
	private ScrollRect MGNMELGJAHL;

	private bool GJNDCOKIPLN;

	private void Start()
	{
		MGNMELGJAHL = GetComponentInParent<ScrollRect>();
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		GJNDCOKIPLN = true;
		if (MGNMELGJAHL != null)
		{
			MGNMELGJAHL.OnBeginDrag(IKDKPBFGCLO);
		}
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (GJNDCOKIPLN && MGNMELGJAHL != null)
		{
			MGNMELGJAHL.OnDrag(IKDKPBFGCLO);
		}
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (GJNDCOKIPLN && MGNMELGJAHL != null)
		{
			MGNMELGJAHL.OnEndDrag(IKDKPBFGCLO);
			GJNDCOKIPLN = false;
		}
	}

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (!GJNDCOKIPLN)
		{
			ExecuteEvents.ExecuteHierarchy(transform.parent.gameObject, IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
		}
	}

	public ScrollableTextWithBubble()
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
