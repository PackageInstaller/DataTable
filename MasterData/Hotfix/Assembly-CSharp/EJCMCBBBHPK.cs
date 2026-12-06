using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJCMCBBBHPK
{
	[CompilerGenerated]
	private sealed class PJCJAKEKMKN
	{
		public EJCMCBBBHPK _003C_003E4__this;

		public GHFEFGAOKDF data;

		internal void IONALCKIEOG(GameObject x)
		{
			_003C_003E4__this.EMEGFBNKNAK(data);
		}

		public PJCJAKEKMKN()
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

	private GFButton PNCKHHFIDDF;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform DLKGNKNFGEA;

	private RectTransform NABPEJGNHFA;

	private Text HKBFFCPCLEB;

	private Image AGBPKDGNFLL;

	private RectTransform JHMAABNFFJK;

	private RectTransform NGAHDLCHJLE;

	public void EMEGFBNKNAK(GHFEFGAOKDF DMLAAAJAFLL)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterCGDialog, DMLAAAJAFLL);
	}

	public EJCMCBBBHPK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(GHFEFGAOKDF DMLAAAJAFLL)
	{
		PJCJAKEKMKN CS_0024_003C_003E8__locals10 = new PJCJAKEKMKN();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.data = DMLAAAJAFLL;
		DLKGNKNFGEA.gameObject.SetActive(value: false);
		NABPEJGNHFA.gameObject.SetActive(value: false);
		JHMAABNFFJK.gameObject.SetActive(value: false);
		NGAHDLCHJLE.gameObject.SetActive(value: false);
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals10.data.LOFOELMBDBM.EFBNCCHMFCE;
		string fMEGPAFPPMG = CS_0024_003C_003E8__locals10.data.PAAGKCEAOCH;
		if (CS_0024_003C_003E8__locals10.data.CEFNODENJHB)
		{
			fMEGPAFPPMG = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? (CS_0024_003C_003E8__locals10.data.PAAGKCEAOCH + "_Male") : (CS_0024_003C_003E8__locals10.data.PAAGKCEAOCH + "_Female"));
		}
		AGBPKDGNFLL.sprite = Singleton<JIHMNDGPNMF>.Instance.FGLAHPHKOAM(fMEGPAFPPMG);
		JAFFCABNAIL dataById = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(CS_0024_003C_003E8__locals10.data.PAPNJOHELJJ);
		if (dataById == null)
		{
			return;
		}
		JIOFPMCDBFC dataById2 = LKPKEOCIFAI.HIOEBCDMLDJ.GetDataById(dataById.NPBGNICOHNH);
		if (dataById2 != null && Singleton<DMDCDBLCFBL>.Instance.PPHKFFEDLOE(dataById2.INBEPFFJIJG) && (dataById.FJPEDDJOIPP == 0 || Singleton<DMDCDBLCFBL>.Instance.DKHCKIGJIFC(dataById.FJPEDDJOIPP)))
		{
			PNCKHHFIDDF.interactable = true;
			JHMAABNFFJK.gameObject.SetActive(value: true);
			NABPEJGNHFA.gameObject.SetActive(value: true);
			MHCKECCEIAH.DCCGIKDBLPO(PNCKHHFIDDF.gameObject).onClick = (GameObject x) =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.EMEGFBNKNAK(CS_0024_003C_003E8__locals10.data);
			};
			return;
		}
		MHCKECCEIAH.DCCGIKDBLPO(PNCKHHFIDDF.gameObject).onClick = (GameObject x) =>
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(110016));
		};
		HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.FJPEDDJOIPP);
		if (dataById3 != null)
		{
			HKBFFCPCLEB.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(dataById.EFAOABPGIJN), dataById3.CLPIBAHMDDP);
		}
		DLKGNKNFGEA.gameObject.SetActive(value: true);
		NGAHDLCHJLE.gameObject.SetActive(value: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PNCKHHFIDDF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Pic");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NABPEJGNHFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unlock");
		HKBFFCPCLEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Detail");
		AGBPKDGNFLL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CGPicture");
		JHMAABNFFJK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Text");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
	}
}
