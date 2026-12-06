using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFADMLELLGJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<GPINPAAJELD> NMADCNHILHG;

	private List<int> JAEJHMEGAJE;

	private int DMJLPFIOOJD;

	private int LIEGLGEHAGL;

	private List<TweenerCore<float, float, FloatOptions>> JIMBLPAAIGO;

	private int MCDAKDBJJPP;

	private int JLCDOMLLPCO;

	private AJKNCHEJGEA AMIMPBBEMHL;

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

	protected override void FAGHHFMMNLH()
	{
		if (NMADCNHILHG == null)
		{
			NMADCNHILHG = new List<GPINPAAJELD>();
		}
		Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: true);
		JIMBLPAAIGO = new List<TweenerCore<float, float, FloatOptions>>();
		LIEGLGEHAGL = Singleton<LLDABKLNGOM>.Instance.NNLCPNPGPOO;
		DMJLPFIOOJD = 0;
		JAEJHMEGAJE = new List<int>();
		KJFGJDCLECJ();
		EAIELJDFLDI();
		CIBHKKGJLFC();
	}

	private void CIBHKKGJLFC()
	{
		AGJPLNGDACD.text = Singleton<BMDIPEFJKEB>.Instance.DHJGDEJOFCP.ToString();
		FNFFHHCNLPI.text = Singleton<BMDIPEFJKEB>.Instance.JPHBINHCMEL.ToString();
		EFMLEMOFIEH.text = Singleton<LLDABKLNGOM>.Instance.FNKJCGMFGLF.ToString();
		HPMKHHBEEJC();
		LOAOHMCALCD.gameObject.SetActive(value: false);
	}

	public TweenerCore<float, float, FloatOptions> DKOHFCGCJFB(float GMOBBPEAJFL, float MKLGCENPBKL)
	{
		JLCDOMLLPCO = 0;
		return DOTween.To(KAHJNDHCJBE, KFHACLCDBLN, GMOBBPEAJFL, MKLGCENPBKL);
	}

	protected override void FALCDMCOLAO()
	{
		PCIKKIOHMNI();
		CNCLOLDOHGD();
		Singleton<BMDIPEFJKEB>.Instance.DBDGJFMOLEF(COANFGPBGMC: false);
		for (int i = 0; i < NMADCNHILHG.Count; i++)
		{
			NMADCNHILHG.get_Item(i).MHEEICBDOEE();
		}
		NMADCNHILHG.Clear();
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		MCIADIMHGMO(null);
	}

	public void PCIKKIOHMNI()
	{
		if (AMIMPBBEMHL != null)
		{
			AMIMPBBEMHL.OFCHJEBIIKP();
			AMIMPBBEMHL = null;
		}
	}

	public KFADMLELLGJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void EAIELJDFLDI()
	{
		KPPPHEIFOFH.KJKHOEOBEPE(JLDANEKNAAH: false);
		MHCKECCEIAH.DCCGIKDBLPO(PJHOIOOLOBC).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(NPHNJMBCIGC).onClick = LPHOBDEGMFM;
	}

	[CompilerGenerated]
	private void GPODPGBHLAG(int BPHHALPPCME)
	{
		_ = ((short[])/*Error near IL_0002: Stack underflow*/)[6];
		/*Error near IL_0002: Invalid branch target*/;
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

	private void MCIADIMHGMO(GameObject PJIBLJBPEAO)
	{
		if (LLDABKLNGOM.MEKFBNKOIPG)
		{
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		}
		else if (!Singleton<LLDABKLNGOM>.Instance.OEOFKGCJEMN(Singleton<LLDABKLNGOM>.Instance.DMOHGDOLALP()))
		{
			Singleton<LLDABKLNGOM>.Instance.MCIADIMHGMO();
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(KLPOLAPCBLG: false, CBNCMFIAABF: true);
		}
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

	public float KAHJNDHCJBE()
	{
		return JLCDOMLLPCO;
	}

	public void KGKJPNCNMML(string JJHIEGJDPCP)
	{
		float mKLGCENPBKL = 1f;
		DKOHFCGCJFB(LIEGLGEHAGL, mKLGCENPBKL);
		bool active = Singleton<BMDIPEFJKEB>.Instance.CEDMPEGLDOL();
		LOAOHMCALCD.gameObject.SetActive(active);
	}

	private void LPHOBDEGMFM(GameObject PJIBLJBPEAO)
	{
		if (LLDABKLNGOM.MEKFBNKOIPG)
		{
			Singleton<LLDABKLNGOM>.Instance.GDKBEOLHNMC();
			Singleton<LLDABKLNGOM>.Instance.CGOHGBMEDLN(KKGNCKOGBJP.Pause, IMBDBDFDNLH: false);
			OBBAHOMKLNP();
		}
		else if (!Singleton<LLDABKLNGOM>.Instance.OEOFKGCJEMN(Singleton<LLDABKLNGOM>.Instance.DMOHGDOLALP()))
		{
			Singleton<BMDIPEFJKEB>.Instance.CINDMMCNCKP(Singleton<LLDABKLNGOM>.Instance.DCMDGJBDAFI, Singleton<OMJKCNPMLBH>.Instance.JCLGNBPDKJO, (int BPHHALPPCME) =>
			{
				_ = ((short[])/*Error near IL_0002: Stack underflow*/)[6];
				/*Error near IL_0002: Invalid branch target*/;
			});
		}
	}
}
