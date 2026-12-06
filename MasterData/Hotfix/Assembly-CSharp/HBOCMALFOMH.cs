using UnityEngine;

public sealed class HBOCMALFOMH
{
	private const float LCDCLIGDJFI = 0.9f;

	private const float NLLJEIMKIEM = 2f;

	private const float DBMFIALDOFC = 0.08f;

	private bool GIPBFMBMLCH;

	private Vector3 KCHHIPIJCKM;

	private float IALIBLCDAIK;

	private bool OODCICECMGH;

	private bool OCHBIMMJLDO;

	public bool IKCFBMMCGHB => IALIBLCDAIK >= 0.9f;

	private void GPGGFCANPLG(Vector3 OPADFCOKLIM)
	{
		KCHHIPIJCKM = OPADFCOKLIM;
		IALIBLCDAIK = 0f;
		OODCICECMGH = false;
		OCHBIMMJLDO = false;
	}

	public void GGMBBFPLMHH(Vector3 OPADFCOKLIM)
	{
		GIPBFMBMLCH = true;
		GPGGFCANPLG(OPADFCOKLIM);
	}

	public HBOCMALFOMH()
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

	private static float GPCIJDFOOCF(Vector3 NEBKGLLPBPC, Vector3 DKHAJKOJBHF)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public LIHAIBDHPCD Update(Vector3 OPADFCOKLIM, float FHELJOIDDJE, float CALAODAGCKP, float MKHCHGJALEB, float PHLIBECGKMO, bool KMBNAMLCKEN)
	{
		if (!GIPBFMBMLCH)
		{
			GIPBFMBMLCH = true;
			KCHHIPIJCKM = OPADFCOKLIM;
			return LIHAIBDHPCD.None;
		}
		float num = GPCIJDFOOCF(KCHHIPIJCKM, OPADFCOKLIM);
		KCHHIPIJCKM = OPADFCOKLIM;
		bool num2 = FHELJOIDDJE > 0.08f && CALAODAGCKP > MKHCHGJALEB + 0.1f;
		float num3 = Mathf.Max(0.002f, FHELJOIDDJE * Mathf.Max(0f, PHLIBECGKMO) * 0.08f);
		if (!num2 || num >= num3)
		{
			GPGGFCANPLG(OPADFCOKLIM);
			return LIHAIBDHPCD.None;
		}
		IALIBLCDAIK += Mathf.Max(0f, PHLIBECGKMO);
		if (KMBNAMLCKEN && !OCHBIMMJLDO && IALIBLCDAIK >= 2f)
		{
			OCHBIMMJLDO = true;
			return LIHAIBDHPCD.ReassignCombatSlot;
		}
		if (!OODCICECMGH && IALIBLCDAIK >= 0.9f)
		{
			OODCICECMGH = true;
			return LIHAIBDHPCD.Repath;
		}
		return LIHAIBDHPCD.None;
	}
}
