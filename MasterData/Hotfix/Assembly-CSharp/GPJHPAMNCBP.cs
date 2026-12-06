using System;
using System.Runtime.CompilerServices;
using UniRx;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GPJHPAMNCBP
{
	[CompilerGenerated]
	private sealed class JPJGCBIOJDJ
	{
		public GPJHPAMNCBP _003C_003E4__this;

		public int index;

		internal void AHJGIHDPLNG()
		{
			_003C_003E4__this.HFFMPBOADJK(1);
			_003C_003E4__this.HLHCGACNIBD?.Invoke(index, 1);
		}

		internal void IONALCKIEOG()
		{
			_003C_003E4__this.HFFMPBOADJK(-1);
			_003C_003E4__this.HLHCGACNIBD?.Invoke(index, -1);
		}

		public JPJGCBIOJDJ()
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

	[CompilerGenerated]
	private sealed class CCMCDOIGAHD
	{
		public Action callback;

		public bool hasBaseChanged;

		public bool hasPercentChanged;

		public GPJHPAMNCBP _003C_003E4__this;

		internal void EECELMBHLKL(long l)
		{
			callback?.Invoke();
			if (hasBaseChanged || hasPercentChanged)
			{
				_003C_003E4__this.KNLOEPNJDIK.ResetTrigger(OOBMAFNFHCM);
				_003C_003E4__this.KNLOEPNJDIK.SetTrigger(OOBMAFNFHCM);
			}
		}

		public CCMCDOIGAHD()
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

	private static readonly int OOBMAFNFHCM = Animator.StringToHash("Refresh");

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private PACDLCIAFCK HGCCOLKLDEG;

	private PPBLPOHELCD LHNKJEJKGMB;

	public int KKDPKKJAADO;

	private int GBFDGLCHEBG;

	private Action<int, int> HLHCGACNIBD;

	private IDisposable HPHCFOOCNGN;

	private LongPressTriggerListener AFIOFNKKECK;

	private LongPressTriggerListener FKCCDHGGECC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text GCLONJHBHCB;

	private Text GCOAFIOCDJL;

	private Text ALECGJNLLNK;

	private Button PFEHCCOMGJO;

	private Button EKOHMAECCPM;

	private RectTransform NNLNKJELOHN;

	private Image KJKAKMJBJJE;

	private RectTransform CEJBDEADMKN;

	private Image BMDKAKONGHI;

	private Image PFLMIFILLCD;

	private Image NAFCGICCEOH;

	private Image JMIFMGJCBAB;

	private Animator KNLOEPNJDIK;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		GCLONJHBHCB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumBefore");
		GCOAFIOCDJL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumNow");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PFEHCCOMGJO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnReduce");
		EKOHMAECCPM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpBtnIncrease");
		NNLNKJELOHN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NumRight");
		KJKAKMJBJJE = EBPOFLJGDIC.GMBACJEEACH<Image>("Img_Decompose");
		CEJBDEADMKN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgArrow");
		BMDKAKONGHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PolarityPlus");
		PFLMIFILLCD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarAfter");
		NAFCGICCEOH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_PolarityPlus1");
		JMIFMGJCBAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBarBefore");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void PKBKGFGNFBL(PACDLCIAFCK JJMOIGJDDKD, int JFDBEBMJNEE, PPBLPOHELCD EFKLPICPEEE, Action<int, int> JGKEDBHKNIN)
	{
		JPJGCBIOJDJ CS_0024_003C_003E8__locals9 = new JPJGCBIOJDJ();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.index = JFDBEBMJNEE;
		HGCCOLKLDEG = JJMOIGJDDKD;
		LHNKJEJKGMB = EFKLPICPEEE;
		KKDPKKJAADO = 0;
		GBFDGLCHEBG = CS_0024_003C_003E8__locals9.index;
		HLHCGACNIBD = JGKEDBHKNIN;
		PFEHCCOMGJO.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.HFFMPBOADJK(-1);
			CS_0024_003C_003E8__locals9._003C_003E4__this.HLHCGACNIBD?.Invoke(CS_0024_003C_003E8__locals9.index, -1);
		});
		EKOHMAECCPM.ABKMCKCGHPF(() =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.HFFMPBOADJK(1);
			CS_0024_003C_003E8__locals9._003C_003E4__this.HLHCGACNIBD?.Invoke(CS_0024_003C_003E8__locals9.index, 1);
		});
		ADCLAKLLJGA();
		AJOGGOGAMFK(PKBKGFGNFBL);
	}

	private void AJOGGOGAMFK(Action JJKNCOLEFOO)
	{
		CCMCDOIGAHD CS_0024_003C_003E8__locals12 = new CCMCDOIGAHD();
		CS_0024_003C_003E8__locals12.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		PACDLCIAFCK pACDLCIAFCK = HGCCOLKLDEG.IHJHMBEOMGH;
		if (pACDLCIAFCK == null)
		{
			CS_0024_003C_003E8__locals12.callback?.Invoke();
			return;
		}
		PPBLPOHELCD pPBLPOHELCD = pACDLCIAFCK.OGNDOILIJIK(LHNKJEJKGMB.NJAPFKJDJBP);
		CS_0024_003C_003E8__locals12.hasBaseChanged = pPBLPOHELCD.FKPMFGNHDPJ < LHNKJEJKGMB.FKPMFGNHDPJ;
		CS_0024_003C_003E8__locals12.hasPercentChanged = pPBLPOHELCD.BJCIDJFDBED < LHNKJEJKGMB.BJCIDJFDBED;
		HPHCFOOCNGN?.Dispose();
		HPHCFOOCNGN = Observable.Timer(TimeSpan.FromSeconds(0.5)).Subscribe((long l) =>
		{
			CS_0024_003C_003E8__locals12.callback?.Invoke();
			if (CS_0024_003C_003E8__locals12.hasBaseChanged || CS_0024_003C_003E8__locals12.hasPercentChanged)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.KNLOEPNJDIK.ResetTrigger(OOBMAFNFHCM);
				CS_0024_003C_003E8__locals12._003C_003E4__this.KNLOEPNJDIK.SetTrigger(OOBMAFNFHCM);
			}
		});
		if (CS_0024_003C_003E8__locals12.hasBaseChanged)
		{
			float cONEILLICCH = LHNKJEJKGMB.KGBMLBFJAKD(pPBLPOHELCD.FKPMFGNHDPJ);
			float jCECOLIPJCB = LHNKJEJKGMB.KGBMLBFJAKD(LHNKJEJKGMB.FKPMFGNHDPJ);
			CCLEOMEILMB.DOOHKINKCBK(JMIFMGJCBAB, NAFCGICCEOH, cONEILLICCH, jCECOLIPJCB, 0.5f);
		}
		if (CS_0024_003C_003E8__locals12.hasPercentChanged)
		{
			int iMBDBDFDNLH = GFMath.CeilToInt((float)LHNKJEJKGMB.GILJCABHHDL * (1f + (float)pPBLPOHELCD.BJCIDJFDBED * 1f / 1000f));
			float cONEILLICCH2 = LHNKJEJKGMB.DKCOOGJHPAO(iMBDBDFDNLH);
			int iMBDBDFDNLH2 = GFMath.CeilToInt((float)LHNKJEJKGMB.GILJCABHHDL * (1f + (float)LHNKJEJKGMB.BJCIDJFDBED * 1f / 1000f));
			float jCECOLIPJCB2 = LHNKJEJKGMB.DKCOOGJHPAO(iMBDBDFDNLH2);
			CCLEOMEILMB.DOOHKINKCBK(PFLMIFILLCD, BMDKAKONGHI, cONEILLICCH2, jCECOLIPJCB2, 0.5f);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void ADCLAKLLJGA()
	{
		if (AFIOFNKKECK == null)
		{
			AFIOFNKKECK = LongPressTriggerListener.FEFCMDCNIAL(EKOHMAECCPM.gameObject, 0.5f, JMFAECPCKND: true);
			AFIOFNKKECK.interval = 0.1f;
			AFIOFNKKECK.LongPressIntervalEvent = KPFLMPNOGDJ;
		}
		if (FKCCDHGGECC == null)
		{
			FKCCDHGGECC = LongPressTriggerListener.FEFCMDCNIAL(PFEHCCOMGJO.gameObject, 0.5f, JMFAECPCKND: true);
			FKCCDHGGECC.interval = 0.1f;
			FKCCDHGGECC.LongPressIntervalEvent = PKMAAPACKDA;
		}
	}

	private void PKMAAPACKDA(GameObject PJIBLJBPEAO, PointerEventData DMLAAAJAFLL, int NPAMGIOMCLA)
	{
		if (KKDPKKJAADO - 1 >= 0)
		{
			HFFMPBOADJK(-1);
			HLHCGACNIBD?.Invoke(GBFDGLCHEBG, -1);
		}
	}

	private void IMGHLAAAHKD()
	{
		if (!KNLOEPNJDIK.GetBool(GGKJCGLJEKO).Equals(!LHNKJEJKGMB.PGDDEDIDEAF))
		{
			KNLOEPNJDIK.SetBool(GGKJCGLJEKO, !LHNKJEJKGMB.PGDDEDIDEAF);
		}
		ALECGJNLLNK.KJKHOEOBEPE(!LHNKJEJKGMB.PGDDEDIDEAF);
		KJKAKMJBJJE.KJKHOEOBEPE(LHNKJEJKGMB.IKFFICPOOHM);
	}

	private void HFFMPBOADJK(int PFOFDJHFBLE)
	{
		bool flag = false;
		bool flag2 = false;
		KKDPKKJAADO += PFOFDJHFBLE;
		int kKDPKKJAADO = KKDPKKJAADO;
		PFEHCCOMGJO.interactable = kKDPKKJAADO != 0;
		EKOHMAECCPM.interactable = kKDPKKJAADO != LHNKJEJKGMB.GILGNJIDNGD + LHNKJEJKGMB.EFPMHAMPMEB;
		ALECGJNLLNK.text = kKDPKKJAADO.ToString();
		bool jLDANEKNAAH = kKDPKKJAADO > LHNKJEJKGMB.GILGNJIDNGD;
		BMDKAKONGHI.KJKHOEOBEPE(jLDANEKNAAH);
		NAFCGICCEOH.KJKHOEOBEPE(!LHNKJEJKGMB.JEBIGLEKIAE && kKDPKKJAADO > 0);
		int num = kKDPKKJAADO - LHNKJEJKGMB.GILGNJIDNGD;
		int num2 = 0;
		int num3 = LHNKJEJKGMB.BJCIDJFDBED / 10;
		if (num > 0)
		{
			flag2 = true;
			num2 = LHNKJEJKGMB.LFONBBCHDAB * num + LHNKJEJKGMB.BJCIDJFDBED;
			num3 = num2 / 10;
			int iMBDBDFDNLH = GFMath.CeilToInt((float)LHNKJEJKGMB.GILJCABHHDL * (1f + (float)num2 * 1f / 1000f));
			float fillAmount = LHNKJEJKGMB.DKCOOGJHPAO(iMBDBDFDNLH);
			BMDKAKONGHI.fillAmount = fillAmount;
		}
		float fillAmount2 = LHNKJEJKGMB.BNGMNIGLNOB();
		PFLMIFILLCD.fillAmount = fillAmount2;
		int num4 = Mathf.Min(kKDPKKJAADO, LHNKJEJKGMB.GILGNJIDNGD);
		flag = num4 > 0;
		int num5 = LHNKJEJKGMB.FKPMFGNHDPJ + LHNKJEJKGMB.ACMPKLEKIPO * num4;
		if (num5 > LHNKJEJKGMB.GILJCABHHDL)
		{
			num5 = LHNKJEJKGMB.GILJCABHHDL;
		}
		float fillAmount3 = LHNKJEJKGMB.KGBMLBFJAKD(num5);
		NAFCGICCEOH.fillAmount = fillAmount3;
		float fillAmount4 = LHNKJEJKGMB.DBPENCIJMMP();
		JMIFMGJCBAB.fillAmount = fillAmount4;
		GCOAFIOCDJL.KJKHOEOBEPE(kKDPKKJAADO > 0);
		CEJBDEADMKN.KJKHOEOBEPE(kKDPKKJAADO > 0);
		if (GCLONJHBHCB != null)
		{
			int fKPMFGNHDPJ = LHNKJEJKGMB.FKPMFGNHDPJ;
			DOJMNCEFIOO hOPJAANEKAM = LHNKJEJKGMB.HOPJAANEKAM;
			string text = fKPMFGNHDPJ.ToString();
			if (hOPJAANEKAM.PEHPKKFOKGN == 2)
			{
				text = MHCKECCEIAH.BJCPODKDEGO(fKPMFGNHDPJ);
			}
			GCLONJHBHCB.text = HOMJKCMHFCE.OEFJKLGKDEC(252012, text, LHNKJEJKGMB.BJCIDJFDBED / 10);
		}
		if (GCOAFIOCDJL != null && kKDPKKJAADO > 0)
		{
			int iMBDBDFDNLH2 = num5;
			DOJMNCEFIOO hOPJAANEKAM2 = LHNKJEJKGMB.HOPJAANEKAM;
			string text2 = iMBDBDFDNLH2.ToString();
			if (hOPJAANEKAM2.PEHPKKFOKGN == 2)
			{
				text2 = MHCKECCEIAH.BJCPODKDEGO(iMBDBDFDNLH2);
			}
			int kFHKDLHKMLC = 252013;
			if (!flag & flag2)
			{
				kFHKDLHKMLC = 252013;
			}
			else if (flag && !flag2)
			{
				kFHKDLHKMLC = 252014;
			}
			else if (flag & flag2)
			{
				kFHKDLHKMLC = 252015;
			}
			GCOAFIOCDJL.text = HOMJKCMHFCE.OEFJKLGKDEC(kFHKDLHKMLC, text2, num3);
		}
	}

	public void ENGADFKMDHK()
	{
		HPHCFOOCNGN?.Dispose();
		HPHCFOOCNGN = null;
	}

	private void PKBKGFGNFBL()
	{
		if (HGCCOLKLDEG != null && LHNKJEJKGMB != null)
		{
			DCLHIBHKHKB.text = LHNKJEJKGMB.HOPJAANEKAM.JNBNDPLPCHO.EFBNCCHMFCE;
			HFFMPBOADJK(0);
			IMGHLAAAHKD();
		}
	}

	private void KPFLMPNOGDJ(GameObject PJIBLJBPEAO, PointerEventData DMLAAAJAFLL, int NPAMGIOMCLA)
	{
		if (KKDPKKJAADO + 1 <= LHNKJEJKGMB.GILGNJIDNGD + LHNKJEJKGMB.EFPMHAMPMEB)
		{
			HFFMPBOADJK(1);
			HLHCGACNIBD?.Invoke(GBFDGLCHEBG, 1);
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public GPJHPAMNCBP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
