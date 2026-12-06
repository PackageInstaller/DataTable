using System.Linq;
using DG.Tweening;
using UnityEngine;

public static class GCFILGHFDMN
{
	private static readonly string DKLAAOENEIP = "_CHARACTER_EFFECT";

	private static readonly int MHHNBAJHCKH = Shader.PropertyToID("_DissolveIntensity");

	private static readonly int GAAINAJGICE = Shader.PropertyToID("_DissolveTex");

	private static readonly int ABBCFKHHLFL = Shader.PropertyToID("_DissolveTex_ST");

	private static readonly int CHHDKHDOPFH = Shader.PropertyToID("_EnableHolographicScanline");

	private static readonly int PJACJBEBHAO = Shader.PropertyToID("_HolographicIntensity");

	private static readonly int LKIECGIPCFD = Shader.PropertyToID("_HolographicColor");

	private static readonly int AHDAEGMDKAI = Shader.PropertyToID("_HolographicWidth");

	private static readonly int DNJBLHBBCCF = Shader.PropertyToID("_MainColor");

	public static readonly string CLIPEGCPBFC = "eyenewadd";

	private static readonly int JENGNHOKHND = Shader.PropertyToID("_ConcealLerp");

	private static readonly int EFAFCLICACD = Shader.PropertyToID("_Tutorial");

	private static readonly int ABDHDGBEMFI = Shader.PropertyToID("_TutorialColor");

	private static readonly int OIHEGNIOCJL = Shader.PropertyToID("_OutlineColor");

	private static readonly int NIJCDPEPLPM = Shader.PropertyToID("_OutlineWidth");

	private static readonly int MPFPJDJPDHJ = Shader.PropertyToID("_FinalTint");

	private static readonly int MFPPKEAJOEF = Shader.PropertyToID("_OnHitColor");

	public static void HPAFEHIIFFH(Material GBHHJDCNCLH, float BHCGKACPHII)
	{
		GBHHJDCNCLH.SetFloat(PJACJBEBHAO, BHCGKACPHII);
	}

	public static void GLGNLIEPAEE(Material GBHHJDCNCLH, bool FHPFHBGAHFB, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			FAACJNEEKPB.FBODMJNGBKK(GBHHJDCNCLH, "holographic", FHPFHBGAHFB);
			NBCHAINHJON(GBHHJDCNCLH);
		}
		else
		{
			string dKHGBAMAFGN = CCHDKJGJAFE(GBHHJDCNCLH.name);
			FAACJNEEKPB.FBODMJNGBKK(GBHHJDCNCLH, dKHGBAMAFGN, FHPFHBGAHFB);
			GACAJENNBML(GBHHJDCNCLH);
		}
	}

	public static void FPOOEBMHDEL(Material GBHHJDCNCLH, Color LNNMEEKNGNH, float BHCGKACPHII)
	{
		if (CCHDKJGJAFE(GBHHJDCNCLH.name) == CLIPEGCPBFC)
		{
			Color value = Color.Lerp(LNNMEEKNGNH, new Color(0f, 0f, 0f, LNNMEEKNGNH.a), Mathf.Clamp01(BHCGKACPHII));
			GBHHJDCNCLH.SetColor(DNJBLHBBCCF, value);
		}
	}

	public static void KDJHMOOBFOD(Material GBHHJDCNCLH, bool FHPFHBGAHFB, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			FAACJNEEKPB.FBODMJNGBKK(GBHHJDCNCLH, "dissolve", FHPFHBGAHFB);
			NBCHAINHJON(GBHHJDCNCLH);
		}
		else
		{
			string dKHGBAMAFGN = CCHDKJGJAFE(GBHHJDCNCLH.name);
			FAACJNEEKPB.FBODMJNGBKK(GBHHJDCNCLH, dKHGBAMAFGN, FHPFHBGAHFB);
			GACAJENNBML(GBHHJDCNCLH);
		}
	}

	public static void IJFHAOLGLMI(Material GBHHJDCNCLH, Color DEMILDDLMBN, Color EOGEDDFNELD, float JFNOPJALJEH, out Color IHBJJEHFHHC, out float EMOKCGOMDDN)
	{
		IHBJJEHFHHC = GBHHJDCNCLH.GetColor(OIHEGNIOCJL);
		EMOKCGOMDDN = GBHHJDCNCLH.GetFloat(NIJCDPEPLPM);
		GBHHJDCNCLH.SetColor(ABDHDGBEMFI, DEMILDDLMBN);
		GBHHJDCNCLH.SetColor(OIHEGNIOCJL, EOGEDDFNELD);
		GBHHJDCNCLH.SetFloat(NIJCDPEPLPM, JFNOPJALJEH);
	}

	public static bool DPNEOEOJADF(Material GBHHJDCNCLH, out Color DEMILDDLMBN)
	{
		if (CCHDKJGJAFE(GBHHJDCNCLH.name) == CLIPEGCPBFC)
		{
			DEMILDDLMBN = GBHHJDCNCLH.GetColor(DNJBLHBBCCF);
			return true;
		}
		DEMILDDLMBN = Color.white;
		return false;
	}

	public static void GACAJENNBML(Material GBHHJDCNCLH)
	{
		GBHHJDCNCLH.DisableKeyword(DKLAAOENEIP);
	}

	public static void LIGFHHIOPEO(Material GBHHJDCNCLH, Color DEMILDDLMBN)
	{
		GBHHJDCNCLH.SetColor(MFPPKEAJOEF, DEMILDDLMBN);
	}

	public static void NBCHAINHJON(Material GBHHJDCNCLH)
	{
		GBHHJDCNCLH.EnableKeyword(DKLAAOENEIP);
	}

	public static void OMIFMFAADOA(Material GBHHJDCNCLH, bool FHPFHBGAHFB, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			FAACJNEEKPB.FBODMJNGBKK(GBHHJDCNCLH, "tutorial", FHPFHBGAHFB);
			GBHHJDCNCLH.SetFloat(EFAFCLICACD, 1f);
			NBCHAINHJON(GBHHJDCNCLH);
		}
		else
		{
			GBHHJDCNCLH.SetFloat(EFAFCLICACD, 0f);
			GBHHJDCNCLH.SetFloat("_StencilRefC", 207f);
			string dKHGBAMAFGN = CCHDKJGJAFE(GBHHJDCNCLH.name);
			FAACJNEEKPB.FBODMJNGBKK(GBHHJDCNCLH, dKHGBAMAFGN, FHPFHBGAHFB);
			GACAJENNBML(GBHHJDCNCLH);
		}
	}

	public static void GKIGCMNOPFK(Material GBHHJDCNCLH, float HNCOOLDLPDC)
	{
		GBHHJDCNCLH.SetFloat(JENGNHOKHND, HNCOOLDLPDC);
	}

	public static void HOBNGCJPKFP(Material GBHHJDCNCLH, Vector2 KKBEHPNKOGD, Vector2 MKEMAJFGGCH)
	{
		GBHHJDCNCLH.SetVector(ABBCFKHHLFL, new Vector4(KKBEHPNKOGD.x, KKBEHPNKOGD.y, MKEMAJFGGCH.x, MKEMAJFGGCH.y));
	}

	public static void HHBCGEAPHLP(Material GBHHJDCNCLH, bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			NBCHAINHJON(GBHHJDCNCLH);
		}
		else
		{
			GACAJENNBML(GBHHJDCNCLH);
		}
	}

	public static Tweener EDOJJKACDAO(Material GBHHJDCNCLH, Color DEMILDDLMBN, float MKLGCENPBKL)
	{
		return GBHHJDCNCLH.DOColor(DEMILDDLMBN, MPFPJDJPDHJ, MKLGCENPBKL);
	}

	public static void NJMNEIHBOFB(Material GBHHJDCNCLH)
	{
		if (CCHDKJGJAFE(GBHHJDCNCLH.name) == CLIPEGCPBFC)
		{
			GBHHJDCNCLH.SetColor(DNJBLHBBCCF, Color.white);
		}
	}

	private static string CCHDKJGJAFE(string LOFOELMBDBM)
	{
		return LOFOELMBDBM.Split(FOLNGIKNDAM.LBPMBKDOPID).Last().Split(FOLNGIKNDAM.IHMGJIJCMDE)[0];
	}

	public static void PEODIDDFLHG(Material GBHHJDCNCLH, bool FHPFHBGAHFB, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB)
		{
			FAACJNEEKPB.FBODMJNGBKK(GBHHJDCNCLH, "conceal", FHPFHBGAHFB);
			NBCHAINHJON(GBHHJDCNCLH);
		}
		else
		{
			string dKHGBAMAFGN = CCHDKJGJAFE(GBHHJDCNCLH.name);
			FAACJNEEKPB.FBODMJNGBKK(GBHHJDCNCLH, dKHGBAMAFGN, FHPFHBGAHFB);
			GACAJENNBML(GBHHJDCNCLH);
		}
	}

	public static void ONLKDEBNODL(Material GBHHJDCNCLH, float HNCOOLDLPDC)
	{
		GBHHJDCNCLH.SetFloat(MHHNBAJHCKH, HNCOOLDLPDC);
	}

	public static void IABOOAMNHFC(Material GBHHJDCNCLH, float FGCMPAFPBJP)
	{
		GBHHJDCNCLH.SetFloat(AHDAEGMDKAI, FGCMPAFPBJP);
	}

	public static void KFDOOBPJEHC(Material GBHHJDCNCLH, bool DOPNDNCHIAB)
	{
		GBHHJDCNCLH.SetFloat(CHHDKHDOPFH, DOPNDNCHIAB ? 1 : 0);
	}

	public static void JJJIGCDEING(Material GBHHJDCNCLH, Texture DILMMFILMGH)
	{
		GBHHJDCNCLH.SetTexture(GAAINAJGICE, DILMMFILMGH);
	}

	public static void ACADNFGLFPG(Material GBHHJDCNCLH, Color DEMILDDLMBN)
	{
		GBHHJDCNCLH.SetColor(MPFPJDJPDHJ, DEMILDDLMBN);
	}

	public static void LPFOILBJLOJ(Material GBHHJDCNCLH, Color DEMILDDLMBN)
	{
		GBHHJDCNCLH.SetColor(LKIECGIPCFD, DEMILDDLMBN);
	}
}
