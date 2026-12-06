using UnityEngine;
using XLua.LuaUiBind;

public class FJAALFFDGDJ : AKKFPAFPIJA
{
	private ScrollListChild ABCOINPHDLK;

	private RectTransform JKGCGJEILDL;

	private Canvas NCJNIAKGDKG;

	public Vector3 MNMEJDLPJMH(Vector3 NMKNAJPAIIM)
	{
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		if (camera != null && JKGCGJEILDL != null)
		{
			Vector2 screenPoint = camera.WorldToScreenPoint(NMKNAJPAIIM);
			Camera cam = ((NCJNIAKGDKG != null) ? NCJNIAKGDKG.worldCamera : null);
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(JKGCGJEILDL, screenPoint, cam, out var worldPoint))
			{
				return worldPoint;
			}
		}
		return Vector3.zero;
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_Endurance", out ABCOINPHDLK);
		JKGCGJEILDL = ABCOINPHDLK.GetComponent<RectTransform>();
		NCJNIAKGDKG = ((JKGCGJEILDL != null) ? JKGCGJEILDL.GetComponentInParent<Canvas>() : null);
	}

	public BOLMJFHCPGC JLCNLOIIGCH()
	{
		return new BOLMJFHCPGC(ABCOINPHDLK.JBJILGPFMHJ());
	}

	public unsafe FJAALFFDGDJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		*(_003F*)(nint)/*Error near IL_0004: Stack underflow*/ = /*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
