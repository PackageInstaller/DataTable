using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using WXB;

public static class CKPHOEBPNLN
{
	public const int IGBHJDCPLKD = 320;

	public const int DNMIDLBOBFP = 320;

	private static readonly VertexHelper JEPKILDMEJB = new VertexHelper();

	private static Font BNMNMMHGAGP;

	[CompilerGenerated]
	private static Func<string, HFMKEFCNACE> GLDGPAOEOPF__BackingField;

	public static Func<string, Font> FLBDFHBDEFB = null;

	public static Func<string, Cartoon> ACNABBKLNBD = null;

	public static Action<List<Cartoon>> GFOOINOAFII = null;

	public static VertexHelper JJDLGHJLFBJ => JEPKILDMEJB;

	public static Func<string, HFMKEFCNACE> FHAJLBJHGID
	{
		[CompilerGenerated]
		private get
		{
			return GLDGPAOEOPF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			GLDGPAOEOPF__BackingField = value;
		}
	}

	public static Cartoon KACGDENFJDE(string LOFOELMBDBM)
	{
		if (ACNABBKLNBD == null)
		{
			return SymbolTextInit.KACGDENFJDE(LOFOELMBDBM);
		}
		return ACNABBKLNBD(LOFOELMBDBM);
	}

	public static void LNILLCFJMOJ(this GameObject PJIBLJBPEAO, GameObject IIFNEBFEMAN)
	{
		Transform transform = IIFNEBFEMAN.transform;
		transform.SetParent(PJIBLJBPEAO.transform);
		transform.localScale = Vector3.one;
		transform.localPosition = Vector3.zero;
		transform.localEulerAngles = Vector3.zero;
		IIFNEBFEMAN.layer = PJIBLJBPEAO.layer;
	}

	public static Font BNDBFIFPFAM()
	{
		if (BNMNMMHGAGP == null)
		{
			BNMNMMHGAGP = UnityEngine.Object.FindObjectOfType<Font>();
		}
		return BNMNMMHGAGP;
	}

	public static Font BDLOLCOEHLF(string LOFOELMBDBM)
	{
		if (FLBDFHBDEFB == null && SymbolTextInit.BDLOLCOEHLF(LOFOELMBDBM) == null)
		{
			return BNMNMMHGAGP;
		}
		return FLBDFHBDEFB(LOFOELMBDBM);
	}

	public static HFMKEFCNACE CBCCOEEJCOB(string LOFOELMBDBM)
	{
		if (FHAJLBJHGID == null)
		{
			return SymbolTextInit.CBCCOEEJCOB(LOFOELMBDBM);
		}
		return FHAJLBJHGID(LOFOELMBDBM);
	}

	public static Color NCMCPCFJCLF(string EFAOABPGIJN, int MKEMAJFGGCH)
	{
		int num = (JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH)) << 4) | JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 1));
		int num2 = (JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 2)) << 4) | JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 3));
		int num3 = (JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 4)) << 4) | JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 5));
		float num4 = 1f / 255f;
		return new Color(num4 * (float)num, num4 * (float)num2, num4 * (float)num3);
	}

	public static void BGEOHDGJPOC(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(ushort)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static T LNILLCFJMOJ<T>(this GameObject PJIBLJBPEAO) where T : MonoBehaviour
	{
		GameObject gameObject = new GameObject();
		T result = gameObject.AddComponent<T>();
		PJIBLJBPEAO.LNILLCFJMOJ(gameObject);
		return result;
	}

	public static bool BCPJEEBHFKL(string EFAOABPGIJN, int MKEMAJFGGCH, out Color DEMILDDLMBN)
	{
		try
		{
			DEMILDDLMBN = Color.white;
			int num = EFAOABPGIJN.Length - MKEMAJFGGCH;
			if (num >= 8)
			{
				DEMILDDLMBN = DAENNDPFEII(EFAOABPGIJN, MKEMAJFGGCH);
				return true;
			}
			if (num >= 6)
			{
				DEMILDDLMBN = NCMCPCFJCLF(EFAOABPGIJN, MKEMAJFGGCH);
				return true;
			}
		}
		catch (Exception exception)
		{
			DEMILDDLMBN = Color.white;
			Debug.LogException(exception);
		}
		return false;
	}

	public static Color GOBBEAMMIJA(string EFAOABPGIJN, ref int IMIFAOAAMOG, Color LENFBFEPAEK)
	{
		if (IMIFAOAAMOG >= EFAOABPGIJN.Length - 1)
		{
			return LENFBFEPAEK;
		}
		if (EFAOABPGIJN.get_Chars(IMIFAOAAMOG + 1) == '[')
		{
			int num = EFAOABPGIJN.IndexOf(']', IMIFAOAAMOG + 1);
			if (num != -1)
			{
				string lOFOELMBDBM = EFAOABPGIJN.Substring(IMIFAOAAMOG + 2, num - IMIFAOAAMOG - 2);
				IMIFAOAAMOG = num + 1;
				return NFJHHOANPJN.GMBACJEEACH(lOFOELMBDBM, LENFBFEPAEK);
			}
			IMIFAOAAMOG++;
			return LENFBFEPAEK;
		}
		int startIndex = ++IMIFAOAAMOG;
		int i = 0;
		for (int length = EFAOABPGIJN.Length; length > IMIFAOAAMOG + i && OJOEKFNJFHP(EFAOABPGIJN.get_Chars(IMIFAOAAMOG + i)) && i < 8; i++)
		{
		}
		if (BCPJEEBHFKL(EFAOABPGIJN.Substring(startIndex, i), 0, out var DEMILDDLMBN))
		{
			IMIFAOAAMOG += i;
			return DEMILDDLMBN;
		}
		IMIFAOAAMOG += i;
		return LENFBFEPAEK;
	}

	public static void ICBNGGBGDEC(List<Cartoon> GBDMHJNMMIK)
	{
		if (GFOOINOAFII == null)
		{
			SymbolTextInit.CKAJOMMBKGK(GBDMHJNMMIK);
		}
		else
		{
			GFOOINOAFII(GBDMHJNMMIK);
		}
	}

	public static void LKNHNFEEECJ(ref Vector2 HIBJHKBGELE, float KLCPEBDGJAM)
	{
		HIBJHKBGELE.y += KLCPEBDGJAM;
	}

	public static void EBAIOKLLAIJ(ref Vector2 HIBJHKBGELE, float KLCPEBDGJAM)
	{
		HIBJHKBGELE.y = KLCPEBDGJAM - HIBJHKBGELE.y;
	}

	public static Color GOBBEAMMIJA(string EFAOABPGIJN, Color LENFBFEPAEK)
	{
		int IMIFAOAAMOG = 0;
		return GOBBEAMMIJA(EFAOABPGIJN, ref IMIFAOAAMOG, LENFBFEPAEK);
	}

	public static void CPAPCLOMCNF(VertexHelper IMKMEEMFBJP, Vector2 GFHFCBKAKOG, Vector2 GOKNMDIDKNB, float FGCMPAFPBJP, float KLCPEBDGJAM, Color DEMILDDLMBN)
	{
		Vector2 vector = new Vector2(GFHFCBKAKOG.x, GFHFCBKAKOG.y);
		int currentVertCount = IMKMEEMFBJP.currentVertCount;
		IMKMEEMFBJP.AddVert(vector, DEMILDDLMBN, GOKNMDIDKNB);
		IMKMEEMFBJP.AddVert(new Vector3(vector.x + FGCMPAFPBJP, vector.y, 0f), DEMILDDLMBN, GOKNMDIDKNB);
		IMKMEEMFBJP.AddVert(new Vector3(vector.x + FGCMPAFPBJP, vector.y - KLCPEBDGJAM, 0f), DEMILDDLMBN, GOKNMDIDKNB);
		IMKMEEMFBJP.AddVert(new Vector3(vector.x, vector.y - KLCPEBDGJAM, 0f), DEMILDDLMBN, GOKNMDIDKNB);
		IMKMEEMFBJP.AddTriangle(currentVertCount, currentVertCount + 1, currentVertCount + 2);
		IMKMEEMFBJP.AddTriangle(currentVertCount + 2, currentVertCount + 3, currentVertCount);
	}

	public static Color BCPJEEBHFKL(string EFAOABPGIJN, int MKEMAJFGGCH, Color PCCNBOMEOJM)
	{
		if (BCPJEEBHFKL(EFAOABPGIJN, MKEMAJFGGCH, out var DEMILDDLMBN))
		{
			return DEMILDDLMBN;
		}
		return PCCNBOMEOJM;
	}

	public static Font DCMBHDKHEDH(string EFAOABPGIJN, ref int IMIFAOAAMOG)
	{
		int length = EFAOABPGIJN.Length;
		string text = "";
		while (length > IMIFAOAAMOG && text.Length < 10)
		{
			text += EFAOABPGIJN.get_Chars(IMIFAOAAMOG);
			IMIFAOAAMOG++;
		}
		Font result = null;
		while (text.Length != 0 && !((result = BDLOLCOEHLF(text)) != null))
		{
			text = text.Remove(text.Length - 1, 1);
			IMIFAOAAMOG--;
		}
		return result;
	}

	public static bool MHGOINBGBPF(RectTransform EMPCCEBJCLI, Vector2 HOCCILHDMBC, Camera FIDKFDAAMKD, out Vector2 HLGOMBEFJGN)
	{
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(EMPCCEBJCLI, HOCCILHDMBC, FIDKFDAAMKD, out HLGOMBEFJGN))
		{
			return false;
		}
		EBAIOKLLAIJ(ref HLGOMBEFJGN, EMPCCEBJCLI.rect.height);
		return true;
	}

	public static void LDAPGFBOLKG(RectTransform IIFNEBFEMAN, Vector2 MKEMAJFGGCH)
	{
		RectTransform rectTransform = IIFNEBFEMAN.parent as RectTransform;
		if (!(rectTransform == null))
		{
			IIFNEBFEMAN.pivot = rectTransform.pivot;
			IIFNEBFEMAN.anchorMin = Vector2.zero;
			IIFNEBFEMAN.anchorMax = Vector2.one;
			IIFNEBFEMAN.offsetMax = Vector2.zero;
			IIFNEBFEMAN.offsetMin = Vector2.zero;
			IIFNEBFEMAN.localPosition = MKEMAJFGGCH;
			IIFNEBFEMAN.localScale = Vector3.one;
			IIFNEBFEMAN.localEulerAngles = Vector3.zero;
		}
	}

	public static bool OJOEKFNJFHP(char EPCMFJADIGC)
	{
		if ((EPCMFJADIGC >= '0' && EPCMFJADIGC <= '9') || (EPCMFJADIGC >= 'a' && EPCMFJADIGC <= 'f') || (EPCMFJADIGC >= 'A' && EPCMFJADIGC <= 'F'))
		{
			return true;
		}
		return false;
	}

	public static int FNOHIMNBLKA(string EFBNCCHMFCE, int FOFNMIKLIDG)
	{
		int result = 0;
		if (!int.TryParse(EFBNCCHMFCE, out result))
		{
			return FOFNMIKLIDG;
		}
		return result;
	}

	public static int JPHFBBDMMIG(char MCALJHENBFF)
	{
		switch (MCALJHENBFF)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		case 'A':
		case 'a':
			return 10;
		case 'B':
		case 'b':
			return 11;
		case 'C':
		case 'c':
			return 12;
		case 'D':
		case 'd':
			return 13;
		case 'E':
		case 'e':
			return 14;
		case 'F':
		case 'f':
			return 15;
		default:
			return 15;
		}
	}

	public static float GNPDEPECEHD(string EFBNCCHMFCE, float FOFNMIKLIDG)
	{
		float result = 0f;
		if (!float.TryParse(EFBNCCHMFCE, out result))
		{
			return FOFNMIKLIDG;
		}
		return result;
	}

	public static Color DAENNDPFEII(string EFAOABPGIJN, int MKEMAJFGGCH)
	{
		int num = (JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH)) << 4) | JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 1));
		int num2 = (JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 2)) << 4) | JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 3));
		int num3 = (JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 4)) << 4) | JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 5));
		int num4 = (JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 6)) << 4) | JPHFBBDMMIG(EFAOABPGIJN.get_Chars(MKEMAJFGGCH + 7));
		float num5 = 1f / 255f;
		return new Color(num5 * (float)num, num5 * (float)num2, num5 * (float)num3, num5 * (float)num4);
	}
}
