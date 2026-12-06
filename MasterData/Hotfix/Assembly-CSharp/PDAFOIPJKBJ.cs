using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PDAFOIPJKBJ
{
	public class CAGDEJIELFI
	{
		public Transform EHINKEJEODJ;

		public Transform LEAJHBKMICB;

		public Transform ECFNILEPPJC;

		public CAGDEJIELFI()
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

	public AFCKECHJEKA ALIJFKIGCGC;

	public bool MLAEJJNBIAI;

	public bool HFDCGHLONOL;

	private List<CAGDEJIELFI> AJDEAOJGHBK = new List<CAGDEJIELFI>();

	public bool HPACDJGFHPC;

	public PDAFOIPJKBJ PIJBICHLPCB;

	public PDAFOIPJKBJ GDNLFJDJKHO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Text APCGOKGBMKG;

	private Animator BDOHHLOOFPP;

	private RectTransform CEJBDEADMKN;

	private RectTransform DMIDJJKJPLJ;

	private RectTransform GNKBEFFADIE;

	private RectTransform HIMCPFPINDO;

	private ArchivesUtil FKLBHIOLPOM;

	private void MCJNLPJANPB()
	{
		HNOIJIAPLAD hNOIJIAPLAD = HOMJKCMHFCE.AFEFBLCNOHI(ALIJFKIGCGC.IHCHOJFOAAJ);
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(ALIJFKIGCGC.IHCHOJFOAAJ, NOFFPLPFIDD: false);
		_ = oJKLJBHFLLF?.IGAHIEELFOG;
		if (hNOIJIAPLAD != null)
		{
			APCGOKGBMKG.text = ALIJFKIGCGC.LOFOELMBDBM.EFBNCCHMFCE;
			MLAEJJNBIAI = Singleton<ANLAMDLLMCM>.Instance.AHKAFGDPDMG(ALIJFKIGCGC.IHCHOJFOAAJ);
			DMIDJJKJPLJ.gameObject.SetActive(ALIJFKIGCGC.NLCEOGLCJCH != 5 && hNOIJIAPLAD.EODFAJBFABI.Count > 0);
			BDOHHLOOFPP.SetBool("Unlock", MLAEJJNBIAI);
		}
		if (ALIJFKIGCGC != null && !ALIJFKIGCGC.AKJFLNJEBCF)
		{
			HFDCGHLONOL = true;
		}
		AFAJKNONLJO(oJKLJBHFLLF);
	}

	public void OCJHPGDFPFE(bool GFDABLKFBKG)
	{
		BHMBNPHKLKN.interactable = !GFDABLKFBKG;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void PCHJACLDKCP()
	{
		MCJNLPJANPB();
	}

	public void CLJNEKIMMLI(bool HPACDJGFHPC)
	{
		this.HPACDJGFHPC = HPACDJGFHPC;
	}

	public PDAFOIPJKBJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		for (int i = 0; i < HLKODPCMKNO.OGJEJOEIJCB; i++)
		{
			RectTransform rectTransform = MHCKECCEIAH.LBDMPBPAJNK(IIOABMACGMK.Find($"GrpInfo/GrpIcon/GrpIcon{i + 1}"));
			Transform lEAJHBKMICB = rectTransform.Find("ImgOff");
			Transform eCFNILEPPJC = rectTransform.Find("ImgOn");
			AJDEAOJGHBK.Add(new CAGDEJIELFI
			{
				EHINKEJEODJ = rectTransform,
				LEAJHBKMICB = lEAJHBKMICB,
				ECFNILEPPJC = eCFNILEPPJC
			});
		}
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void PKBKGFGNFBL(AFCKECHJEKA DMLAAAJAFLL)
	{
		ALIJFKIGCGC = DMLAAAJAFLL;
		AGHHMENBCAK(DMLAAAJAFLL != null);
		if (DMLAAAJAFLL != null)
		{
			PCHJACLDKCP();
		}
	}

	public void FAIEKDFJKHM()
	{
		if (ALIJFKIGCGC != null)
		{
			MCJNLPJANPB();
		}
	}

	public void BHFBFJNCCOF(bool GFDABLKFBKG)
	{
		CEJBDEADMKN.gameObject.SetActive(GFDABLKFBKG);
	}

	private void AFAJKNONLJO(OJKLJBHFLLF AODHMFGGAJN)
	{
		int num = 0;
		if (AODHMFGGAJN != null)
		{
			for (int i = 0; i < AJDEAOJGHBK.Count; i++)
			{
				bool flag = AODHMFGGAJN != null && AODHMFGGAJN.IFLDLMDLHID >= i + 1;
				AJDEAOJGHBK.get_Item(i).ECFNILEPPJC.gameObject.SetActive(flag);
				if (flag)
				{
					num++;
				}
			}
		}
		else
		{
			for (int j = 0; j < AJDEAOJGHBK.Count; j++)
			{
				AJDEAOJGHBK.get_Item(j).ECFNILEPPJC.gameObject.SetActive(value: false);
			}
		}
		bool hFDCGHLONOL = HFDCGHLONOL;
		BDOHHLOOFPP.SetBool("Start", hFDCGHLONOL);
		FKLBHIOLPOM.canRotate = hFDCGHLONOL;
		FKLBHIOLPOM.animLayer = 3;
		GNKBEFFADIE.gameObject.SetActive(num == AJDEAOJGHBK.Count);
		HIMCPFPINDO.gameObject.SetActive(num < AJDEAOJGHBK.Count);
	}

	public Component MJLBLFMILPK()
	{
		return BHMBNPHKLKN;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		APCGOKGBMKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StageName");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		CEJBDEADMKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgArrow");
		DMIDJJKJPLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Star");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		HIMCPFPINDO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnFinish");
		FKLBHIOLPOM = EBPOFLJGDIC.GMBACJEEACH<ArchivesUtil>("mArchivesUtil_Cast");
	}
}
