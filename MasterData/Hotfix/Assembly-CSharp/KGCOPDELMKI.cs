using UnityEngine;
using UnityEngine.UI;

internal sealed class KGCOPDELMKI
{
	private readonly ANLOOMJBKBI AJEIKDPGGEK;

	private readonly RectTransform JKGCGJEILDL;

	private readonly RectTransform FCCAIMEGIKH;

	private readonly RectTransform BHNGCBHLNAA;

	private readonly Camera EACOILHKGIO;

	private bool JHBJIGPEOPD;

	public float EAEOCKOMKAO
	{
		get
		{
			if (!(JKGCGJEILDL != null))
			{
				return 0f;
			}
			return JKGCGJEILDL.rect.width * 0.5f;
		}
	}

	public void BNMIMODLHDJ()
	{
		JHBJIGPEOPD = false;
		AJEIKDPGGEK.JELJKDNDLCI.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (AJEIKDPGGEK.ENOCCJNCOLM != null)
		{
			AJEIKDPGGEK.ENOCCJNCOLM.localPosition = Vector2.zero;
		}
	}

	public KGCOPDELMKI(ANLOOMJBKBI MPAEEPBKAFK)
	{
		AJEIKDPGGEK = MPAEEPBKAFK;
		JKGCGJEILDL = MPAEEPBKAFK.JELJKDNDLCI.transform as RectTransform;
		FCCAIMEGIKH = ((JKGCGJEILDL != null) ? (JKGCGJEILDL.parent as RectTransform) : null);
		BHNGCBHLNAA = MPAEEPBKAFK.DFCCINBCMGC.transform as RectTransform;
		Canvas canvas = ((JKGCGJEILDL != null) ? JKGCGJEILDL.GetComponentInParent<Canvas>() : null);
		EACOILHKGIO = ((canvas != null) ? canvas.worldCamera : null);
		if (JKGCGJEILDL != null)
		{
			Graphic[] componentsInChildren = JKGCGJEILDL.GetComponentsInChildren<Graphic>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].raycastTarget = false;
			}
		}
		BNMIMODLHDJ();
	}

	public bool DEFOCPCFFAA(Vector2 HOCCILHDMBC, out Vector2 MAFGBGEHLBJ)
	{
		MAFGBGEHLBJ = Vector2.zero;
		if (!JHBJIGPEOPD || JKGCGJEILDL == null || FCCAIMEGIKH == null || AJEIKDPGGEK.ENOCCJNCOLM == null)
		{
			return false;
		}
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(FCCAIMEGIKH, HOCCILHDMBC, EACOILHKGIO, out var localPoint))
		{
			return false;
		}
		Vector2 vector = localPoint - (Vector2)JKGCGJEILDL.localPosition;
		AJEIKDPGGEK.ENOCCJNCOLM.localPosition = Vector2.ClampMagnitude(vector, EAEOCKOMKAO);
		MAFGBGEHLBJ = ((EAEOCKOMKAO > 0f) ? (vector / EAEOCKOMKAO) : Vector2.zero);
		return true;
	}

	public void FJCKNDEFDKB(Vector2 HOCCILHDMBC)
	{
		if (!(JKGCGJEILDL == null) && !(FCCAIMEGIKH == null) && !(AJEIKDPGGEK.ENOCCJNCOLM == null) && RectTransformUtility.ScreenPointToLocalPointInRectangle(FCCAIMEGIKH, HOCCILHDMBC, EACOILHKGIO, out var localPoint))
		{
			JKGCGJEILDL.localPosition = localPoint;
			AJEIKDPGGEK.ENOCCJNCOLM.localPosition = Vector2.zero;
			AJEIKDPGGEK.JELJKDNDLCI.KJKHOEOBEPE(JLDANEKNAAH: true);
			JHBJIGPEOPD = true;
		}
	}

	public bool MCPILNLGLNG(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (HOCCILHDMBC.x < (float)Screen.width * 0.5f || HOCCILHDMBC.x > (float)Screen.width || HOCCILHDMBC.y < 0f || HOCCILHDMBC.y > (float)Screen.height)
		{
			return false;
		}
		if (BHNGCBHLNAA != null)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(BHNGCBHLNAA, HOCCILHDMBC, (PKONBMECNDM != null) ? PKONBMECNDM : EACOILHKGIO);
		}
		return false;
	}
}
