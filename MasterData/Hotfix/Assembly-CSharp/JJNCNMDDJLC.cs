using UnityEngine;

public class JJNCNMDDJLC
{
	public enum PGJPAPJBGAC
	{
		NONE,
		START,
		MOVING,
		MOVEND
	}

	public const float EGILBACHPPM = 0.3f;

	public const float CFGHNAEJPOI = 1.25f;

	private Vector3 NKGINHCMLCG;

	private Vector3 GIHFJPMGNMO;

	private Vector3 FJCIOEGKKJA;

	private float HFBFGIMBDPO;

	private Vector3 DBEAONCKLIM;

	private PGJPAPJBGAC ANNCKADHLGE;

	public Vector3 FOFAIEILAPE => DBEAONCKLIM;

	public PGJPAPJBGAC DBPJBHCFHKL => ANNCKADHLGE;

	public bool BCOCNKECDPC => ANNCKADHLGE == PGJPAPJBGAC.MOVING;

	public JJNCNMDDJLC()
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

	public void GFFHAFOLHHM(float CCJMJAKLEIF)
	{
		FJCIOEGKKJA = GIHFJPMGNMO;
		HFBFGIMBDPO = CCJMJAKLEIF;
		ANNCKADHLGE = PGJPAPJBGAC.MOVING;
	}

	public void JDENEKCOIBH(Vector3 EGEMEOOKDLE)
	{
		GIHFJPMGNMO = EGEMEOOKDLE - NKGINHCMLCG;
		NKGINHCMLCG = EGEMEOOKDLE;
	}

	public void OKLKJLAPMGP(float AEBLKKPBAHG)
	{
		if (HFBFGIMBDPO > 0f)
		{
			HFBFGIMBDPO -= AEBLKKPBAHG;
			DBEAONCKLIM = Vector3.Lerp(Vector3.zero, FJCIOEGKKJA, HFBFGIMBDPO);
			if (DBEAONCKLIM.sqrMagnitude > 1f)
			{
				DBEAONCKLIM = DBEAONCKLIM.normalized;
			}
			DBEAONCKLIM *= 1.25f;
		}
		else
		{
			PGJPAPJBGAC aNNCKADHLGE = ANNCKADHLGE;
			if (aNNCKADHLGE != PGJPAPJBGAC.NONE && aNNCKADHLGE == PGJPAPJBGAC.MOVING)
			{
				ANNCKADHLGE = PGJPAPJBGAC.MOVEND;
			}
		}
	}

	public void GGMBBFPLMHH()
	{
		HFBFGIMBDPO = 0f;
		ANNCKADHLGE = PGJPAPJBGAC.NONE;
		FJCIOEGKKJA = Vector3.zero;
		DBEAONCKLIM = Vector3.zero;
	}

	~JJNCNMDDJLC()
	{
	}

	public void KJEOFGFKKCL(Vector3 EGEMEOOKDLE)
	{
		NKGINHCMLCG = EGEMEOOKDLE;
		ANNCKADHLGE = PGJPAPJBGAC.START;
	}
}
