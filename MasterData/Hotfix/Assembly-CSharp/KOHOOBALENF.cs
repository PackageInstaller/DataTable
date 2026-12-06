using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class KOHOOBALENF
{
	public enum JKGLACFEOHJ
	{
		Alert = 1,
		Armor,
		Cover,
		Ambush
	}

	public enum FAHGDFJGEMD
	{
		None,
		Info,
		Enhance
	}

	public static class NAMEBMBPBOC
	{
		public static Color PKJAFLNHDMA = OGHFECDKBND.JPDCCPKBBJJ("efefef");

		public static Color FLGJDBEJJJG = OGHFECDKBND.JPDCCPKBBJJ("f0af14");

		public static Color PFFBANLKLAO = OGHFECDKBND.JPDCCPKBBJJ("F26C1C");
	}

	public const int GMMEOMCAJIE = 4;

	[CompilerGenerated]
	private static uint AAHKHLOOHOA__BackingField;

	private static bool KJCNDNPGMLM;

	private static bool HCDKEKMLENA;

	private static Action HKAHEKBJCAI;

	private static Action ECEEOMFCHKE;

	public static uint NAJCLOELBKK
	{
		[CompilerGenerated]
		get
		{
			return AAHKHLOOHOA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AAHKHLOOHOA__BackingField = value;
		}
	}

	public static void FJNDJDPCFMI(Image PAAGKCEAOCH, uint INBEPFFJIJG, uint ECPEOJKNEBC, bool? JDBNPOCDIAA = true)
	{
		string arg = "";
		if (JDBNPOCDIAA == true)
		{
			arg = "_S";
		}
		if (INBEPFFJIJG == 0)
		{
			INBEPFFJIJG = 1u;
		}
		if (INBEPFFJIJG != 0)
		{
			PAAGKCEAOCH.sprite = APCFNMEIDEM.IEBFHBLONCB($"Img_BreakNum{INBEPFFJIJG}{arg}");
		}
		ANHHACKHMLD(PAAGKCEAOCH, INBEPFFJIJG, ECPEOJKNEBC, true);
	}

	public KOHOOBALENF()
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

	public static void EIAALJAAIPM()
	{
		Singleton<KELJMBAIJAC>.Instance.DLJCFKCDACF();
		Singleton<KELJMBAIJAC>.Instance.DHMKLAHFEDD();
	}

	public static void LAGECMBEDNN(bool HAGLNLAFGNA)
	{
		KJCNDNPGMLM = HAGLNLAFGNA;
	}

	public static void FMJCJPBJCNJ(Action JJKNCOLEFOO)
	{
		ECEEOMFCHKE = JJKNCOLEFOO;
	}

	public static void PKCEACICBCM(bool HAGLNLAFGNA)
	{
		HCDKEKMLENA = HAGLNLAFGNA;
	}

	public static void ANHHACKHMLD(Image PAAGKCEAOCH, uint INBEPFFJIJG, uint ECPEOJKNEBC, bool? JABLOIFHOPD = true)
	{
		float nCAKKBGLALN = PAAGKCEAOCH.color.a;
		if (INBEPFFJIJG >= ECPEOJKNEBC)
		{
			PAAGKCEAOCH.color = NAMEBMBPBOC.FLGJDBEJJJG;
			if (JABLOIFHOPD == true)
			{
				nCAKKBGLALN = 1f;
			}
		}
		else
		{
			PAAGKCEAOCH.color = NAMEBMBPBOC.PKJAFLNHDMA;
			if (JABLOIFHOPD == true)
			{
				nCAKKBGLALN = 0.66f;
			}
		}
		MHCKECCEIAH.DGGKOILCEBJ(PAAGKCEAOCH, nCAKKBGLALN);
	}

	public static void AOIBNDJLMPL(Action JJKNCOLEFOO)
	{
		HKAHEKBJCAI = JJKNCOLEFOO;
	}

	public static void BOALHPBAPIK()
	{
		Singleton<KELJMBAIJAC>.Instance.LIHEPEOLCDH(HKAHEKBJCAI);
		Singleton<KELJMBAIJAC>.Instance.ENOHOOMPAOA(ECEEOMFCHKE);
	}

	public static bool PMCLEDPIICK()
	{
		return KJCNDNPGMLM;
	}

	public static void LDKOOJIPNPH()
	{
		Singleton<KOOODOBOGBA>.Instance.OFGMEIJKOIF.JMALAHJDJCK(DOPNDNCHIAB: false);
		BarrackHelper.JPLAOKPLEJF.DEJNBOGKFLG();
		Singleton<KELJMBAIJAC>.Instance.LDKOOJIPNPH();
	}

	public static bool NNCJLKCEFKG()
	{
		return HCDKEKMLENA;
	}
}
