using CommonFrameWork;
using UnityEngine;

public class KINGMNHLNNO : PFBMJGNNMAN
{
	public static bool JOKOBLCMJMA;

	private bool KPGAKHIKMJC;

	private EEBOPIMGLGF EIOPGPNCDCI;

	private JPPLKBBLOBL IDCHEMLGDOI;

	private bool GGPCNLGBNII;

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (!JOKOBLCMJMA)
		{
			KPGAKHIKMJC = true;
		}
	}

	public override void GHPCAEGMIMN()
	{
		if (JOKOBLCMJMA)
		{
			IDCHEMLGDOI = new JPPLKBBLOBL();
			IDCHEMLGDOI.LPGHBBNLIFA();
		}
		else
		{
			KPGAKHIKMJC = true;
			EIOPGPNCDCI = new EEBOPIMGLGF();
			EIOPGPNCDCI.LPGHBBNLIFA();
		}
		GGPCNLGBNII = true;
	}

	public KINGMNHLNNO()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)((short[])/*Error near IL_0004: Stack underflow*/)[0 - /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (!JOKOBLCMJMA)
		{
			KPGAKHIKMJC = false;
		}
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!GGPCNLGBNII)
		{
			return;
		}
		Singleton<IMMEAJFCEDG>.Instance.CKIPFBIEOBL(Time.deltaTime);
		if (FPBFKNMHPJF.HJDOGMMOIGF != null && BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL != null)
		{
			if (JOKOBLCMJMA)
			{
				IDCHEMLGDOI.CICFFGADENF();
			}
			else if (KPGAKHIKMJC)
			{
				EIOPGPNCDCI.Update();
			}
		}
	}

	public override void NICOKPIEMHN()
	{
		KPGAKHIKMJC = false;
		if (EIOPGPNCDCI != null)
		{
			EIOPGPNCDCI.FKBEHNIDJED();
		}
		EIOPGPNCDCI = null;
		if (IDCHEMLGDOI != null)
		{
			IDCHEMLGDOI.FKBEHNIDJED();
		}
		IDCHEMLGDOI = null;
	}

	public void NGLMGGFMBEL(bool OBOIDABCJGN, Color MCGGCHLHKMF, bool MBBKBOJAJOL, Color AOGHHELGJLD)
	{
		if (EIOPGPNCDCI != null)
		{
			if (OBOIDABCJGN)
			{
				EIOPGPNCDCI.KNNFDNGGBDI(MCGGCHLHKMF);
			}
			if (MBBKBOJAJOL)
			{
				EIOPGPNCDCI.FJLDCAPHJCI(AOGHHELGJLD);
			}
		}
	}

	public override void FLEEKHBILKG()
	{
	}
}
