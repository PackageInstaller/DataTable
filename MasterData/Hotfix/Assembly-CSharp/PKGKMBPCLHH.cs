using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PKGKMBPCLHH
{
	[CompilerGenerated]
	private sealed class MDDHNEHLHEI
	{
		public Action<PKGKMBPCLHH> callback;

		public PKGKMBPCLHH _003C_003E4__this;

		public MDDHNEHLHEI()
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

		internal void IONALCKIEOG(GameObject go)
		{
			if (callback != null)
			{
				callback(_003C_003E4__this);
			}
		}
	}

	public TextImgColor CGLDLFIDOID;

	public Color EEDAHEGMBGH;

	public Color BFEFHCALIDK;

	public Color FLBIDMJPGJM;

	public Color GJPNIBLNKPA;

	public int IHCHOJFOAAJ;

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public RectTransform BLDJJFDKDJN;

	public Image GBPKIOJKBPO;

	public Text DCLHIBHKHKB;

	public GFButton IBLKJPFNKJE;

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(MIPGMOJKKFA.GJLHJGOCJNJ DMLAAAJAFLL, Action<PKGKMBPCLHH> JJKNCOLEFOO)
	{
		MDDHNEHLHEI CS_0024_003C_003E8__locals5 = new MDDHNEHLHEI();
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		IHCHOJFOAAJ = DMLAAAJAFLL.IHCHOJFOAAJ;
		DCLHIBHKHKB.text = DMLAAAJAFLL.LOFOELMBDBM;
		MHCKECCEIAH.DCCGIKDBLPO(IBLKJPFNKJE).onClick = (GameObject go) =>
		{
			if (CS_0024_003C_003E8__locals5.callback != null)
			{
				CS_0024_003C_003E8__locals5.callback(CS_0024_003C_003E8__locals5._003C_003E4__this);
			}
		};
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		if (AEGBDPPNNHC)
		{
			GBPKIOJKBPO.color = GJPNIBLNKPA;
			DCLHIBHKHKB.color = BFEFHCALIDK;
			BLDJJFDKDJN.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			GBPKIOJKBPO.color = FLBIDMJPGJM;
			DCLHIBHKHKB.color = EEDAHEGMBGH;
			BLDJJFDKDJN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public PKGKMBPCLHH(Transform NMMILDIJDLE)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComSettingDropDownItemV2.prefab", MOAEJIFDJCF: false));
		if (NMMILDIJDLE != null)
		{
			gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		}
		CABFAEFNFJI(gameObject.transform);
		CGLDLFIDOID = gameObject.GetComponent<TextImgColor>();
		EEDAHEGMBGH = CGLDLFIDOID.BeforeSelected;
		BFEFHCALIDK = CGLDLFIDOID.AfterSelected;
		FLBIDMJPGJM = CGLDLFIDOID.ImgBeforeSelected;
		GJPNIBLNKPA = CGLDLFIDOID.ImgAfterSelected;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		IBLKJPFNKJE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Select");
	}
}
