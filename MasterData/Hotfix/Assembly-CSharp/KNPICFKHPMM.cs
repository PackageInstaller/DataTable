using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KNPICFKHPMM
{
	[CompilerGenerated]
	private sealed class JCADAMKIFMA
	{
		public Action callback;

		internal void OJNOIAKLBJE()
		{
			callback?.Invoke();
		}

		public JCADAMKIFMA()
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

	private FPNOAJFOKGN HODFLPCIMEL;

	private int GBFDGLCHEBG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text DIPELDNAGKI;

	private GFButton AGPLEHHNMDL;

	private Animator GMAGIKIHEPF;

	private RectTransform HCCCMKBBEIF;

	private RectTransform MKLLFHOCHEB;

	private RectTransform PIHNNKNMKFH;

	private RectTransform NGAHDLCHJLE;

	private RectTransform DLKGNKNFGEA;

	private CanvasGroup KCKFEOLGGGM;

	private RectTransform CAFNCFCJCMD;

	private Image GCLAMIDCKEG;

	private RectTransform BPHFDKHMCAP;

	private RectTransform DPEOMOLNNAC;

	public FPNOAJFOKGN FPNOAJFOKGN => HODFLPCIMEL;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public KNPICFKHPMM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void JDOLKLMANOI()
	{
		DCLHIBHKHKB.text = FPNOAJFOKGN.HPOFMLPILJM.LOFOELMBDBM.EFBNCCHMFCE;
		DIPELDNAGKI.text = (GBFDGLCHEBG + 1).ToString("00");
		IBMJMCGFLHG iBMJMCGFLHG = FPNOAJFOKGN.IAKFAEMKGEL();
		MKLLFHOCHEB.KJKHOEOBEPE(iBMJMCGFLHG == null);
		GCLAMIDCKEG.KJKHOEOBEPE(iBMJMCGFLHG != null);
		if (iBMJMCGFLHG != null)
		{
			APCFNMEIDEM.CMDNNHGIKIB(GCLAMIDCKEG, iBMJMCGFLHG.HBAJGBJBAAD);
		}
		bool flag = FPNOAJFOKGN.PCPFALMGEFF;
		PIHNNKNMKFH.KJKHOEOBEPE(flag);
		NGAHDLCHJLE.KJKHOEOBEPE(!flag);
		CAFNCFCJCMD.KJKHOEOBEPE(flag);
		DLKGNKNFGEA.KJKHOEOBEPE(!flag);
		KCKFEOLGGGM.alpha = (flag ? 1f : 0.1f);
	}

	public void OCJHPGDFPFE(bool FMDHHEJLPML)
	{
		AGPLEHHNMDL.interactable = !FMDHHEJLPML;
	}

	public void IIIABFLBDOG(int JFDBEBMJNEE, FPNOAJFOKGN AGFBADPDNBG, bool HPACDJGFHPC)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		HODFLPCIMEL = AGFBADPDNBG;
		JDOLKLMANOI();
		BPHFDKHMCAP.KJKHOEOBEPE(!HPACDJGFHPC);
		DPEOMOLNNAC.KJKHOEOBEPE(HPACDJGFHPC);
	}

	public void BIAOPJMJOEO(Action JJKNCOLEFOO)
	{
		JCADAMKIFMA CS_0024_003C_003E8__locals2 = new JCADAMKIFMA();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		AGPLEHHNMDL.LIBEDOBEFKF();
		AGPLEHHNMDL.onClick.AddListener(() =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		DIPELDNAGKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Number");
		AGPLEHHNMDL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Content");
		GMAGIKIHEPF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Content");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		MKLLFHOCHEB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Line");
		PIHNNKNMKFH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rank");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		KCKFEOLGGGM = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Bottom");
		CAFNCFCJCMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgComplete");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		BPHFDKHMCAP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgDot");
		DPEOMOLNNAC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine2");
	}
}
