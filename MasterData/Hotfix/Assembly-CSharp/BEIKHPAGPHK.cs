using System;
using System.Collections.Generic;
using System.Text;

internal class BEIKHPAGPHK : DBIANFOEHMN
{
	private enum DOEKGOGNLFA
	{
		Null,
		English,
		Chinese,
		Punctuation
	}

	private static IIHFENCJAGM.DJPNABPJLNH CPHAJOBJLKL(StringBuilder NLPHAFMBOPM, Func<char, float> CJMIJJMJCOE)
	{
		if (NLPHAFMBOPM.Length == 1)
		{
			IIHFENCJAGM.DJPNABPJLNH result = new IIHFENCJAGM.DJPNABPJLNH(CJMIJJMJCOE(NLPHAFMBOPM.get_Chars(0)));
			result.EFAOABPGIJN = NLPHAFMBOPM.ToString();
			NLPHAFMBOPM.Length = 0;
			return result;
		}
		List<float> list = new List<float>();
		for (int i = 0; i < NLPHAFMBOPM.Length; i++)
		{
			list.Add(CJMIJJMJCOE(NLPHAFMBOPM.get_Chars(i)));
		}
		IIHFENCJAGM.DJPNABPJLNH result2 = new IIHFENCJAGM.DJPNABPJLNH(list);
		result2.EFAOABPGIJN = NLPHAFMBOPM.ToString();
		NLPHAFMBOPM.Length = 0;
		return result2;
	}

	private static DOEKGOGNLFA DOBBBMPDAME(char EPCMFJADIGC)
	{
		switch (EPCMFJADIGC)
		{
		case ' ':
		case '"':
		case ',':
		case '.':
		case ':':
		case ';':
		case '?':
		case '“':
		case '”':
		case '。':
		case '，':
		case '；':
			return DOEKGOGNLFA.Punctuation;
		default:
			if (EPCMFJADIGC > '\u0080')
			{
				return DOEKGOGNLFA.Chinese;
			}
			return DOEKGOGNLFA.English;
		}
	}

	public BEIKHPAGPHK()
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

	public void PMMLALJJHCH(string EFAOABPGIJN, List<IIHFENCJAGM.DJPNABPJLNH> PEAJCNPBNPH, Func<char, float> CJMIJJMJCOE)
	{
		global::BJFOHJBJDFL<StringBuilder> bJFOHJBJDFL = AFNJPFGGDIH.DEEGJFCEPEH();
		try
		{
			StringBuilder iMBDBDFDNLH = bJFOHJBJDFL.IMBDBDFDNLH;
			DOEKGOGNLFA dOEKGOGNLFA = DOEKGOGNLFA.Null;
			for (int i = 0; i < EFAOABPGIJN.Length; i++)
			{
				char c = EFAOABPGIJN.get_Chars(i);
				DOEKGOGNLFA dOEKGOGNLFA2 = DOBBBMPDAME(c);
				switch (dOEKGOGNLFA2)
				{
				case DOEKGOGNLFA.English:
					switch (dOEKGOGNLFA)
					{
					case DOEKGOGNLFA.Chinese:
						PEAJCNPBNPH.Add(CPHAJOBJLKL(iMBDBDFDNLH, CJMIJJMJCOE));
						break;
					case DOEKGOGNLFA.Punctuation:
						PEAJCNPBNPH.Add(CPHAJOBJLKL(iMBDBDFDNLH, CJMIJJMJCOE));
						break;
					}
					iMBDBDFDNLH.Append(c);
					break;
				case DOEKGOGNLFA.Chinese:
					switch (dOEKGOGNLFA)
					{
					case DOEKGOGNLFA.Chinese:
						PEAJCNPBNPH.Add(CPHAJOBJLKL(iMBDBDFDNLH, CJMIJJMJCOE));
						break;
					}
					iMBDBDFDNLH.Append(c);
					break;
				case DOEKGOGNLFA.Punctuation:
					iMBDBDFDNLH.Append(c);
					PEAJCNPBNPH.Add(CPHAJOBJLKL(iMBDBDFDNLH, CJMIJJMJCOE));
					break;
				}
				dOEKGOGNLFA = dOEKGOGNLFA2;
			}
			if (iMBDBDFDNLH.Length != 0)
			{
				PEAJCNPBNPH.Add(CPHAJOBJLKL(iMBDBDFDNLH, CJMIJJMJCOE));
			}
		}
		finally
		{
			((IDisposable)bJFOHJBJDFL/*cast due to constrained. prefix*/).Dispose();
		}
	}
}
