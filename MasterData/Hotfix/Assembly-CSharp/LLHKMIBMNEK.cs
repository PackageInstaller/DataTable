using CommonFrameWork;
using LogEngine;
using TMPro;

public static class LLHKMIBMNEK
{
	private const string JEOFFGFOHPP = "NOTOSANSHANS-MEDIUM SDF Static";

	private const string AIKHLOIBJKA = "_UI/Fonts/";

	private static TMP_FontAsset MFOFKFNBFEJ;

	private static bool IDKBHPEJOML;

	public static TMP_FontAsset LDODPLIDHMB
	{
		get
		{
			if (MFOFKFNBFEJ != null)
			{
				return MFOFKFNBFEJ;
			}
			if (IDKBHPEJOML)
			{
				return null;
			}
			MFOFKFNBFEJ = JLMICOGNMBA();
			if (MFOFKFNBFEJ == null)
			{
				IDKBHPEJOML = true;
			}
			return MFOFKFNBFEJ;
		}
	}

	public static void KHHAIAPMDAF(TMP_Text EFAOABPGIJN)
	{
		if (!(EFAOABPGIJN == null))
		{
			TMP_FontAsset tMP_FontAsset = LDODPLIDHMB;
			if (tMP_FontAsset != null)
			{
				EFAOABPGIJN.font = tMP_FontAsset;
			}
		}
	}

	private static TMP_FontAsset JLMICOGNMBA()
	{
		string text = CGAEGMEJLKK();
		TMP_FontAsset tMP_FontAsset = HCNACLAIJAB(text);
		if (tMP_FontAsset != null)
		{
			return tMP_FontAsset;
		}
		string text2 = "Assets/_UI/Fonts/NOTOSANSHANS-MEDIUM SDF Static.asset";
		if (text2 != text)
		{
			tMP_FontAsset = HCNACLAIJAB(text2);
			if (tMP_FontAsset != null)
			{
				return tMP_FontAsset;
			}
		}
		LoggerHelper.Error("[CharacterTest] 取不到 UI 字体，文本不会出字形。试过 " + (string.IsNullOrEmpty(text) ? "(当前语种没配字体)" : text) + " / " + text2);
		return null;
	}

	private static string CGAEGMEJLKK()
	{
		ABAIDPCHJDJ iNDDMBILHMG = LNPJOBLDDJF.INDDMBILHMG;
		if (iNDDMBILHMG == null)
		{
			return null;
		}
		if (!iNDDMBILHMG.FCINAFGKPBI(out var OBNMBOEEIEP) || OBNMBOEEIEP == null)
		{
			return null;
		}
		if (!OBNMBOEEIEP.KILFFBEDJAC(ABAIDPCHJDJ.IGPHNBGIHAL.TextMeshPro, null, out var LJOKKHADJFE))
		{
			return null;
		}
		return LJOKKHADJFE;
	}

	private static TMP_FontAsset HCNACLAIJAB(string LJOKKHADJFE)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return null;
		}
		TMP_FontAsset tMP_FontAsset = Singleton<AHLDGDCHIPA>.Instance.MOHJAFJIHFL<TMP_FontAsset>(LJOKKHADJFE);
		if (tMP_FontAsset == null)
		{
			return null;
		}
		LoggerHelper.Info("[CharacterTest] UI 字体 = " + tMP_FontAsset.name + " ← " + LJOKKHADJFE);
		return tMP_FontAsset;
	}
}
