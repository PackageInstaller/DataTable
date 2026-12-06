using UnityEngine;

public static class GMDAAAIJAEB
{
	public static OBJPLDHNDKJ MCJIKJFDIIN(string OCMDNBHCBEH)
	{
		if (string.IsNullOrEmpty(OCMDNBHCBEH))
		{
			return null;
		}
		int JFDBEBMJNEE = 0;
		OBJPLDHNDKJ oBJPLDHNDKJ = AEBEIGNJJIK(OCMDNBHCBEH, ref JFDBEBMJNEE, LNMBDKPDOCN: false);
		if (oBJPLDHNDKJ == null || JFDBEBMJNEE != OCMDNBHCBEH.Length)
		{
			Debug.LogError("条件表达式非法: " + OCMDNBHCBEH);
			return new ALBIFBCPDDJ();
		}
		return oBJPLDHNDKJ;
	}

	private static OBJPLDHNDKJ AEBEIGNJJIK(string OCMDNBHCBEH, ref int JFDBEBMJNEE, bool LNMBDKPDOCN)
	{
		OBJPLDHNDKJ oBJPLDHNDKJ = HMFAIGODJMG(OCMDNBHCBEH, ref JFDBEBMJNEE);
		if (oBJPLDHNDKJ == null)
		{
			return null;
		}
		while (JFDBEBMJNEE < OCMDNBHCBEH.Length)
		{
			char c = OCMDNBHCBEH.get_Chars(JFDBEBMJNEE);
			switch (c)
			{
			case ')':
				if (!LNMBDKPDOCN)
				{
					return null;
				}
				return oBJPLDHNDKJ;
			default:
				return null;
			case '&':
			case '|':
			{
				bool hDGIKJHENAL = c == '&';
				JFDBEBMJNEE++;
				OBJPLDHNDKJ oBJPLDHNDKJ2 = HMFAIGODJMG(OCMDNBHCBEH, ref JFDBEBMJNEE);
				if (oBJPLDHNDKJ2 == null)
				{
					return null;
				}
				oBJPLDHNDKJ = new KHNOIPLKNDA(oBJPLDHNDKJ, oBJPLDHNDKJ2, hDGIKJHENAL);
				break;
			}
			}
		}
		if (!LNMBDKPDOCN)
		{
			return oBJPLDHNDKJ;
		}
		return null;
	}

	private static OBJPLDHNDKJ HMFAIGODJMG(string OCMDNBHCBEH, ref int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= OCMDNBHCBEH.Length)
		{
			return null;
		}
		switch (OCMDNBHCBEH.get_Chars(JFDBEBMJNEE))
		{
		case '(':
		{
			JFDBEBMJNEE++;
			OBJPLDHNDKJ oBJPLDHNDKJ = AEBEIGNJJIK(OCMDNBHCBEH, ref JFDBEBMJNEE, LNMBDKPDOCN: true);
			if (oBJPLDHNDKJ == null || JFDBEBMJNEE >= OCMDNBHCBEH.Length || OCMDNBHCBEH.get_Chars(JFDBEBMJNEE) != ')')
			{
				return null;
			}
			JFDBEBMJNEE++;
			return oBJPLDHNDKJ;
		}
		case '0':
		case '1':
		case '2':
		case '3':
		case '4':
		case '5':
		case '6':
		case '7':
		case '8':
		case '9':
		{
			int num = JFDBEBMJNEE;
			while (JFDBEBMJNEE < OCMDNBHCBEH.Length && OCMDNBHCBEH.get_Chars(JFDBEBMJNEE) >= '0' && OCMDNBHCBEH.get_Chars(JFDBEBMJNEE) <= '9')
			{
				JFDBEBMJNEE++;
			}
			if (uint.TryParse(OCMDNBHCBEH.Substring(num, JFDBEBMJNEE - num), out var result))
			{
				return new GGMPKHCADJE(MDCOPBEKDBP.CPHAJOBJLKL(result));
			}
			return null;
		}
		default:
			return null;
		}
	}
}
