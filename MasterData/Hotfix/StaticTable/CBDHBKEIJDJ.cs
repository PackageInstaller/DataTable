using System;
using System.Runtime.CompilerServices;

public class CBDHBKEIJDJ
{
	private string MBKCBCAENGD;

	private int DJDLPKJOJCA;

	private const char AAHGCFLOPEH = '#';

	public static CBDHBKEIJDJ KCACOICILOO = new CBDHBKEIJDJ(string.Empty);

	public static Func<int, string> KEIDNCLJJDN;

	public string EFBNCCHMFCE => MBKCBCAENGD ?? KEIDNCLJJDN(DJDLPKJOJCA);

	public int LFBGOBBCKDE => EFBNCCHMFCE.Length;

	public CBDHBKEIJDJ(string IANNFBPEMEH)
	{
		if (IANNFBPEMEH == null)
		{
			MBKCBCAENGD = string.Empty;
		}
		else if (IANNFBPEMEH.Length > 1 && IANNFBPEMEH.get_Chars(0) == '#' && IANNFBPEMEH.get_Chars(IANNFBPEMEH.Length - 1) == '#')
		{
			MBKCBCAENGD = IANNFBPEMEH.Substring(1, IANNFBPEMEH.Length - 2);
			if (!int.TryParse(MBKCBCAENGD, out DJDLPKJOJCA))
			{
				MBKCBCAENGD = IANNFBPEMEH;
				DJDLPKJOJCA = -1;
			}
			else
			{
				MBKCBCAENGD = null;
			}
		}
		else
		{
			MBKCBCAENGD = IANNFBPEMEH.Replace("//n", "\n");
			DJDLPKJOJCA = -1;
		}
	}

	public static CBDHBKEIJDJ GIJBNIDGIPL(string IANNFBPEMEH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	[SpecialName]
	public static string MEKONCAOKFG(CBDHBKEIJDJ PHKDNJFKIOH)
	{
		return PHKDNJFKIOH.EFBNCCHMFCE;
	}

	public bool IFJABGMAMOB(string IMBDBDFDNLH)
	{
		return EFBNCCHMFCE.Contains(IMBDBDFDNLH);
	}

	public bool AANOMJOAADJ(string IMBDBDFDNLH)
	{
		return EFBNCCHMFCE.Equals(IMBDBDFDNLH);
	}

	public string KJBEDMGICKI(params char[] GBOMNDDCBDD)
	{
		return EFBNCCHMFCE.TrimStart(GBOMNDDCBDD);
	}

	public string[] HHFBEKNIFHG(params char[] GBOMNDDCBDD)
	{
		return EFBNCCHMFCE.Split(GBOMNDDCBDD);
	}
}
