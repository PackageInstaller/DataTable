using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GF.DarKov;

internal sealed class BagDragScrollHandler : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	public Action<PointerEventData> ScrollRequested;

	public void OnScroll(PointerEventData IKDKPBFGCLO)
	{
		ScrollRequested?.Invoke(IKDKPBFGCLO);
	}

	public BagDragScrollHandler()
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
