using System;
using UnityEngine.Playables;

public class ICLBCGJCPIB : BLEAJLDFPDF
{
	private static string OJNEGKGBKCL = "StartTopViewCamera";

	private PlayableDirector EOAJPFMPHOC;

	private Action CFAILBKCLAI;

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		CFAILBKCLAI = LCHDHKPOFMB as Action;
		CFKGNJFCCFB(MKJAGHBNNEC(OJNEGKGBKCL, AHKOGPKFJLF.LIHLPJEPNBA + OJNEGKGBKCL, 0));
		EOAJPFMPHOC = HPNEGFGKGCA.GetComponentInChildren<PlayableDirector>();
		if (EOAJPFMPHOC != null)
		{
			EOAJPFMPHOC.Play();
		}
		else
		{
			CFAILBKCLAI?.Invoke();
		}
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (!(EOAJPFMPHOC == null) && CFAILBKCLAI != null && EOAJPFMPHOC.state == PlayState.Paused)
		{
			CFAILBKCLAI();
			CFAILBKCLAI = null;
		}
	}

	public ICLBCGJCPIB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: ldloc 2 (out-of-bounds)*/;
		/*Error near IL_0003: Unknown opcode: 0xE1*/;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<EJGDHNKAFLA> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		GEMNPCKGAIA(OJNEGKGBKCL);
	}
}
