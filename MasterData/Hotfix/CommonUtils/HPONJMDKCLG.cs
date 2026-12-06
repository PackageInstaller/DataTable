using System.IO;
using System.Text.RegularExpressions;

public class HPONJMDKCLG
{
	public static void AAJOMOEIBEK(string FBIHLBMACFJ, string GAKGIKHKHOG, string AIPDPNAEOAB)
	{
		IPINJDMLBOM lBAGFFMFJLC = IPINJDMLBOM.HKLKNDGMIDF(AIPDPNAEOAB);
		using StreamReader streamReader = File.OpenText(FBIHLBMACFJ);
		using StreamWriter streamWriter = File.CreateText(FBIHLBMACFJ + ".obfuscation.txt");
		for (string text = streamReader.ReadLine(); text != null; text = streamReader.ReadLine())
		{
			streamWriter.WriteLine(MIMNPEFDJCF(lBAGFFMFJLC, text));
		}
	}

	public static string MIMNPEFDJCF(IPINJDMLBOM LBAGFFMFJLC, string NGMJNALKGGH)
	{
		string pattern = "[a-zA-Z]+";
		MatchCollection matchCollection = Regex.Matches(NGMJNALKGGH, pattern);
		string text = NGMJNALKGGH;
		EENOKFAIHNO BCLCHIKHOBP = null;
		foreach (Match item in matchCollection)
		{
			string value = item.Value;
			if (BCLCHIKHOBP != null)
			{
				JBNPHEGFHAN CJABPLFGONA;
				if (BCLCHIKHOBP.GLEGHFPHFCM(value, out var DDJIDODPBKE))
				{
					text = text.Replace(value, BCLCHIKHOBP.EEAABNAGLBH);
					BCLCHIKHOBP = DDJIDODPBKE;
				}
				else if (BCLCHIKHOBP.OOENJOLOFJC(value, out CJABPLFGONA))
				{
					text = text.Replace(value, CJABPLFGONA.EEAABNAGLBH);
					BCLCHIKHOBP = null;
				}
				else if (!BCLCHIKHOBP.PMBBFCMEPGL(value))
				{
					BCLCHIKHOBP = null;
				}
			}
			if (BCLCHIKHOBP == null && LBAGFFMFJLC.FEHKKCFIPHA(value, out BCLCHIKHOBP))
			{
				text = text.Replace(value, BCLCHIKHOBP.EEAABNAGLBH);
			}
		}
		return text;
	}

	public HPONJMDKCLG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}
}
