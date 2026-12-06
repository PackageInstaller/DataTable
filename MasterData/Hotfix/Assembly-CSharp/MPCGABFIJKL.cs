using System.Collections.Generic;

public sealed class MPCGABFIJKL : JABHIMHMOEB
{
	private readonly HashSet<string> EKFLPIDKOEB = new HashSet<string>();

	private readonly HashSet<string> LGMLNBEAJID = new HashSet<string>();

	private readonly HALNGHODANF JDMDBIMICAK;

	public int GILFKIPLIFH => EKFLPIDKOEB.Count;

	public int FKLLELNOJGI => LGMLNBEAJID.Count;

	public MPCGABFIJKL(HALNGHODANF COFGAOOHONO)
	{
		JDMDBIMICAK = COFGAOOHONO;
	}

	public bool LFCDCINBILJ(string MOFINOEMDNB)
	{
		if (string.IsNullOrEmpty(MOFINOEMDNB))
		{
			return false;
		}
		if (!EKFLPIDKOEB.Contains(MOFINOEMDNB) && !LGMLNBEAJID.Contains(MOFINOEMDNB))
		{
			if (JDMDBIMICAK != null)
			{
				return JDMDBIMICAK.AOPLGLFGGIA(GDNCIMKAMIM(MOFINOEMDNB));
			}
			return false;
		}
		return true;
	}

	private static string GDNCIMKAMIM(string MOFINOEMDNB)
	{
		if (!GPIJIHNFMFL.AKOJEAHLMPO(MOFINOEMDNB, out var DONIJOKCEHD))
		{
			return MOFINOEMDNB;
		}
		return DONIJOKCEHD.ToString();
	}

	public void AABMIHAAPEP(List<string> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		foreach (string item in EKFLPIDKOEB)
		{
			PLDNADKNAIA.Add(item);
		}
		foreach (string item2 in LGMLNBEAJID)
		{
			if (!EKFLPIDKOEB.Contains(item2))
			{
				PLDNADKNAIA.Add(item2);
			}
		}
	}

	public void KGMHJINBNED()
	{
		EKFLPIDKOEB.Clear();
		LGMLNBEAJID.Clear();
		JDMDBIMICAK?.NIJCKENBIHJ();
	}

	private static bool MNCMBBLCGEL(MJJBIPHHPEK MOCNOCHBIGD)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Unknown opcode: 0xC8*/;
	}

	public void NKKGLCLNPLM(string MOFINOEMDNB, MJJBIPHHPEK MOCNOCHBIGD, PMMPJKFDOKF OPPEMAANBJG)
	{
		if (!string.IsNullOrEmpty(MOFINOEMDNB) && MNCMBBLCGEL(MOCNOCHBIGD))
		{
			switch (OPPEMAANBJG)
			{
			case PMMPJKFDOKF.Once:
				EKFLPIDKOEB.Add(MOFINOEMDNB);
				break;
			case PMMPJKFDOKF.OncePerRound:
				LGMLNBEAJID.Add(MOFINOEMDNB);
				break;
			case PMMPJKFDOKF.OncePerAccount:
				JDMDBIMICAK?.LDLOOKIHCMO(GDNCIMKAMIM(MOFINOEMDNB));
				break;
			case PMMPJKFDOKF.Always:
				break;
			}
		}
	}

	public void GPDDEIBDPBK()
	{
		LGMLNBEAJID.Clear();
	}
}
