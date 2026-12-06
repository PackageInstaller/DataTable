using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HELEEJHPNFM
{
	[CompilerGenerated]
	private sealed class AKIKNAIFPAM
	{
		public HELEEJHPNFM _003C_003E4__this;

		public Action<HELEEJHPNFM> clickCallback;

		public AKIKNAIFPAM()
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

		internal void IONALCKIEOG(GameObject o)
		{
			_003C_003E4__this.OCJHPGDFPFE(GFDABLKFBKG: true);
			clickCallback?.Invoke(_003C_003E4__this);
		}
	}

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HBIKALEDCHO;

	private RectTransform HCCCMKBBEIF;

	private Image BGGGAFKCENO;

	private Animator PJIGLJLDBIJ;

	private RectTransform OGDCODHAKIF;

	private Text ALECGJNLLNK;

	private const string PIPKEJDHJOD = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_All.png";

	[CompilerGenerated]
	private AGLLGFCLOFO.FLFCCGFLKHP ECEEBGIDLAM__BackingField;

	public AGLLGFCLOFO.FLFCCGFLKHP BPBAOJFOMAG
	{
		[CompilerGenerated]
		get
		{
			return ECEEBGIDLAM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ECEEBGIDLAM__BackingField = value;
		}
	}

	private void BFIMKEGFBBE(int CCFNJIAIHMB)
	{
		OGDCODHAKIF.EJIOKCJNFOL(CCFNJIAIHMB != 0);
		ALECGJNLLNK.text = CCFNJIAIHMB.ToString();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HELEEJHPNFM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void OCJHPGDFPFE(bool GFDABLKFBKG)
	{
		HBIKALEDCHO.interactable = !GFDABLKFBKG;
	}

	public void MGCJOBAEOPE(AGLLGFCLOFO.FLFCCGFLKHP MGINGGGGGKF)
	{
		if (MGINGGGGGKF == AGLLGFCLOFO.FLFCCGFLKHP.All)
		{
			BGGGAFKCENO.sprite = APCFNMEIDEM.FMDKIMCMDMB("Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_All.png");
			BGGGAFKCENO.color = Color.white;
			return;
		}
		OOJNGADBFIK.IGGJPGDOCPM((KLHLNPFLBCH)MGINGGGGGKF, out var ONKHCFCMHDE);
		string cBPHFOJGIMJ = ONKHCFCMHDE.CBPHFOJGIMJ;
		BGGGAFKCENO.sprite = (string.IsNullOrEmpty(cBPHFOJGIMJ) ? null : APCFNMEIDEM.FMDKIMCMDMB(cBPHFOJGIMJ));
		BGGGAFKCENO.color = ONKHCFCMHDE.BBNGAJEBFHD;
	}

	public void PKBKGFGNFBL(AGLLGFCLOFO.FLFCCGFLKHP MGINGGGGGKF, int CCFNJIAIHMB, Action<HELEEJHPNFM> OBCBPFPFOEO)
	{
		AKIKNAIFPAM CS_0024_003C_003E8__locals5 = new AKIKNAIFPAM();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.clickCallback = OBCBPFPFOEO;
		BPBAOJFOMAG = MGINGGGGGKF;
		MGCJOBAEOPE(MGINGGGGGKF);
		BFIMKEGFBBE(CCFNJIAIHMB);
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.OCJHPGDFPFE(GFDABLKFBKG: true);
			CS_0024_003C_003E8__locals5.clickCallback?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this);
		};
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIKALEDCHO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BGGGAFKCENO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_icon");
		PJIGLJLDBIJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Item");
		OGDCODHAKIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RepairNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}
}
