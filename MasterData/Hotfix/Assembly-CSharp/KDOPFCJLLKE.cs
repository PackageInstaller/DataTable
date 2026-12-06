using CommonFrameWork;

public class KDOPFCJLLKE
{
	public static void AKIPMLHCCHG(AIDCPJEOOBB PAPJDGEPNMB, uint LLHOLOLDGHL, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		switch (PAPJDGEPNMB)
		{
		case AIDCPJEOOBB.AutoDismantleModDarkzone:
			CBAMBAGDPDF.HEODDEAGOPI(LLHOLOLDGHL, JJKNCOLEFOO);
			break;
		case AIDCPJEOOBB.AutoDismantleModStageMod:
			Singleton<KILGDGPEMBF>.Instance.APNIPMMMHJB(LLHOLOLDGHL, JJKNCOLEFOO);
			break;
		}
	}

	public static bool BFMHOFDBAFJ(AIDCPJEOOBB PAPJDGEPNMB)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE("AutoDecomposeWeaponPart_" + PAPJDGEPNMB, 0) == 0;
	}

	public static void AFALAMAANEE(AIDCPJEOOBB PAPJDGEPNMB)
	{
		if (BFMHOFDBAFJ(PAPJDGEPNMB))
		{
			PGCDLFJOLEL.JLMFMPLFJFL("AutoDecomposeWeaponPart_" + PAPJDGEPNMB, 1);
		}
	}

	public static void DHDMKAJEHIB()
	{
		AGIGOGODANL dKMPBDOFJNA = new AGIGOGODANL();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public KDOPFCJLLKE()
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

	public static uint MMOODILLGEE(AIDCPJEOOBB PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			AIDCPJEOOBB.AutoDismantleModDarkzone => DMAIBPDOCDD.IDLJLMKJJJA.DGNOIAMIIEE<EJJKNHGDALD>().MENKJHKDAGA, 
			AIDCPJEOOBB.AutoDismantleModStageMod => Singleton<KILGDGPEMBF>.Instance.MENKJHKDAGA, 
			_ => 0u, 
		};
	}
}
