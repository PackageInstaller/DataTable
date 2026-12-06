using System;
using System.Collections.Generic;
using System.Text;
using XLua;
using XLuaBase;

public class PNINHDENKCL
{
	private static lua_CSFunction FIIEOFCIONN = KIEJAKPPPOK;

	private static lua_CSFunction GIKDDODFANP = DGFCIHCNDKP;

	public PNINHDENKCL()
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

	public static string ELAOCHCGFAL(List<DGKFBFMCHNF> EAPAICNJPBK)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("local __text_gen = {}\r\n");
		foreach (DGKFBFMCHNF item in EAPAICNJPBK)
		{
			switch (item.NLCEOGLCJCH)
			{
			case OAPHAPDDHBF.Text:
				stringBuilder.Append("table.insert(__text_gen, \"" + item.ODABMLGKIBL + "\")\r\n");
				break;
			case OAPHAPDDHBF.Eval:
				stringBuilder.Append("table.insert(__text_gen, tostring(" + item.ODABMLGKIBL + "))\r\n");
				break;
			case OAPHAPDDHBF.Code:
				stringBuilder.Append(item.ODABMLGKIBL + "\r\n");
				break;
			}
		}
		stringBuilder.Append("return table.concat(__text_gen)\r\n");
		return stringBuilder.ToString();
	}

	public static string DGFCIHCNDKP(HEMOFEBKPBA EFCIDIGLLCD)
	{
		return EFCIDIGLLCD.NBEIDALGGAH()[0].ToString();
	}

	public static string DGFCIHCNDKP(HEMOFEBKPBA EFCIDIGLLCD, LACJHPEEBJD OIPNMIIEPGM)
	{
		EFCIDIGLLCD.OJKNPFCOIDL(OIPNMIIEPGM);
		return EFCIDIGLLCD.NBEIDALGGAH()[0].ToString();
	}

	public static HEMOFEBKPBA KIEJAKPPPOK(APNHOPGJGHN GHMMHBPKEJA, string AGPFDALLONL)
	{
		return GHMMHBPKEJA.FDLHPEBPOCN(ELAOCHCGFAL(GJAAKFALHKE.MCJIKJFDIIN(AGPFDALLONL)), "luatemplate");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int DGFCIHCNDKP(IntPtr KAMIBMCMPJA)
	{
		if (!HPOICJENMAH.LPIJFALJKCK(KAMIBMCMPJA, 1))
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, "invalid compiled template, function needed!\r\n");
		}
		if (HPOICJENMAH.ONKCLEDLDDM(KAMIBMCMPJA, 2))
		{
			HPOICJENMAH.FEOFMDIKLIG(KAMIBMCMPJA, 1);
		}
		HPOICJENMAH.EEBHKGOBCGB(KAMIBMCMPJA, 0, 1, 0);
		return 1;
	}

	public static void PANOHGFDBLG(IntPtr KAMIBMCMPJA)
	{
		HPOICJENMAH.AICFGEODFIP(KAMIBMCMPJA);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "compile");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, FIIEOFCIONN);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		HPOICJENMAH.AMACIIDCECI(KAMIBMCMPJA, "execute");
		HPOICJENMAH.KAEICPKFOHJ(KAMIBMCMPJA, GIKDDODFANP);
		HPOICJENMAH.JLPABFBCPNM(KAMIBMCMPJA, -3);
		if (HPOICJENMAH.DPBAJGADFBA(KAMIBMCMPJA, "template") != 0)
		{
			throw new Exception("call xlua_setglobal fail!");
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int KIEJAKPPPOK(IntPtr KAMIBMCMPJA)
	{
		string aGPFDALLONL = HPOICJENMAH.BAHPHLNEHEJ(KAMIBMCMPJA, 1);
		string oCHPJOOGPJG;
		try
		{
			oCHPJOOGPJG = ELAOCHCGFAL(GJAAKFALHKE.MCJIKJFDIIN(aGPFDALLONL));
		}
		catch (Exception ex)
		{
			return HPOICJENMAH.DOCFKMDDCJI(KAMIBMCMPJA, $"template compile error:{ex.Message}\r\n");
		}
		if (HPOICJENMAH.FAKKMOKDLDJ(KAMIBMCMPJA, oCHPJOOGPJG, "luatemplate") != 0)
		{
			return HPOICJENMAH.HAIAGGIFPDC(KAMIBMCMPJA);
		}
		return 1;
	}
}
