using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class HGHFPBKMEDA
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct GILPPFNPPPK
	{
		public Font font;

		public int fontSize;

		public Text textComp;
	}

	private string NFBKDIADKBK;

	private ELFHGMIKNKC LIEFEGNHKFJ;

	private Text EFAOABPGIJN;

	private void KHHAIAPMDAF()
	{
		if (!(EFAOABPGIJN == null))
		{
			EFAOABPGIJN.text = KKBLKNFHPLO(EFAOABPGIJN, NFBKDIADKBK);
		}
	}

	public HGHFPBKMEDA()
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

	public void FEFCMDCNIAL(Text BBLLPDPGICL, string LOFOELMBDBM)
	{
		EFAOABPGIJN = BBLLPDPGICL;
		NFBKDIADKBK = LOFOELMBDBM ?? string.Empty;
		KHHAIAPMDAF();
		LIEFEGNHKFJ?.OFCHJEBIIKP();
		LIEFEGNHKFJ = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object NAPOICNDPCB) =>
		{
			LIEFEGNHKFJ = null;
			KHHAIAPMDAF();
		});
	}

	[CompilerGenerated]
	internal static float GLGLDBMAHLG(string FCMKJABEDAA, ref GILPPFNPPPK P_1)
	{
		P_1.font.RequestCharactersInTexture(FCMKJABEDAA, P_1.fontSize, P_1.textComp.fontStyle);
		float num = 0f;
		for (int i = 0; i < FCMKJABEDAA.Length; i++)
		{
			char ch = FCMKJABEDAA.get_Chars(i);
			if (P_1.font.GetCharacterInfo(ch, out var info, P_1.fontSize))
			{
				num += (float)info.advance;
			}
		}
		return num;
	}

	public static string KKBLKNFHPLO(Text BBLLPDPGICL, string EFBNCCHMFCE)
	{
		GILPPFNPPPK gILPPFNPPPK = default;
		gILPPFNPPPK.textComp = BBLLPDPGICL;
		if (string.IsNullOrEmpty(EFBNCCHMFCE) || gILPPFNPPPK.textComp == null)
		{
			return EFBNCCHMFCE ?? string.Empty;
		}
		gILPPFNPPPK.font = gILPPFNPPPK.textComp.font;
		gILPPFNPPPK.fontSize = gILPPFNPPPK.textComp.fontSize;
		if (gILPPFNPPPK.font == null)
		{
			return EFBNCCHMFCE;
		}
		float num = gILPPFNPPPK.textComp.rectTransform.rect.width;
		LayoutElement component = gILPPFNPPPK.textComp.GetComponent<LayoutElement>();
		if (component != null && component.minWidth > 0f)
		{
			num = component.minWidth;
		}
		if (num <= 0f)
		{
			return EFBNCCHMFCE;
		}
		if (GLGLDBMAHLG(EFBNCCHMFCE, ref gILPPFNPPPK) <= num)
		{
			return EFBNCCHMFCE;
		}
		float num2 = GLGLDBMAHLG("...", ref gILPPFNPPPK);
		int num3 = 0;
		int num4 = EFBNCCHMFCE.Length;
		int num5 = 0;
		while (num3 <= num4)
		{
			int num6 = (num3 + num4) / 2;
			if (GLGLDBMAHLG(EFBNCCHMFCE.Substring(0, num6), ref gILPPFNPPPK) + num2 <= num)
			{
				num5 = num6;
				num3 = num6 + 1;
			}
			else
			{
				num4 = num6 - 1;
			}
		}
		if (num5 > 0)
		{
			return EFBNCCHMFCE.Substring(0, num5) + "...";
		}
		return "...";
	}

	[CompilerGenerated]
	private void CIBMIAFDMIJ(object NAPOICNDPCB)
	{
		LIEFEGNHKFJ = null;
		KHHAIAPMDAF();
	}

	public void GCOIBHGFMOC()
	{
		LIEFEGNHKFJ?.OFCHJEBIIKP();
		LIEFEGNHKFJ = null;
	}
}
