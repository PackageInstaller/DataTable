using System.Globalization;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public class BJELBPNBMGF
{
	public static Color PPPBNCAMGGN = new Color(147f / 255f, 225f / 255f, 1f, 1f);

	public static Color JPDCCPKBBJJ(string FIKLEEAPNAC, float APNACCEHGFB = 1f)
	{
		if (string.IsNullOrEmpty(FIKLEEAPNAC))
		{
			return default;
		}
		if (FIKLEEAPNAC.Length == 6)
		{
			if (int.TryParse(FIKLEEAPNAC, NumberStyles.AllowHexSpecifier, null, out var result))
			{
				Color result2 = JJMPAMDBMGH(result);
				result2.a = APNACCEHGFB;
				return result2;
			}
		}
		else if (FIKLEEAPNAC.Length == 8)
		{
			if (ColorUtility.TryParseHtmlString("#" + FIKLEEAPNAC, out var color))
			{
				return color;
			}
		}
		else
		{
			string[] array = FIKLEEAPNAC.Split(',');
			if (array.Length == 2 && array[0].Length == 6 && int.TryParse(FIKLEEAPNAC, NumberStyles.AllowHexSpecifier, null, out var result3))
			{
				Color result4 = JJMPAMDBMGH(result3);
				if (int.TryParse(array[1], out var result5))
				{
					result4.a = (float)result5 / 255f;
				}
				else
				{
					result4.a = APNACCEHGFB;
				}
				return result4;
			}
		}
		return default;
	}

	public static Color DGMJEHPLIAO(string FIKLEEAPNAC, char GMEKFGDINCK = ',', float BHCGKACPHII = 0f)
	{
		if (string.IsNullOrEmpty(FIKLEEAPNAC))
		{
			return Color.white;
		}
		string[] array = FIKLEEAPNAC.Split(GMEKFGDINCK);
		if (array.Length == 4)
		{
			Color color = new Color(float.Parse(array[0]) / 255f, float.Parse(array[1]) / 255f, float.Parse(array[2]) / 255f, float.Parse(array[3]) / 255f);
			if (BHCGKACPHII != 0f)
			{
				return color * Mathf.Pow(2f, BHCGKACPHII);
			}
			return color;
		}
		if (array.Length == 3)
		{
			Color color2 = new Color(float.Parse(array[0]) / 255f, float.Parse(array[1]) / 255f, float.Parse(array[2]) / 255f);
			if (BHCGKACPHII != 0f)
			{
				return color2 * Mathf.Pow(2f, BHCGKACPHII);
			}
			return color2;
		}
		return Color.white;
	}

	public static Color JJMPAMDBMGH(int IMHBJGAKCMJ)
	{
		float num = 255f;
		int num2 = 0xFF & IMHBJGAKCMJ;
		int num3 = 0xFF00 & IMHBJGAKCMJ;
		num3 >>= 8;
		return new Color((float)((0xFF0000 & IMHBJGAKCMJ) >> 16) / num, (float)num3 / num, (float)num2 / num, 1f);
	}

	public BJELBPNBMGF()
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

	public static Color OMLOMKCAHGO(int PMLLAOBEDGB, int ILNNHDBMNMF, int NECKPKCEBJM, int ACCGGGPIHAM, float BHCGKACPHII)
	{
		Color result = Color.HSVToRGB((float)PMLLAOBEDGB / 360f, (float)ILNNHDBMNMF / 100f, (float)NECKPKCEBJM / 100f);
		result *= Mathf.Pow(2f, BHCGKACPHII);
		result.a = (float)ACCGGGPIHAM / 100f;
		return result;
	}

	public static Color PBDNFGKKNGN()
	{
		return JPDCCPKBBJJ("FF5E41");
	}

	public static void LBBOEIIJKMO(Shadow GPGCNGMLJLF, string FIKLEEAPNAC)
	{
		if (!(GPGCNGMLJLF == null))
		{
			Color effectColor = JPDCCPKBBJJ(FIKLEEAPNAC, GPGCNGMLJLF.effectColor.a);
			GPGCNGMLJLF.effectColor = effectColor;
		}
	}

	public static void LBBOEIIJKMO(MaskableGraphic GMJCMGJNLKM, string FIKLEEAPNAC)
	{
		if (!(GMJCMGJNLKM == null))
		{
			Color color = JPDCCPKBBJJ(FIKLEEAPNAC, GMJCMGJNLKM.color.a);
			GMJCMGJNLKM.color = color;
		}
	}

	public static T HFDJAMHIMAA<T>(Transform LCHJEOPGGJH, string FAKOHCCECPH = "") where T : Component
	{
		T val = null;
		if (null == LCHJEOPGGJH)
		{
			LoggerHelper.Error("Can Not Give Null Panel! && Panel.name=" + LCHJEOPGGJH.ToString());
			return val;
		}
		Transform transform = ((!string.IsNullOrEmpty(FAKOHCCECPH)) ? LCHJEOPGGJH.Find(FAKOHCCECPH) : LCHJEOPGGJH);
		if (null == transform)
		{
			return val;
		}
		_ = val is Button;
		if ((bool)transform)
		{
			val = transform.GetComponent<T>();
		}
		if (null == val)
		{
			LoggerHelper.Error(transform.name + " UITool GetComponent \"" + typeof(T).Name + "\" is null path:" + FAKOHCCECPH);
		}
		return val;
	}
}
