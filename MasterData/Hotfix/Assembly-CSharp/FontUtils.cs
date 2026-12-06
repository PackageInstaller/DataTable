using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using LogEngine;
using StaticTable;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class FontUtils
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct JNCPBGNMEFJ
	{
		public Text comp;

		public TextGenerator generator;

		public TextGenerationSettings settings;

		public Vector2 availableSize;

		public string str;
	}

	private static Dictionary<Type, LNPJOBLDDJF> LFPGNGBMJJH = new Dictionary<Type, LNPJOBLDDJF>();

	public static void NIJCKENBIHJ()
	{
		LNPJOBLDDJF.HBLIAAAFPEH();
	}

	[CompilerGenerated]
	internal static Vector2 DCLJBOGNFDJ(ref JNCPBGNMEFJ P_0)
	{
		Vector2 size = P_0.comp.rectTransform.rect.size;
		if (P_0.comp.TryGetComponent<LayoutElement>(out var component))
		{
			if (size.x <= 0f)
			{
				size.x = ((component.preferredWidth > 0f) ? component.preferredWidth : component.minWidth);
			}
			if (size.y <= 0f)
			{
				size.y = ((component.preferredHeight > 0f) ? component.preferredHeight : component.minHeight);
			}
		}
		return size;
	}

	private static LNPJOBLDDJF LFEHHPALJCG<T>(T IMBCFDACICP) where T : MaskableGraphic
	{
		if (LFPGNGBMJJH == null)
		{
			return null;
		}
		if (IMBCFDACICP is TMP_Text)
		{
			if (LFPGNGBMJJH.TryGetValue(typeof(TMP_Text), out var value))
			{
				return value;
			}
			DOIEBDCDKFD dOIEBDCDKFD = new DOIEBDCDKFD();
			LFPGNGBMJJH.Add(typeof(TMP_Text), dOIEBDCDKFD);
			return dOIEBDCDKFD;
		}
		if (IMBCFDACICP is Text)
		{
			if (LFPGNGBMJJH.TryGetValue(typeof(Text), out var value2))
			{
				return value2;
			}
			COKNMPDEGOO cOKNMPDEGOO = new COKNMPDEGOO();
			LFPGNGBMJJH.Add(typeof(Text), cOKNMPDEGOO);
			return cOKNMPDEGOO;
		}
		LoggerHelper.Error($"GetFontAdapter Error : {IMBCFDACICP.GetType()} 未实现");
		return null;
	}

	public static void CHCHKCKFPON()
	{
		LNPJOBLDDJF.INDDMBILHMG.BMFPGDGBFFM = false;
	}

	public static string NMBIHFAMAGG(Text EIKBPCDDPBM, string EFBNCCHMFCE)
	{
		JNCPBGNMEFJ jNCPBGNMEFJ = default;
		jNCPBGNMEFJ.comp = EIKBPCDDPBM;
		jNCPBGNMEFJ.str = EFBNCCHMFCE;
		if (string.IsNullOrEmpty(jNCPBGNMEFJ.str) || jNCPBGNMEFJ.comp == null || jNCPBGNMEFJ.comp.font == null)
		{
			return jNCPBGNMEFJ.str;
		}
		jNCPBGNMEFJ.availableSize = DCLJBOGNFDJ(ref jNCPBGNMEFJ);
		if (jNCPBGNMEFJ.availableSize.x <= 0f || jNCPBGNMEFJ.availableSize.y <= 0f)
		{
			Canvas.ForceUpdateCanvases();
			jNCPBGNMEFJ.comp.rectTransform.ForceUpdateRectTransforms();
			jNCPBGNMEFJ.availableSize = DCLJBOGNFDJ(ref jNCPBGNMEFJ);
		}
		if (jNCPBGNMEFJ.availableSize.x <= 0f || jNCPBGNMEFJ.availableSize.y <= 0f)
		{
			RectTransform rectTransform = jNCPBGNMEFJ.comp.rectTransform;
			while (rectTransform != null && rectTransform.GetComponent<Canvas>() == null)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
				rectTransform = rectTransform.parent as RectTransform;
			}
			Canvas.ForceUpdateCanvases();
			jNCPBGNMEFJ.comp.rectTransform.ForceUpdateRectTransforms();
			jNCPBGNMEFJ.availableSize = DCLJBOGNFDJ(ref jNCPBGNMEFJ);
		}
		if (jNCPBGNMEFJ.availableSize.x <= 0f || jNCPBGNMEFJ.availableSize.y <= 0f)
		{
			return jNCPBGNMEFJ.str;
		}
		jNCPBGNMEFJ.generator = new TextGenerator(jNCPBGNMEFJ.str.Length + "...".Length);
		jNCPBGNMEFJ.settings = jNCPBGNMEFJ.comp.GetGenerationSettings(jNCPBGNMEFJ.availableSize);
		jNCPBGNMEFJ.settings.verticalOverflow = VerticalWrapMode.Overflow;
		if (KPCJFJNALHB(jNCPBGNMEFJ.str, ref jNCPBGNMEFJ))
		{
			return jNCPBGNMEFJ.str;
		}
		int num = 0;
		int num2 = jNCPBGNMEFJ.str.Length;
		int aKIKAGOFIIE = 0;
		while (num <= num2)
		{
			int num3 = (num + num2) / 2;
			if (KPCJFJNALHB(IAEKPIGJPGN(num3, ref jNCPBGNMEFJ), ref jNCPBGNMEFJ))
			{
				aKIKAGOFIIE = num3;
				num = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return IAEKPIGJPGN(aKIKAGOFIIE, ref jNCPBGNMEFJ);
	}

	public static void TryChangeTMPTextToJPFont(TMP_Text tmp_text)
	{
		LFEHHPALJCG(tmp_text)?.IOHHOHOIOKO(tmp_text);
	}

	public static void OJEFODFLEEO()
	{
		LNPJOBLDDJF.INDDMBILHMG.PJPFOHOGEGG = LanguageDataManager.Instance.MNKEFIKDDBH.JIAKGHDBDDL;
		if (LNPJOBLDDJF.INDDMBILHMG.ELPPGBNJNGN == DMKMMCGGAKC.JA_JP || LNPJOBLDDJF.INDDMBILHMG.PJPFOHOGEGG)
		{
			LNPJOBLDDJF.INDDMBILHMG.BMFPGDGBFFM = true;
		}
		TMP_TextFontUtils.SetChangeToJpFont(LNPJOBLDDJF.INDDMBILHMG.BMFPGDGBFFM);
		TextFontUtils.SetChangeToJpFont(LNPJOBLDDJF.INDDMBILHMG.BMFPGDGBFFM);
	}

	[CompilerGenerated]
	internal static bool KPCJFJNALHB(string EFAOABPGIJN, ref JNCPBGNMEFJ P_1)
	{
		return P_1.generator.GetPreferredHeight(EFAOABPGIJN, P_1.settings) / P_1.comp.pixelsPerUnit <= P_1.availableSize.y + 0.01f;
	}

	[CompilerGenerated]
	internal static string IAEKPIGJPGN(int AKIKAGOFIIE, ref JNCPBGNMEFJ P_1)
	{
		int num = Mathf.Clamp(AKIKAGOFIIE, 0, P_1.str.Length);
		while (num > 0 && char.IsWhiteSpace(P_1.str.get_Chars(num - 1)))
		{
			num--;
		}
		return P_1.str.Substring(0, num) + "...";
	}

	public static void TryChangeTextFontToJP(Text text)
	{
		if (!(null == GameRoot.Instance) && !(text.GetComponent<IgnoreFontReplace>() != null))
		{
			LFEHHPALJCG(text)?.IOHHOHOIOKO(text);
		}
	}
}
