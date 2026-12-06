using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

internal static class OAPJEDFGEFL
{
	private const float GHNOJNBKBMB = 0.6f;

	private const float CHIFFFHFNKB = 2.5f;

	private const string FDCHFDGLGPM = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Map/";

	private const string HLEOJKDCNIA = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/";

	private static readonly Dictionary<string, string> HCPLKMLDHBB = new Dictionary<string, string>();

	public static uint IDLNKEFBOMD()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xF8*/;
	}

	public static GOMPKAKEGOL JLMICOGNMBA(uint PBKALMJHNED)
	{
		GOMPKAKEGOL OHOBGIGFMNL = EBPFFFLJJFD();
		MJHJNHDEPBM(ref OHOBGIGFMNL);
		uint num = IDLNKEFBOMD();
		NJMDKMFPOGF nJMDKMFPOGF = ((num == 0) ? null : LKPKEOCIFAI.NFMPFOPHGIP?.GetDataById(num, ignoreEmpty: true));
		if (nJMDKMFPOGF != null)
		{
			string iMBDBDFDNLH = nJMDKMFPOGF.JKDOJMIPCBE;
			string iMBDBDFDNLH2 = nJMDKMFPOGF.DHBPDDJPIEC;
			string text = nJMDKMFPOGF.MKLKBKDAMOC;
			if (HBMBNHIHLEF(iMBDBDFDNLH, out var PLDNADKNAIA))
			{
				OHOBGIGFMNL.LNCPGHKBIDB = PLDNADKNAIA;
			}
			if (HBMBNHIHLEF(iMBDBDFDNLH2, out var PLDNADKNAIA2) && PLDNADKNAIA2.x > 0f && PLDNADKNAIA2.y > 0f)
			{
				OHOBGIGFMNL.IOAHDOMAJCD = PLDNADKNAIA2;
			}
			OHOBGIGFMNL.HINKHPHGKJN = !string.IsNullOrEmpty(text);
			OHOBGIGFMNL.JEJNADDGAPN = OBBMPDCADGJ(text);
			float num2 = (float)nJMDKMFPOGF.OAJOKLKHADH;
			OHOBGIGFMNL.MFBCNFCGABP = ((num2 > 0f && !float.IsInfinity(num2)) ? num2 : 1f);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
		}
		AMIFDFJALKH(ref OHOBGIGFMNL, PBKALMJHNED);
		return OHOBGIGFMNL;
	}

	private static void AMIFDFJALKH(ref GOMPKAKEGOL OHOBGIGFMNL, uint PBKALMJHNED)
	{
		if (PBKALMJHNED != 0 && ICCLKILKKGL.IMEHFOJFKKB.HJAJILNEJDI(PBKALMJHNED, out var OFFJPDGKNDL) && OFFJPDGKNDL != null)
		{
			OHOBGIGFMNL.JMDOGCNAFMP = OFFJPDGKNDL.regionId;
			OHOBGIGFMNL.LNCPGHKBIDB = OFFJPDGKNDL.sceneMin;
			if (OFFJPDGKNDL.sceneSize.x > 0f && OFFJPDGKNDL.sceneSize.y > 0f)
			{
				OHOBGIGFMNL.IOAHDOMAJCD = OFFJPDGKNDL.sceneSize;
			}
			OHOBGIGFMNL.JEJNADDGAPN = OBBMPDCADGJ(OFFJPDGKNDL.mapSpritePath);
			OHOBGIGFMNL.HINKHPHGKJN = OFFJPDGKNDL.displayType == HAKPNEIAJMI.Normal && !string.IsNullOrEmpty(OHOBGIGFMNL.JEJNADDGAPN);
			ONADOHNODHD.GOGHKECJDKA(ref OHOBGIGFMNL, OFFJPDGKNDL);
			OHOBGIGFMNL.MFBCNFCGABP = ((OFFJPDGKNDL.minimapScale > 0f) ? OFFJPDGKNDL.minimapScale : 1f);
		}
	}

	public static string OBBMPDCADGJ(string IMBDBDFDNLH, string BKOOHCAPHAE = null)
	{
		return PNFMPOPOHPA(IMBDBDFDNLH, "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Map/", BKOOHCAPHAE);
	}

	public static string AJADEGGNPFD()
	{
		uint num = IDLNKEFBOMD();
		HLFHJEOKGDE hLFHJEOKGDE = ((num != 0) ? LKPKEOCIFAI.DJINGMJOLJH.GetDataById(num) : null);
		if (!string.IsNullOrEmpty(hLFHJEOKGDE?.LOFOELMBDBM?.EFBNCCHMFCE))
		{
			return hLFHJEOKGDE.LOFOELMBDBM.EFBNCCHMFCE;
		}
		if (hLFHJEOKGDE == null || string.IsNullOrEmpty(hLFHJEOKGDE.IIJBODGJBOG))
		{
			return string.Empty;
		}
		return hLFHJEOKGDE.IIJBODGJBOG;
	}

	private static GOMPKAKEGOL EBPFFFLJJFD()
	{
		return new GOMPKAKEGOL
		{
			LNCPGHKBIDB = new Vector2(-35f, -35f),
			IOAHDOMAJCD = new Vector2(450f, 450f),
			JEJNADDGAPN = string.Empty,
			HINKHPHGKJN = false,
			HILCOLJHMNG = 0.6f,
			EDLKPEIPPIG = 2.5f,
			DOLOKNHEMDK = 2.5f,
			MFBCNFCGABP = 1f
		};
	}

	private static string PNFMPOPOHPA(string IMBDBDFDNLH, string IIHMKDNGOAA, string BKOOHCAPHAE)
	{
		string text = (string.IsNullOrEmpty(IMBDBDFDNLH) ? BKOOHCAPHAE : IMBDBDFDNLH);
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		if (text.StartsWith("Assets/"))
		{
			if (!text.EndsWith(".png"))
			{
				return text + ".png";
			}
			return text;
		}
		if (!text.EndsWith(".png"))
		{
			return IIHMKDNGOAA + text + ".png";
		}
		return IIHMKDNGOAA + text;
	}

	private static void MJHJNHDEPBM(ref GOMPKAKEGOL OHOBGIGFMNL)
	{
		AFBOOGAAHOB pBKDJDIEMAG = LKPKEOCIFAI.PBKDJDIEMAG;
		if (pBKDJDIEMAG != null && !ONADOHNODHD.LHDEOFBIING(ref OHOBGIGFMNL, (float)pBKDJDIEMAG.EMOELKOFJHI, (float)pBKDJDIEMAG.HGEKOMKLHPE))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[PlayerDetailsMap] invalid zoom config: min={pBKDJDIEMAG.EMOELKOFJHI}, max={pBKDJDIEMAG.HGEKOMKLHPE}");
		}
	}

	private static bool HBMBNHIHLEF(string IMBDBDFDNLH, out Vector2 PLDNADKNAIA)
	{
		PLDNADKNAIA = Vector2.zero;
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return false;
		}
		string[] array = IMBDBDFDNLH.Split(',');
		if (array.Length < 2 || !float.TryParse(array[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || !float.TryParse(array[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[PlayerDetailsMap] invalid scene vector config: " + IMBDBDFDNLH);
			return false;
		}
		PLDNADKNAIA = new Vector2(result, result2);
		return true;
	}

	public static GOMPKAKEGOL JLMICOGNMBA()
	{
		ICCLKILKKGL iCCLKILKKGL = ICCLKILKKGL.IMEHFOJFKKB;
		uint pBKALMJHNED;
		if (iCCLKILKKGL.MLCCMEPDDGO != 0)
		{
			pBKALMJHNED = iCCLKILKKGL.MLCCMEPDDGO;
		}
		else
		{
			pBKALMJHNED = ((iCCLKILKKGL.FHBLCKGFABL != 0) ? iCCLKILKKGL.FHBLCKGFABL : iCCLKILKKGL.LHIGOHJEJPO);
		}
		return JLMICOGNMBA(pBKALMJHNED);
	}

	public static string OKBKOOIDHFD(string IMBDBDFDNLH)
	{
		if (string.IsNullOrEmpty(IMBDBDFDNLH))
		{
			return PNFMPOPOHPA(IMBDBDFDNLH, "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/", null);
		}
		if (HCPLKMLDHBB.TryGetValue(IMBDBDFDNLH, out var value))
		{
			return value;
		}
		string text = PNFMPOPOHPA(IMBDBDFDNLH, "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/MapIcon/", null);
		HCPLKMLDHBB.set_Item(IMBDBDFDNLH, text);
		return text;
	}
}
