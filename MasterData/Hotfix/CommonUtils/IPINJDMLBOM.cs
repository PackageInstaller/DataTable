using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class IPINJDMLBOM
{
	private Dictionary<string, EENOKFAIHNO> CPPKIFHIDFC = new Dictionary<string, EENOKFAIHNO>();

	private Dictionary<string, EENOKFAIHNO> BHLCIGOKGLE = new Dictionary<string, EENOKFAIHNO>();

	public bool FEHKKCFIPHA(string LBGDGHOBDOB, out EENOKFAIHNO BCLCHIKHOBP)
	{
		return BHLCIGOKGLE.TryGetValue(LBGDGHOBDOB, out BCLCHIKHOBP);
	}

	public void KEGOHHPMFGP(EENOKFAIHNO BCLCHIKHOBP)
	{
		CPPKIFHIDFC.Add(BCLCHIKHOBP.EEAABNAGLBH, BCLCHIKHOBP);
		BHLCIGOKGLE.Add(BCLCHIKHOBP.DHPLDEPBNAE, BCLCHIKHOBP);
	}

	public EENOKFAIHNO AEDKIOKMBBH(string[] PJCCNIHFCHC)
	{
		string text = PJCCNIHFCHC.Aggregate("", (string current, string t) => current + t + "/");
		text = text.Trim('/');
		if (CPPKIFHIDFC.TryGetValue(text, out var value))
		{
			return value;
		}
		EENOKFAIHNO value2 = null;
		int num;
		for (num = PJCCNIHFCHC.Length; num > 0; num--)
		{
			text = "";
			for (int num2 = 0; num2 < num; num2++)
			{
				text = text + PJCCNIHFCHC[num2] + "/";
			}
			text = text.Trim('/');
			if (CPPKIFHIDFC.TryGetValue(text, out value2))
			{
				break;
			}
		}
		for (int num3 = num; num3 < PJCCNIHFCHC.Length; num3++)
		{
			EENOKFAIHNO eENOKFAIHNO = new EENOKFAIHNO(PJCCNIHFCHC[num3], PJCCNIHFCHC[num3]);
			if (value2 != null)
			{
				value2.MONLFAGPICP(eENOKFAIHNO);
			}
			else
			{
				KEGOHHPMFGP(eENOKFAIHNO);
			}
			value2 = eENOKFAIHNO;
		}
		return value2;
	}

	public static IPINJDMLBOM HKLKNDGMIDF(string AIPDPNAEOAB)
	{
		Dictionary<string, Action<IPINJDMLBOM, string>> dictionary = new Dictionary<string, Action<IPINJDMLBOM, string>>();
		dictionary.Add("Methods", MEDOLLBJHCI.CINCEPAENNM);
		dictionary.Add("Classes", JGBIGKJIDAH.CINCEPAENNM);
		dictionary.Add("Fields", JFFEICIBLNC.CINCEPAENNM);
		IPINJDMLBOM iPINJDMLBOM = new IPINJDMLBOM();
		string key = null;
		using StreamReader streamReader = File.OpenText(AIPDPNAEOAB);
		string text = streamReader.ReadLine();
		while (text != null)
		{
			if (text.StartsWith("#"))
			{
				key = text.Substring(1);
				text = streamReader.ReadLine();
				continue;
			}
			if (dictionary.TryGetValue(key, out var value))
			{
				value(iPINJDMLBOM, text);
			}
			text = streamReader.ReadLine();
		}
		return iPINJDMLBOM;
	}
}
