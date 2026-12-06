using System;
using UnityEngine;

public class OMIAIMELKFP : IFCNLJPMKAI, EIMLDMBKGLN
{
	private global::NPLPILHHFFD<Vector3, Vector3> LHHJMBJIDEL;

	private Vector3 NAIOFBIHNHJ;

	public Vector3 DNKINNAGKKE
	{
		get
		{
			return NAIOFBIHNHJ;
		}
		set
		{
			Vector3 nAIOFBIHNHJ = NAIOFBIHNHJ;
			NAIOFBIHNHJ = value;
			AIBANLGPMHI(nAIOFBIHNHJ, NAIOFBIHNHJ);
		}
	}

	public void GGMBBFPLMHH()
	{
		NAIOFBIHNHJ = default;
		DENOHHHCDMK();
	}

	private void AIBANLGPMHI(Vector3 NHLLDNKMFMG, Vector3 JOCLPKEJGPM)
	{
		LHHJMBJIDEL?.HEKHPDNAFMB(NHLLDNKMFMG, JOCLPKEJGPM);
	}

	public void MODICEEOPPK(Action<Vector3, Vector3> FGNENDIPBHM)
	{
		if (LHHJMBJIDEL != null)
		{
			LHHJMBJIDEL = global::NPLPILHHFFD<Vector3, Vector3>.LIPKFHHPDOF(LHHJMBJIDEL, FGNENDIPBHM);
		}
	}

	public OMIAIMELKFP()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void DENOHHHCDMK()
	{
		if (LHHJMBJIDEL != null)
		{
			LHHJMBJIDEL.NIJCKENBIHJ();
			NNDNGNKGHKB.GBCNPCHKCBF(LHHJMBJIDEL);
		}
		LHHJMBJIDEL = null;
	}

	public void BKLNOBHICGJ(Action<Vector3, Vector3> FGNENDIPBHM)
	{
		if (LHHJMBJIDEL == null)
		{
			LHHJMBJIDEL = NNDNGNKGHKB.GMBACJEEACH<global::NPLPILHHFFD<Vector3, Vector3>>();
		}
		LHHJMBJIDEL = global::NPLPILHHFFD<Vector3, Vector3>.PFGINIDOEPH(LHHJMBJIDEL, FGNENDIPBHM);
	}
}
