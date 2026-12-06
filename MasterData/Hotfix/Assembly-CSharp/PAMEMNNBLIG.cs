using System;
using System.Runtime.CompilerServices;
using GF.DarKov.AVG;

public static class PAMEMNNBLIG
{
	[CompilerGenerated]
	private sealed class PCKLIPILFNM
	{
		public string pageId;

		public PCKLIPILFNM()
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

		internal bool JLFFBAAPNCC(DarKovAVGPage page)
		{
			if (page != null)
			{
				return string.Equals(page.pageId, pageId.Trim(), StringComparison.Ordinal);
			}
			return false;
		}
	}

	public static EFMHHANNLLE IMBKOGDIMEK(DarKovAVGPage LHKIBIICEFP, EFMHHANNLLE HHENFOPAKGD)
	{
		return FOMGGNIAHKO(NJEBAEIGFJE(LHKIBIICEFP, (HHENFOPAKGD == EFMHHANNLLE.InGameNarration) ? "ESNpcTalking" : "AVGWindow"));
	}

	public static string GPALALOMIFA(DarKovAVGScenario NMLOGDNDIPP, string FGLFAKPDCAB = null)
	{
		string text = NJEBAEIGFJE(IEEBOKIKOJN(NMLOGDNDIPP, NMLOGDNDIPP?.entryPageId) ?? NMLOGDNDIPP?.pages?.Find((DarKovAVGPage page) => page != null && !string.IsNullOrWhiteSpace(page.pageId)), "AVGWindow");
		DarKovAVGPage darKovAVGPage = IEEBOKIKOJN(NMLOGDNDIPP, FGLFAKPDCAB);
		if (darKovAVGPage != null)
		{
			return NJEBAEIGFJE(darKovAVGPage, text);
		}
		return text;
	}

	private static DarKovAVGPage IEEBOKIKOJN(DarKovAVGScenario NMLOGDNDIPP, string DDDBJCFCICI)
	{
		PCKLIPILFNM CS_0024_003C_003E8__locals3 = new PCKLIPILFNM();
		CS_0024_003C_003E8__locals3.pageId = DDDBJCFCICI;
		if (NMLOGDNDIPP?.pages == null || string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals3.pageId))
		{
			return null;
		}
		return NMLOGDNDIPP.pages.Find((DarKovAVGPage page) => page != null && string.Equals(page.pageId, CS_0024_003C_003E8__locals3.pageId.Trim(), StringComparison.Ordinal));
	}

	public static EFMHHANNLLE MIAJHEKJIMG(DarKovAVGScenario NMLOGDNDIPP, string FGLFAKPDCAB = null)
	{
		return FOMGGNIAHKO(GPALALOMIFA(NMLOGDNDIPP, FGLFAKPDCAB));
	}

	public static string NJEBAEIGFJE(DarKovAVGPage LHKIBIICEFP, string HHENFOPAKGD)
	{
		string text = LHKIBIICEFP?.dialogue?.uiFormat;
		if (string.IsNullOrWhiteSpace(text) && LHKIBIICEFP?.commands != null)
		{
			text = LHKIBIICEFP.commands.Find((DarKovAVGCommandData command) => command != null && string.Equals(command.commandId, "SetUIFormat", StringComparison.OrdinalIgnoreCase))?.Get("Arg1");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			return HHENFOPAKGD;
		}
		return text.Trim();
	}

	public static EFMHHANNLLE FOMGGNIAHKO(string BBKGLKJHKAJ)
	{
		if (!KHHJLJGONBG.IGLGGMJCDCJ(BBKGLKJHKAJ))
		{
			return EFMHHANNLLE.FullScreen;
		}
		return EFMHHANNLLE.InGameNarration;
	}
}
