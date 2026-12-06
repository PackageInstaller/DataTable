using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UILookPad : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IDragHandler, IPointerUpHandler
{
	private Image JEKEBALMFGM;

	private Vector2 NKEGHGCDDLM;

	public void LPGHBBNLIFA(Image JDCOHPIGGPM)
	{
		JEKEBALMFGM = JDCOHPIGGPM;
	}

	private void FPJAMOLLBHO(bool BMOHPPJLGFH)
	{
		if (JEKEBALMFGM != null)
		{
			JEKEBALMFGM.color = (BMOHPPJLGFH ? new Color(1.45f, 1.55f, 1.7f, 1f) : Color.white);
		}
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		NKEGHGCDDLM = Vector2.zero;
		FPJAMOLLBHO(BMOHPPJLGFH: true);
	}

	public UILookPad()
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

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		NKEGHGCDDLM += IKDKPBFGCLO.delta;
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		FPJAMOLLBHO(BMOHPPJLGFH: false);
	}

	public Vector2 ICJBOFLFMGL()
	{
		Vector2 nKEGHGCDDLM = NKEGHGCDDLM;
		NKEGHGCDDLM = Vector2.zero;
		return nKEGHGCDDLM;
	}

	private void OnDisable()
	{
		NKEGHGCDDLM = Vector2.zero;
	}
}
