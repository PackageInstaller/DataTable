using UnityEngine;
using UnityEngine.EventSystems;

namespace GF.DarKov.Guide;

public sealed class DarKovGuideClickCatcher : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	private DarKovGuideCanvas DNCPDCJEAIG;

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left && DNCPDCJEAIG != null)
		{
			DNCPDCJEAIG.MBFNDPEFDLD();
		}
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		KEDKDBNFCJF(CCFPEKLEMFO.Down, IKDKPBFGCLO);
	}

	public void OnPointerUp(PointerEventData IKDKPBFGCLO)
	{
		KEDKDBNFCJF(CCFPEKLEMFO.Up, IKDKPBFGCLO);
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		KEDKDBNFCJF(CCFPEKLEMFO.EndDrag, IKDKPBFGCLO);
	}

	public void DNGOOEBKGBL(DarKovGuideCanvas AGFOOEIJDHF)
	{
		DNCPDCJEAIG = AGFOOEIJDHF;
	}

	private void KEDKDBNFCJF(CCFPEKLEMFO GEGHENLENEF, PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left && DNCPDCJEAIG != null)
		{
			DNCPDCJEAIG.JABDDOIKCMA(GEGHENLENEF, IKDKPBFGCLO);
		}
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		KEDKDBNFCJF(CCFPEKLEMFO.BeginDrag, IKDKPBFGCLO);
	}

	public DarKovGuideClickCatcher()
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
		KEDKDBNFCJF(CCFPEKLEMFO.Drag, IKDKPBFGCLO);
	}
}
