using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public sealed class NAKAOEMNFJE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Text BKIILIBOOFE;

	private Text NJIJNHMACJJ;

	private Text AGJPLNGDACD;

	private Text FNFFHHCNLPI;

	private Text EFMLEMOFIEH;

	private Button LNBCPIMEHFM;

	private GFButton KPPPHEIFOFH;

	private GFButton NPHNJMBCIGC;

	private GFButton PJHOIOOLOBC;

	private Transform EPBDIDEAHAO;

	private Transform BLCGCMEAFFG;

	private Transform JHMAABNFFJK;

	private Transform LOAOHMCALCD;

	private AnimationKeyFrameEvent GFLDCMBGOJD;

	private ENAIMFJPCBI DOBPJKAEKBP;

	private List<GPINPAAJELD> NMADCNHILHG;

	private List<int> JAEJHMEGAJE;

	private int DMJLPFIOOJD;

	private int LIEGLGEHAGL;

	private List<TweenerCore<float, float, FloatOptions>> JIMBLPAAIGO;

	private int MCDAKDBJJPP;

	private int JLCDOMLLPCO;

	private AJKNCHEJGEA AMIMPBBEMHL;

	[CompilerGenerated]
	private void GPPKMEKCMFJ(int BPHHALPPCME)
	{
		Singleton<IAEHKHOJJGL>.Instance.GDKBEOLHNMC();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void HPMKHHBEEJC()
	{
		int lIEGLGEHAGL = LIEGLGEHAGL;
		GPKGEFIKGIG(lIEGLGEHAGL);
		MCDAKDBJJPP = Mathf.Max(JAEJHMEGAJE.Count, 7);
		for (int i = 0; i < MCDAKDBJJPP; i++)
		{
			GPINPAAJELD gPINPAAJELD = null;
			if (i >= NMADCNHILHG.Count)
			{
				gPINPAAJELD = new GPINPAAJELD(JHMAABNFFJK, BLCGCMEAFFG);
				NMADCNHILHG.Add(gPINPAAJELD);
			}
			else
			{
				gPINPAAJELD = NMADCNHILHG.get_Item(i);
			}
			gPINPAAJELD.PKBKGFGNFBL(0, DMJLPFIOOJD <= MCDAKDBJJPP - i - 1);
		}
		GFLDCMBGOJD.onAnimationEvent = KGKJPNCNMML;
	}

	public void KFHACLCDBLN(float IMBDBDFDNLH)
	{
		JLCDOMLLPCO = Mathf.FloorToInt(IMBDBDFDNLH);
		GPKGEFIKGIG(JLCDOMLLPCO);
		CGBMGEDJEOK.GIHGGCIHBLK(1020362);
		for (int i = 0; i < MCDAKDBJJPP; i++)
		{
			GPINPAAJELD gPINPAAJELD = NMADCNHILHG.get_Item(i);
			int cFPDINLKEEA = JAEJHMEGAJE.get_Item(MCDAKDBJJPP - i - 1);
			gPINPAAJELD.MEGBENKDIPG(cFPDINLKEEA);
		}
	}

	private void GPKGEFIKGIG(int CFPDINLKEEA)
	{
		JAEJHMEGAJE.Clear();
		if (CFPDINLKEEA == 0)
		{
			JAEJHMEGAJE.Add(0);
		}
		while (CFPDINLKEEA > 0)
		{
			int item = CFPDINLKEEA % 10;
			CFPDINLKEEA /= 10;
			JAEJHMEGAJE.Add(item);
		}
		DMJLPFIOOJD = JAEJHMEGAJE.Count;
		for (int i = 0; i < 7 - DMJLPFIOOJD; i++)
		{
			JAEJHMEGAJE.Add(0);
		}
	}

	public void PCIKKIOHMNI()
	{
		if (AMIMPBBEMHL != null)
		{
			AMIMPBBEMHL.OFCHJEBIIKP();
			AMIMPBBEMHL = null;
		}
	}

	public float KAHJNDHCJBE()
	{
		return JLCDOMLLPCO;
	}

	public TweenerCore<float, float, FloatOptions> DKOHFCGCJFB(float GMOBBPEAJFL, float MKLGCENPBKL)
	{
		JLCDOMLLPCO = 0;
		return DOTween.To(KAHJNDHCJBE, KFHACLCDBLN, GMOBBPEAJFL, MKLGCENPBKL);
	}

	protected void KJFGJDCLECJ()
	{
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		BKIILIBOOFE = componentInChildren.GMBACJEEACH<Text>("mText_Text");
		NJIJNHMACJJ = componentInChildren.GMBACJEEACH<Text>("mText_Text2");
		AGJPLNGDACD = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		FNFFHHCNLPI = componentInChildren.GMBACJEEACH<Text>("mText_Num1");
		EFMLEMOFIEH = componentInChildren.GMBACJEEACH<Text>("mText_Num2");
		LNBCPIMEHFM = componentInChildren.GMBACJEEACH<Button>("mBtn_Close");
		KPPPHEIFOFH = componentInChildren.GMBACJEEACH<GFButton>("mBtn_GrpClose");
		NPHNJMBCIGC = componentInChildren.GMBACJEEACH<GFButton>("mBtn_BtnLeft");
		PJHOIOOLOBC = componentInChildren.GMBACJEEACH<GFButton>("mBtn_BtnRight");
		EPBDIDEAHAO = componentInChildren.GMBACJEEACH<Transform>("mObj_GrpBg");
		BLCGCMEAFFG = componentInChildren.GMBACJEEACH<Transform>("mTrans_TextParent");
		JHMAABNFFJK = componentInChildren.GMBACJEEACH<Transform>("mTrans_Text");
		LOAOHMCALCD = componentInChildren.GMBACJEEACH<Transform>("mTrans_NewScore");
		GFLDCMBGOJD = componentInChildren.GMBACJEEACH<AnimationKeyFrameEvent>("mAnimatorKeyEvent");
		JHMAABNFFJK.gameObject.SetActive(value: false);
	}

	protected override void FALCDMCOLAO()
	{
		PCIKKIOHMNI();
		CNCLOLDOHGD();
		Singleton<DKLFMKBIOFE>.Instance.DBDGJFMOLEF(COANFGPBGMC: false);
		for (int i = 0; i < NMADCNHILHG.Count; i++)
		{
			NMADCNHILHG.get_Item(i).MHEEICBDOEE();
		}
		Singleton<IAEHKHOJJGL>.Instance.BIBPEPABPKO(OGFIOFDELNG.Running);
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		MCIADIMHGMO(null);
	}

	private void LPHOBDEGMFM(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<IAEHKHOJJGL>.Instance.OEOFKGCJEMN(Singleton<IAEHKHOJJGL>.Instance.DMOHGDOLALP()))
		{
			Singleton<DKLFMKBIOFE>.Instance.NMMFDNLAALK(Singleton<DKLFMKBIOFE>.Instance.IKIHKKACMDA().IHCHOJFOAAJ, (int BPHHALPPCME) =>
			{
				Singleton<IAEHKHOJJGL>.Instance.GDKBEOLHNMC();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			});
		}
	}

	protected override void FAGHHFMMNLH()
	{
		if (NMADCNHILHG == null)
		{
			NMADCNHILHG = new List<GPINPAAJELD>();
		}
		Singleton<IAEHKHOJJGL>.Instance.BIBPEPABPKO(OGFIOFDELNG.Pause);
		JIMBLPAAIGO = new List<TweenerCore<float, float, FloatOptions>>();
		LIEGLGEHAGL = (int)MMCIMBBDCPD.CEGOMBCLFEM;
		DMJLPFIOOJD = 0;
		JAEJHMEGAJE = new List<int>();
		KJFGJDCLECJ();
		EAIELJDFLDI();
		CIBHKKGJLFC();
	}

	private void EAIELJDFLDI()
	{
		KPPPHEIFOFH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(PJHOIOOLOBC).onClick = MCIADIMHGMO;
		MHCKECCEIAH.DCCGIKDBLPO(NPHNJMBCIGC).onClick = LPHOBDEGMFM;
	}

	public NAKAOEMNFJE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000e: Invalid comparison between I4 and F8
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (3.0 > -4.181862972870792E-162)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ != /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		switch ((int)/*Error near IL_0018: Stack underflow*/)
		{
		default:
			/*Error: End of method reached without returning.*/;
		}
	}

	private void MCIADIMHGMO(GameObject PJIBLJBPEAO)
	{
		if (!Singleton<IAEHKHOJJGL>.Instance.OEOFKGCJEMN(Singleton<IAEHKHOJJGL>.Instance.DMOHGDOLALP()))
		{
			Singleton<IAEHKHOJJGL>.Instance.HIEEPMPIBJD();
			Singleton<FBMILMFLJFI>.Instance.CGPFHCFLGKE(OPAIOHOAACK.HallScene, null, KLPOLAPCBLG: false);
		}
	}

	public void KGKJPNCNMML(string JJHIEGJDPCP)
	{
		float mKLGCENPBKL = 1f;
		DKOHFCGCJFB(LIEGLGEHAGL, mKLGCENPBKL);
		LOAOHMCALCD.gameObject.SetActive(Singleton<DKLFMKBIOFE>.Instance.CEDMPEGLDOL());
	}

	private void CIBHKKGJLFC()
	{
		DOBPJKAEKBP = Singleton<DKLFMKBIOFE>.Instance.NLGINKFOHMB();
		AGJPLNGDACD.text = DOBPJKAEKBP.DHJGDEJOFCP.ToString();
		FNFFHHCNLPI.text = DOBPJKAEKBP.JPHBINHCMEL.ToString();
		EFMLEMOFIEH.text = DOBPJKAEKBP.LPCLHAAFECG.ToString();
		HPMKHHBEEJC();
		LOAOHMCALCD.gameObject.SetActive(value: false);
	}

	private void CNCLOLDOHGD()
	{
		for (int i = 0; i < JIMBLPAAIGO.Count; i++)
		{
			if (JIMBLPAAIGO.get_Item(i) != null)
			{
				FLDPHCBCHLC.MCNJLJJLONN(JIMBLPAAIGO.get_Item(i));
			}
		}
		JIMBLPAAIGO.Clear();
	}
}
