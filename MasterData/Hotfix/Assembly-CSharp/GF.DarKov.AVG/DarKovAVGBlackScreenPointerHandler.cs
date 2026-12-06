using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GF.DarKov.AVG;

public sealed class DarKovAVGBlackScreenPointerHandler : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	internal Action<PointerEventData> GIGLNEJKIJI;

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO != null && !IKDKPBFGCLO.dragging)
		{
			GIGLNEJKIJI?.Invoke(IKDKPBFGCLO);
		}
	}

	public DarKovAVGBlackScreenPointerHandler()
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
