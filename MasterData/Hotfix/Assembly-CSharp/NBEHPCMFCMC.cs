using UnityEngine;
using XLua.LuaUiBind;

public class NBEHPCMFCMC : AKKFPAFPIJA
{
	public RectTransform NFJPHPICLCK;

	public RectTransform CMAOMALHALD;

	public RectTransform NFHAINPKPBI;

	public ScrollListChild KLLLNFCOKNE;

	public ScrollListChild MJFEHBLLHNN;

	public ScrollListChild GIJKLFADOAM;

	public ScrollListChild PCBFGCCOLPC;

	public ScrollListChild DAIKJLHPJCL;

	public ScrollListChild CDEPHDAIPGN;

	private Canvas NCJNIAKGDKG;

	public Vector3 MNMEJDLPJMH(Vector3 NMKNAJPAIIM)
	{
		Camera camera = DMAIBPDOCDD.GOCAFCKIFMO?.BABHLDFLEFC;
		if (camera != null)
		{
			Vector2 screenPoint = camera.WorldToScreenPoint(NMKNAJPAIIM);
			if (RectTransformUtility.ScreenPointToWorldPointInRectangle(NFJPHPICLCK, screenPoint, NCJNIAKGDKG.worldCamera, out var worldPoint))
			{
				return worldPoint;
			}
		}
		return Vector3.zero;
	}

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		KLLLNFCOKNE = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mChild_HUDRoot");
		NFJPHPICLCK = KLLLNFCOKNE.GetComponent<RectTransform>();
		MJFEHBLLHNN = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mChild_HpRoot");
		CMAOMALHALD = MJFEHBLLHNN.GetComponent<RectTransform>();
		GIJKLFADOAM = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mChild_KillRoot");
		NFHAINPKPBI = GIJKLFADOAM.GetComponent<RectTransform>();
		PCBFGCCOLPC = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mChild_BossHUD");
		NCJNIAKGDKG = NFJPHPICLCK.parent.GetComponent<Canvas>();
		DAIKJLHPJCL = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mChild_PlayState");
		CDEPHDAIPGN = JFECKPKINIC.GMBACJEEACH<ScrollListChild>("mChild_PlayerAdd");
	}

	public unsafe NBEHPCMFCMC()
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
