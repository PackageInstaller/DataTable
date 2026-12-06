using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GF.DarKov.Guide;

public sealed class DarKovGuideAlbumTapRelay : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private Action GGCGEMPMHIH;

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (IKDKPBFGCLO.button == PointerEventData.InputButton.Left && !IKDKPBFGCLO.dragging)
		{
			GGCGEMPMHIH?.Invoke();
		}
	}

	public DarKovGuideAlbumTapRelay()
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

	private void OnDestroy()
	{
		GGCGEMPMHIH = null;
	}

	public void DNGOOEBKGBL(Action ILBIHJCJEJE)
	{
		GGCGEMPMHIH = ILBIHJCJEJE;
	}
}
