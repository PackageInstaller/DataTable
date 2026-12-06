using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DLCIDMEINPP
{
	[CompilerGenerated]
	private sealed class FGFHPFFILGC
	{
		public EJNIMGOPKGL weaponData;

		internal void IONALCKIEOG(GameObject o)
		{
			KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
			{
				EICKOKPLAJM = weaponData.IHCHOJFOAAJ,
				EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview
			});
		}

		public FGFHPFFILGC()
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

	public uint BJHIGAPDGBP;

	private Action<DLCIDMEINPP> AKGEKNHBLAG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Image JLAOPHIJGLJ;

	private GFButton NAOJFEMEPIJ;

	private RectTransform AKGOHGBGGEH;

	private RectTransform ICBEICABLIC;

	private GFButton NILJJOGEGOD;

	private RectTransform BLDJJFDKDJN;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(uint IHCHOJFOAAJ, Action<DLCIDMEINPP> FAPMMFAGJFE)
	{
		FGFHPFFILGC CS_0024_003C_003E8__locals4 = new FGFHPFFILGC();
		BJHIGAPDGBP = IHCHOJFOAAJ;
		CS_0024_003C_003E8__locals4.weaponData = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(IHCHOJFOAAJ);
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals4.weaponData.LOFOELMBDBM.EFBNCCHMFCE;
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.LHBOAKNAHIG(CS_0024_003C_003E8__locals4.weaponData.NOAHFPNCGBI);
		ICBEICABLIC.gameObject.KLCJCELOAKB(Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, BJHIGAPDGBP));
		AKGEKNHBLAG = FAPMMFAGJFE;
		MHCKECCEIAH.DCCGIKDBLPO(NILJJOGEGOD).onClick = FDLJOFLLPCM;
		MHCKECCEIAH.DCCGIKDBLPO(NAOJFEMEPIJ).onClick = (GameObject o) =>
		{
			KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
			{
				EICKOKPLAJM = CS_0024_003C_003E8__locals4.weaponData.IHCHOJFOAAJ,
				EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview
			});
		};
	}

	public void OCJHPGDFPFE(bool GFDABLKFBKG)
	{
		BLDJJFDKDJN.gameObject.KLCJCELOAKB(GFDABLKFBKG);
	}

	public DLCIDMEINPP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FDLJOFLLPCM(GameObject BPNAMLNEDMJ)
	{
		AKGEKNHBLAG(this);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		AKGOHGBGGEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Gray");
		ICBEICABLIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Get");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
	}
}
