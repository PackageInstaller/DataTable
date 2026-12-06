using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CBPPGMKMJIE
{
	[CompilerGenerated]
	private sealed class PBGJHOCMEJM
	{
		public Action<EBOAPJKHDLL> onClick;

		public EBOAPJKHDLL departType;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke(departType);
		}

		public PBGJHOCMEJM()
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

	public const string LAMEDMDGHLO = "UIRes/Atlas/ES/Science/Icon_EsTechEnum_{0}";

	[CompilerGenerated]
	private EBOAPJKHDLL FGKLNONNLFG__BackingField;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private GFButton DLABHGPLGHB;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HDNOCBKKKCH;

	private Text DCLHIBHKHKB;

	public EBOAPJKHDLL GDJJFDDDKFC
	{
		[CompilerGenerated]
		get
		{
			return FGKLNONNLFG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FGKLNONNLFG__BackingField = value;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		DLABHGPLGHB.interactable = !AEGBDPPNNHC;
	}

	public CBPPGMKMJIE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(EBOAPJKHDLL GGACIOJMJKF, Action<EBOAPJKHDLL> FAPMMFAGJFE)
	{
		PBGJHOCMEJM CS_0024_003C_003E8__locals7 = new PBGJHOCMEJM();
		CS_0024_003C_003E8__locals7.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals7.departType = GGACIOJMJKF;
		GDJJFDDDKFC = CS_0024_003C_003E8__locals7.departType;
		if (DCLHIBHKHKB != null)
		{
			DCLHIBHKHKB.text = PDJCJKCBEOC.CLIAKGFMLPI(CS_0024_003C_003E8__locals7.departType);
		}
		if (GCLAMIDCKEG != null)
		{
			GCLAMIDCKEG.NOKAKOLECDM(APCFNMEIDEM.OOIALDOLBOF($"UIRes/Atlas/ES/Science/Icon_EsTechEnum_{(int)CS_0024_003C_003E8__locals7.departType}"));
		}
		MHCKECCEIAH.DCCGIKDBLPO(DLABHGPLGHB).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals7.onClick?.Invoke(CS_0024_003C_003E8__locals7.departType);
		};
		JMIMJLGFKGJ();
	}

	public void JMIMJLGFKGJ()
	{
		bool jLDANEKNAAH = PDJCJKCBEOC.PFJDJMLOMPG((uint)GDJJFDDDKFC);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
		HCCCMKBBEIF.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DLABHGPLGHB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ESScienceInfoTabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
	}
}
