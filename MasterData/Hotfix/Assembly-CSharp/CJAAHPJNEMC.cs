using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CJAAHPJNEMC
{
	[CompilerGenerated]
	private sealed class CGGFFKAJNPH
	{
		public CJAAHPJNEMC _003C_003E4__this;

		public Action<CJAAHPJNEMC> clickCallback;

		internal void IONALCKIEOG(GameObject o)
		{
			_003C_003E4__this.OCJHPGDFPFE(JGOFOKFGDKI: true);
			clickCallback?.Invoke(_003C_003E4__this);
		}

		public CGGFFKAJNPH()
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
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OHDCOJBEFMG;

	private Image LMOJAIEHJMC;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	[CompilerGenerated]
	private HAGGHLOIKAA.EDPKOOLBHFE JLDOGLJKCON__BackingField;

	public HAGGHLOIKAA.EDPKOOLBHFE BBIDNFILIII
	{
		[CompilerGenerated]
		get
		{
			return JLDOGLJKCON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JLDOGLJKCON__BackingField = value;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OHDCOJBEFMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESPlayerQuestTypeTabItem");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}

	public CJAAHPJNEMC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private static string GAKBLIBPPBO(HAGGHLOIKAA.EDPKOOLBHFE ECHFDOODHNN)
	{
		return ECHFDOODHNN switch
		{
			HAGGHLOIKAA.EDPKOOLBHFE.Acceptable => "Img_ESQuest_Type_2", 
			HAGGHLOIKAA.EDPKOOLBHFE.InProgress => "Img_ESQuest_Type_3", 
			_ => string.Empty, 
		};
	}

	public void OCJHPGDFPFE(bool JGOFOKFGDKI)
	{
		OHDCOJBEFMG.interactable = !JGOFOKFGDKI;
	}

	public void PKBKGFGNFBL(HAGGHLOIKAA.EDPKOOLBHFE ECHFDOODHNN, bool IEDFNEGOLPB, Action<CJAAHPJNEMC> OBCBPFPFOEO)
	{
		CGGFFKAJNPH CS_0024_003C_003E8__locals5 = new CGGFFKAJNPH();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.clickCallback = OBCBPFPFOEO;
		BBIDNFILIII = ECHFDOODHNN;
		DCLHIBHKHKB.text = ((ECHFDOODHNN == HAGGHLOIKAA.EDPKOOLBHFE.Acceptable) ? HOMJKCMHFCE.OEFJKLGKDEC(2007046) : HOMJKCMHFCE.OEFJKLGKDEC(2007047));
		LMOJAIEHJMC.NOKAKOLECDM(APCFNMEIDEM.EBHDBNMGPPG(GAKBLIBPPBO(ECHFDOODHNN)));
		HDNOCBKKKCH.KJKHOEOBEPE(IEDFNEGOLPB);
		MHCKECCEIAH.DCCGIKDBLPO(OHDCOJBEFMG).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.OCJHPGDFPFE(JGOFOKFGDKI: true);
			CS_0024_003C_003E8__locals5.clickCallback?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this);
		};
	}
}
