using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using GF2.UI;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PMNLBNJDBDB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public sealed class LMPOGDFLNBF
	{
		[CompilerGenerated]
		private int BNBHEABIOEO__BackingField;

		[CompilerGenerated]
		private uint NGFILBGAAPC__BackingField;

		[CompilerGenerated]
		private uint GFCOBKJGGLL__BackingField;

		[CompilerGenerated]
		private uint ALOFDNJJIJA__BackingField;

		public int BOKMEOAGADF
		{
			[CompilerGenerated]
			get
			{
				return BNBHEABIOEO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BNBHEABIOEO__BackingField = value;
			}
		}

		public uint HLGOBEKGCCA
		{
			[CompilerGenerated]
			get
			{
				return NGFILBGAAPC__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NGFILBGAAPC__BackingField = value;
			}
		}

		public uint PFINJNBFBFG
		{
			[CompilerGenerated]
			get
			{
				return GFCOBKJGGLL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GFCOBKJGGLL__BackingField = value;
			}
		}

		public uint LLGOKCKNIAB
		{
			[CompilerGenerated]
			get
			{
				return ALOFDNJJIJA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ALOFDNJJIJA__BackingField = value;
			}
		}

		public LMPOGDFLNBF(int BJBCKDNDJKF, uint JBNLGMDCFFI, uint OAENJCJJELG, uint ELNBMEBDGKJ)
		{
			BOKMEOAGADF = BJBCKDNDJKF;
			HLGOBEKGCCA = JBNLGMDCFFI;
			PFINJNBFBFG = OAENJCJJELG;
			LLGOKCKNIAB = ELNBMEBDGKJ;
		}
	}

	private class MNIOPINGLIN : global::IEHFMHJIOKH<(CNIHEGJDDHA storyData, uint planId)>
	{
		private Text MDPHBEDHNFI;

		private GFButton FFMKONOGMHJ;

		private RectTransform HCCCMKBBEIF;

		private RectTransform GKDDENBLEGI;

		private Image FDICMEEPPGO;

		private RectTransform GNJMGPEPKGP;

		private Text ALECGJNLLNK;

		private RectTransform NGAHDLCHJLE;

		private Image MJJKNGNKENJ;

		private Image LPLDCOHIKEI;

		private Image FAJNDIGILOC;

		private Image FOKONHNOGFA;

		private Image LBKALNCNCMO;

		private Image CPHPPMPFCPF;

		private Image HPGAJGAJBAH;

		private Text PCDAIGGMDHP;

		[CompilerGenerated]
		private int KIDODLABFEO__BackingField;

		private bool FGNIEEDGJLO;

		private readonly ADDIJLKJCAG KDBGJKMEHDG = ADDIJLKJCAG.CPHAJOBJLKL();

		private Action<MNIOPINGLIN> OBCBPFPFOEO;

		private AJKNCHEJGEA IGGJIGCDGHA;

		public new RectTransform MEEDMDMIPFM
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xA7*/;
			}
		}

		public int JGHOMMNALCB
		{
			[CompilerGenerated]
			get
			{
				return KIDODLABFEO__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KIDODLABFEO__BackingField = value;
			}
		}

		public MNIOPINGLIN(RectTransform IIHMKDNGOAA)
			: base(IIHMKDNGOAA)
		{
			LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
			MDPHBEDHNFI = componentInChildren.GMBACJEEACH<Text>("mText_Title");
			FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
			HCCCMKBBEIF = componentInChildren.GMBACJEEACH<RectTransform>("mObj_RedPoint");
			GKDDENBLEGI = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Complete");
			FDICMEEPPGO = componentInChildren.GMBACJEEACH<Image>("mImage_Bg");
			GNJMGPEPKGP = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_NowProgress");
			ALECGJNLLNK = componentInChildren.GMBACJEEACH<Text>("mText_Num");
			NGAHDLCHJLE = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Locked");
			MJJKNGNKENJ = componentInChildren.GMBACJEEACH<Image>("mImage_Locked");
			LPLDCOHIKEI = componentInChildren.GMBACJEEACH<Image>("mImage_HL");
			FAJNDIGILOC = componentInChildren.GMBACJEEACH<Image>("mImage_ProgressNow");
			FOKONHNOGFA = componentInChildren.GMBACJEEACH<Image>("mImage_Sel");
			LBKALNCNCMO = componentInChildren.GMBACJEEACH<Image>("mImage_Selected");
			CPHPPMPFCPF = componentInChildren.GMBACJEEACH<Image>("mImage_Incomplete");
			HPGAJGAJBAH = componentInChildren.GMBACJEEACH<Image>("mImage_Complete");
			PCDAIGGMDHP = componentInChildren.GMBACJEEACH<Text>("mText_Lock");
			MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = PHKMMPGAKNC;
		}

		public override void OOBMAFNFHCM()
		{
			if (JPCDKDEOKMG.Item1 != null)
			{
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(JPCDKDEOKMG.Item1.AKLDKDNDKIP);
				MDPHBEDHNFI.text = dataById?.LOFOELMBDBM.EFBNCCHMFCE;
				ALECGJNLLNK.text = JPCDKDEOKMG.Item1.GIJKEOCDPIN;
				uint jBNLGMDCFFI = JPCDKDEOKMG.Item1.DDEBGGPJONC;
				MDPHBEDHNFI.color = Singleton<MGAKAMGODCN>.Instance.OMPHGDGOMJA(jBNLGMDCFFI);
				ALECGJNLLNK.color = Singleton<MGAKAMGODCN>.Instance.OCJEEOEEAOB(jBNLGMDCFFI);
				FDICMEEPPGO.sprite = Singleton<MGAKAMGODCN>.Instance.BPGIJAPDMJL(jBNLGMDCFFI);
				MJJKNGNKENJ.sprite = Singleton<MGAKAMGODCN>.Instance.IDDHDOLOOPO(jBNLGMDCFFI);
				LPLDCOHIKEI.sprite = Singleton<MGAKAMGODCN>.Instance.KOANKFLBOGJ(jBNLGMDCFFI);
				FAJNDIGILOC.sprite = Singleton<MGAKAMGODCN>.Instance.EIEOLJDJKIC(jBNLGMDCFFI);
				FOKONHNOGFA.sprite = Singleton<MGAKAMGODCN>.Instance.IIBMFHHOGDA(jBNLGMDCFFI);
				LBKALNCNCMO.sprite = Singleton<MGAKAMGODCN>.Instance.KGCBFNPFHDO(jBNLGMDCFFI);
				HPGAJGAJBAH.sprite = Singleton<MGAKAMGODCN>.Instance.DBDMKEMDLKI(jBNLGMDCFFI);
				CPHPPMPFCPF.sprite = Singleton<MGAKAMGODCN>.Instance.KEDLOEEKCBK(jBNLGMDCFFI);
				KDBGJKMEHDG.KAJKCHHPIJM(FDICMEEPPGO.sprite);
				KDBGJKMEHDG.KAJKCHHPIJM(MJJKNGNKENJ.sprite);
				KDBGJKMEHDG.KAJKCHHPIJM(LPLDCOHIKEI.sprite);
				KDBGJKMEHDG.KAJKCHHPIJM(FAJNDIGILOC.sprite);
				KDBGJKMEHDG.KAJKCHHPIJM(FOKONHNOGFA.sprite);
				KDBGJKMEHDG.KAJKCHHPIJM(HPGAJGAJBAH.sprite);
				KDBGJKMEHDG.KAJKCHHPIJM(CPHPPMPFCPF.sprite);
				FMLOJIJGJJI();
				bool flag = Singleton<MGAKAMGODCN>.Instance.JHDOICONKEJ(JPCDKDEOKMG.Item1, out var _);
				HCCCMKBBEIF.parent.gameObject.SetActive(!flag && Singleton<MGAKAMGODCN>.Instance.NPEFCCNHBEL(JPCDKDEOKMG.Item1));
				IGGJIGCDGHA?.OFCHJEBIIKP();
				IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object DMLAAAJAFLL) =>
				{
					FMLOJIJGJJI();
				}, null, 100000);
			}
		}

		public void DEPMLNAEOHB(bool FFCOPOCHOGL)
		{
			GNJMGPEPKGP.gameObject.BOCNBCKMHOI(FFCOPOCHOGL);
		}

		public HNOIJIAPLAD AFEFBLCNOHI()
		{
			return LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(JPCDKDEOKMG.Item1.AKLDKDNDKIP);
		}

		[CompilerGenerated]
		private void BBIBHDJOHKG(object DMLAAAJAFLL)
		{
			FMLOJIJGJJI();
		}

		public void LIECKMJFODD(bool JMIBAFKJDJF)
		{
			if (JPCDKDEOKMG.Item1 != null)
			{
				Singleton<MGAKAMGODCN>.Instance.NJBMFPFEOJJ(JPCDKDEOKMG.Item1);
			}
			HCCCMKBBEIF.parent.gameObject.SetActive(JMIBAFKJDJF);
		}

		protected override void IBFLLHDMMKE()
		{
			IGGJIGCDGHA?.OFCHJEBIIKP();
			KDBGJKMEHDG.AGCPPIPFKNE();
		}

		public void ELDIHKOMLMD(bool FGNIEEDGJLO)
		{
			this.FGNIEEDGJLO = FGNIEEDGJLO;
		}

		public void EDAMEKHKCFC(int JFDBEBMJNEE)
		{
			JGHOMMNALCB = JFDBEBMJNEE;
		}

		public void FMLOJIJGJJI()
		{
			bool flag = false;
			if (FGNIEEDGJLO)
			{
				OJKLJBHFLLF oJKLJBHFLLF = Singleton<ANLAMDLLMCM>.Instance.CJFEDHMKPEP(JPCDKDEOKMG.Item1.IHCHOJFOAAJ);
				flag = oJKLJBHFLLF != null && oJKLJBHFLLF.MHNFEKEJHOA != 0;
			}
			else
			{
				flag = Singleton<MGAKAMGODCN>.Instance.OFLBACIGMDO(JPCDKDEOKMG.Item2, JPCDKDEOKMG.Item1.IHCHOJFOAAJ);
			}
			bool flag2 = Singleton<MGAKAMGODCN>.Instance.JHDOICONKEJ(JPCDKDEOKMG.Item1, out var EHLKBLKIECO);
			GKDDENBLEGI.gameObject.BOCNBCKMHOI(flag && !flag2);
			NGAHDLCHJLE.gameObject.BOCNBCKMHOI(flag2);
			CPHPPMPFCPF.gameObject.BOCNBCKMHOI(!flag2);
			PCDAIGGMDHP.text = EHLKBLKIECO;
		}

		public CNIHEGJDDHA AJCPPBPLIMA()
		{
			return JPCDKDEOKMG.Item1;
		}

		public void JPPFKIJODAG(Action<MNIOPINGLIN> JJKNCOLEFOO)
		{
			OBCBPFPFOEO = JJKNCOLEFOO;
		}

		private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
		{
			OBCBPFPFOEO?.Invoke(this);
		}

		public void NKKEJDKGIKJ(bool GFDABLKFBKG)
		{
			FFMKONOGMHJ.interactable = !GFDABLKFBKG;
		}
	}

	private RectTransform DMIKCECDGDC;

	private Text GDBPLBKAJGP;

	private Text FPEEIBOAPIJ;

	private GFButton GJFKJBCODGE;

	private Animator KNLOEPNJDIK;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button JIJFBPOCODN;

	private Component NNOPGIEGMPN;

	private RectTransform EGIEPGNJBLH;

	private BgScrollHelper PIDFNONKNAN;

	private Component MNKKBCOADOF;

	private RectTransform KJKAMEKDEBF;

	private RectTransform GNMDEMAPHGN;

	private Text LMBHCBGDEGI;

	private Image PECOHJBOCGA;

	private Text GKKAJKLLHJB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform FADLIAOMDFA;

	private GFButton FFMKONOGMHJ;

	private Image PEIJGHAGHEH;

	private CanvasGroup PAFEGIPLCBN;

	private CanvasGroup ECCDOLHOMAP;

	private RectTransform AEJKHIPKDNJ;

	private RectTransform MAPPPADFFEB;

	private Button GMDIKMGMOOP;

	private SuperGridScrollerController CLIAHLKGDMK;

	private GFButton ODMAPHHAGMC;

	private RectTransform HFGHFMJGDEH;

	private Text PIGKLNGOKAG;

	private GameObject OFCGONAHHGK;

	private Text GGONFMFLAEI;

	private Image EKGKGMEMMGK;

	private RectTransform POMMBMKFGKD;

	private LMPOGDFLNBF ADDKIFNONCJ;

	private readonly List<CNIHEGJDDHA> AELPKJJDEGP = new List<CNIHEGJDDHA>();

	private int NEBBAOFNJNH = -1;

	private int NAECDLFKEGI = -1;

	private readonly List<MNIOPINGLIN> NMADCNHILHG = new List<MNIOPINGLIN>();

	private CNIHEGJDDHA ODDIPPEBJPF;

	private MCMAIMLKOCP OHAAPFJNKMC;

	private CKIEDPPKGOA EJLIIOAIEDH;

	private bool GOJGJMMPJAG;

	[CompilerGenerated]
	private uint FHOMNNEHHBO__BackingField;

	private TweenerCore<Vector3, Vector3, VectorOptions> NPCHHNHDMCO;

	private Tweener DNFGFNJHNFF;

	public uint DDAFKJLJKMB
	{
		[CompilerGenerated]
		get
		{
			return FHOMNNEHHBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FHOMNNEHHBO__BackingField = value;
		}
	}

	private void NKMPMKEDGGJ()
	{
		OHAAPFJNKMC?.OFCHJEBIIKP();
		OHAAPFJNKMC = null;
	}

	[CompilerGenerated]
	private void FBAHKFAMHMN(GameObject PJIBLJBPEAO)
	{
		DBGBILEOFDF.KEMMMEJEIFG lCHDHKPOFMB = new DBGBILEOFDF.KEMMMEJEIFG
		{
			JBNLGMDCFFI = DDAFKJLJKMB
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterHeroDialog, lCHDHKPOFMB);
	}

	private void DDHNCGOFEIO()
	{
		bool flag = Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(DDAFKJLJKMB);
		EJLIIOAIEDH.EBBFHGMABCH(flag);
		CLIAHLKGDMK.OOBMAFNFHCM();
		if (OFCGONAHHGK != null)
		{
			OFCGONAHHGK.transform.Find("Trans_Hero").KJKHOEOBEPE(flag);
		}
		GOJGJMMPJAG = false;
	}

	private void IGIDLPMAELI(Vector2 IHOCPHIEBCH, int FBLOLLOFEGM)
	{
		RectTransform rectTransform = CLIAHLKGDMK.NGKDJOAJPGD;
		float num = IHOCPHIEBCH.x + rectTransform.anchoredPosition.x;
		float x = Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.GetComponent<RectTransform>().sizeDelta.x;
		double num2 = (double)x * 0.4 - (double)num - (double)(x * rectTransform.pivot.x);
		Vector3 vector = new Vector3((float)num2, rectTransform.localPosition.y, 0f);
		_ = rectTransform.localPosition + vector;
		if (NPCHHNHDMCO != null)
		{
			UITweenManager.KIGGLBFMIML(NPCHHNHDMCO);
			NPCHHNHDMCO = null;
		}
		if (DNFGFNJHNFF != null)
		{
			UITweenManager.KIGGLBFMIML(DNFGFNJHNFF);
			DNFGFNJHNFF = null;
		}
		CLIAHLKGDMK.LIENBGFOBEN();
		DNFGFNJHNFF = CLIAHLKGDMK.OEHKGIICFEE(FBLOLLOFEGM);
	}

	private void HKGCKPDAKCA()
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(DDAFKJLJKMB);
		bool flag = dataById.CJFJOPHNDBB != 0;
		AEJKHIPKDNJ.KJKHOEOBEPE(flag);
		EJLIIOAIEDH.AGHHMENBCAK(flag);
		if (flag)
		{
			EJLIIOAIEDH.NLCFGJLNCPE(dataById.LFBPGBOGMCF);
			DDHNCGOFEIO();
		}
	}

	private void FNDPOPNPFMI(LoopGridViewItem FJBGLHBOJJI)
	{
		MNIOPINGLIN mNIOPINGLIN = new MNIOPINGLIN(FJBGLHBOJJI.HEBBAPGFALO);
		mNIOPINGLIN.JPPFKIJODAG(LFPKAMKDNLC);
		FJBGLHBOJJI.DMLAAAJAFLL = mNIOPINGLIN;
		NMADCNHILHG.Add(mNIOPINGLIN);
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		if (FJBGLHBOJJI.DMLAAAJAFLL is MNIOPINGLIN mNIOPINGLIN)
		{
			CNIHEGJDDHA item = AELPKJJDEGP.get_Item(JFDBEBMJNEE);
			mNIOPINGLIN.PKBKGFGNFBL((item, ADDKIFNONCJ.PFINJNBFBFG));
			mNIOPINGLIN.EDAMEKHKCFC(JFDBEBMJNEE);
			mNIOPINGLIN.ELDIHKOMLMD(Singleton<ANLAMDLLMCM>.Instance.IPBECCCBJOO(DDAFKJLJKMB));
			mNIOPINGLIN.OOBMAFNFHCM();
			if (ODDIPPEBJPF != null)
			{
				bool fFCOPOCHOGL = mNIOPINGLIN.AJCPPBPLIMA().IHCHOJFOAAJ == ODDIPPEBJPF.IHCHOJFOAAJ && JFDBEBMJNEE != NAECDLFKEGI;
				mNIOPINGLIN.DEPMLNAEOHB(fFCOPOCHOGL);
			}
			mNIOPINGLIN.NKKEJDKGIKJ(JFDBEBMJNEE == NAECDLFKEGI);
		}
	}

	private int LEMEGFGHHAB()
	{
		if (ODDIPPEBJPF == null)
		{
			return AELPKJJDEGP.Count - 1;
		}
		for (int i = 0; i < AELPKJJDEGP.Count; i++)
		{
			if (AELPKJJDEGP.get_Item(i).IHCHOJFOAAJ == ODDIPPEBJPF.IHCHOJFOAAJ)
			{
				return i;
			}
		}
		return AELPKJJDEGP.Count - 1;
	}

	private void AFHGCPOEEGC(GameObject PJIBLJBPEAO)
	{
		_ = 7;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void DMHGKCKPCJF()
	{
		NKMPMKEDGGJ();
		if (IHCCBBPKKLG())
		{
			return;
		}
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(ADDKIFNONCJ.HLGOBEKGCCA);
		if (dataById == null)
		{
			return;
		}
		FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.JCBIJCJMMHJ, ignoreEmpty: true);
		if (dataById2 == null || dataById2.COCEFBFAFOA() - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= 0)
		{
			return;
		}
		OHAAPFJNKMC = Singleton<GIFAMAJJIJH>.Instance.JFAHMKEFADA(dataById2.COCEFBFAFOA(), (object data) =>
		{
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(270144), (object a) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		});
	}

	private void LHBCDAODAKN()
	{
		if (NPCHHNHDMCO != null)
		{
			UITweenManager.KIGGLBFMIML(NPCHHNHDMCO);
			NPCHHNHDMCO = null;
		}
		if (DNFGFNJHNFF != null)
		{
			UITweenManager.KIGGLBFMIML(DNFGFNJHNFF);
			DNFGFNJHNFF = null;
		}
		DNFGFNJHNFF = CLIAHLKGDMK.CLKJNOICLFK();
		int nAECDLFKEGI = NAECDLFKEGI;
		NAECDLFKEGI = -1;
		CLIAHLKGDMK.OOBMAFNFHCM(nAECDLFKEGI);
	}

	private void FMCAHELBHNJ(MNIOPINGLIN OIAPNLFMIFI)
	{
		CNIHEGJDDHA cNIHEGJDDHA = OIAPNLFMIFI.AJCPPBPLIMA();
		if (cNIHEGJDDHA != null)
		{
			OIAPNLFMIFI.LIECKMJFODD(JMIBAFKJDJF: false);
			BGLJBHADDFN lCHDHKPOFMB = new BGLJBHADDFN(DDAFKJLJKMB, cNIHEGJDDHA.IHCHOJFOAAJ, IKEHOOHHIMD: true);
			FKBLBPKCFMH.FOCOEGDFKCG(DDAFKJLJKMB, 109u, (bool LAPECPONGPF) =>
			{
				LHBCDAODAKN();
			}, JAEMDMDODPI: true, lCHDHKPOFMB);
			CLIAHLKGDMK.OOBMAFNFHCM(NEBBAOFNJNH);
			CLIAHLKGDMK.OOBMAFNFHCM(NAECDLFKEGI);
			IGIDLPMAELI(OIAPNLFMIFI.MEEDMDMIPFM.transform.localPosition, OIAPNLFMIFI.JGHOMMNALCB);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		CGECMKLPJAO();
		DMHGKCKPCJF();
		DDHNCGOFEIO();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		DDAFKJLJKMB = ADDKIFNONCJ.HLGOBEKGCCA;
		Singleton<MGAKAMGODCN>.Instance.NJDKCLLEHIF = ADDKIFNONCJ.HLGOBEKGCCA;
		HLKODPCMKNO.CCBBBNMKEPO(ADDKIFNONCJ.HLGOBEKGCCA);
		OFCGONAHHGK = Singleton<MGAKAMGODCN>.Instance.KIDAGELIKBP(ADDKIFNONCJ.HLGOBEKGCCA, PIDFNONKNAN.transform);
		PIDFNONKNAN.enabled = false;
		NEBBAOFNJNH = -1;
		NAECDLFKEGI = -1;
		OABCBKACBDC oABCBKACBDC = OABCBKACBDC.ActivityStoryChallenge;
		CDPIKJODCFN.CJOBGLMBHBN hPEBKADCKGA = Singleton<NAPNGFEDADM>.Instance.DKBLOCMJINJ(ADDKIFNONCJ.LLGOKCKNIAB);
		uint iHPOKEPBKPG = Singleton<NAPNGFEDADM>.Instance.ICFLMLPCGLO(oABCBKACBDC, ADDKIFNONCJ.LLGOKCKNIAB, hPEBKADCKGA);
		uint nJEEJDIOPKA = 2u;
		CPCHHGOFGPK.ALFGLFCAOLK(MJNHLHOIFMD, ADDKIFNONCJ.LLGOKCKNIAB, nJEEJDIOPKA, (uint)oABCBKACBDC, iHPOKEPBKPG);
		PIGKLNGOKAG.text = Singleton<MGAKAMGODCN>.Instance.DBOHBLJILEI(ADDKIFNONCJ.HLGOBEKGCCA);
		GDBPLBKAJGP.text = Singleton<MGAKAMGODCN>.Instance.NHMLMIGCNKF(ADDKIFNONCJ.HLGOBEKGCCA);
		GGONFMFLAEI.color = Singleton<MGAKAMGODCN>.Instance.EIEMGDGIFBL(ADDKIFNONCJ.HLGOBEKGCCA);
		CLIAHLKGDMK.FNDPOPNPFMI = FNDPOPNPFMI;
		CLIAHLKGDMK.PLPAJEHLGFB = PLPAJEHLGFB;
		EJLIIOAIEDH = new CKIEDPPKGOA(POMMBMKFGKD);
		HKGCKPDAKCA();
		EJLIIOAIEDH.EGPJBLEJBEO((GameObject PJIBLJBPEAO) =>
		{
			DBGBILEOFDF.KEMMMEJEIFG lCHDHKPOFMB = new DBGBILEOFDF.KEMMMEJEIFG
			{
				JBNLGMDCFFI = DDAFKJLJKMB
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoryChapterHeroDialog, lCHDHKPOFMB);
		});
		GMDIKMGMOOP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
		MHCKECCEIAH.DCCGIKDBLPO(GMDIKMGMOOP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			_ = 7;
			/*Error near IL_0001: Unknown opcode: 0xED*/;
		};
		Singleton<MGAKAMGODCN>.Instance.PBGFKNJFALI(ADDKIFNONCJ.HLGOBEKGCCA, 1);
		Singleton<MessageSystemEx>.Instance.AddListener(1802u, GIEOBPPMBMK);
		Singleton<MessageSystemEx>.Instance.AddListener(1105u, AEPIBJBLBOK);
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		CGECMKLPJAO();
		int jFDBEBMJNEE = LEMEGFGHHAB();
		CLIAHLKGDMK.CHMBEHKCGJE(jFDBEBMJNEE);
		CLIAHLKGDMK.HCGEOCMKBIB();
		DMHGKCKPCJF();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		CGECMKLPJAO();
		if (AELPKJJDEGP.Count > 0)
		{
			int jFDBEBMJNEE = LEMEGFGHHAB();
			CLIAHLKGDMK.CHMBEHKCGJE(jFDBEBMJNEE);
		}
		CLIAHLKGDMK.HCGEOCMKBIB();
		DMHGKCKPCJF();
		DDHNCGOFEIO();
		OGCCPAOLIMG();
	}

	[CompilerGenerated]
	private void HNMFNAAKPCP()
	{
		LHBCDAODAKN();
	}

	private void OGCCPAOLIMG()
	{
		Dictionary<uint, uint> dictionary = Singleton<EEDEOLNDCFF>.Instance.EMCNOCFMHCL();
		if (dictionary.Count > 0)
		{
			PDOCNHDPILG.BNJHKHKPCJD(dictionary);
			Singleton<EEDEOLNDCFF>.Instance.MABDAOOKAAK();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(17))
		{
			DMHGKCKPCJF();
			DDHNCGOFEIO();
		}
	}

	protected override void FALCDMCOLAO()
	{
		if (NPCHHNHDMCO != null)
		{
			UITweenManager.KIGGLBFMIML(NPCHHNHDMCO);
			NPCHHNHDMCO = null;
		}
		if (DNFGFNJHNFF != null)
		{
			UITweenManager.KIGGLBFMIML(DNFGFNJHNFF);
			DNFGFNJHNFF = null;
		}
		CLIAHLKGDMK.NENPBJGEFNC();
		CLIAHLKGDMK.FNDPOPNPFMI = null;
		CLIAHLKGDMK.PLPAJEHLGFB = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(1802u, GIEOBPPMBMK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1105u, AEPIBJBLBOK);
		NAECDLFKEGI = -1;
		NEBBAOFNJNH = -1;
		foreach (MNIOPINGLIN item in NMADCNHILHG)
		{
			item.GCOIBHGFMOC();
		}
		NMADCNHILHG.Clear();
		DKHODDEONKL.DODMDJHCCPB(OFCGONAHHGK);
		AELPKJJDEGP.Clear();
		NKMPMKEDGGJ();
		Singleton<EEDEOLNDCFF>.Instance.MABDAOOKAAK();
		base.FALCDMCOLAO();
	}

	protected override void CGECMKLPJAO()
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(ADDKIFNONCJ.HLGOBEKGCCA);
		GDBPLBKAJGP.text = dataById?.DDBPIHKDGCM.EFBNCCHMFCE;
		GDBPLBKAJGP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
		PIGKLNGOKAG.text = dataById?.LOFOELMBDBM.EFBNCCHMFCE;
		GDBPLBKAJGP.color = Singleton<MGAKAMGODCN>.Instance.DPKHKDDNNIL(ADDKIFNONCJ.HLGOBEKGCCA);
		PIGKLNGOKAG.color = Singleton<MGAKAMGODCN>.Instance.BDBFNGGBJDI(ADDKIFNONCJ.HLGOBEKGCCA);
		bool jMIBAFKJDJF = Singleton<MGAKAMGODCN>.Instance.PIIGHMBKJPP(ADDKIFNONCJ.HLGOBEKGCCA);
		PIGKLNGOKAG.gameObject.KLCJCELOAKB(jMIBAFKJDJF);
		EKGKGMEMMGK.sprite = Singleton<MGAKAMGODCN>.Instance.JIACEAKKNHH(ADDKIFNONCJ.HLGOBEKGCCA);
		ODDIPPEBJPF = Singleton<ANLAMDLLMCM>.Instance.GFCIPLILEJM(ADDKIFNONCJ.HLGOBEKGCCA);
		AELPKJJDEGP.Clear();
		AELPKJJDEGP.AddRange(HOMJKCMHFCE.DDIKJJEAFPH(ADDKIFNONCJ.HLGOBEKGCCA, EPDPIGGHLGA: false));
		CLIAHLKGDMK.FHFAPLPACHG(AELPKJJDEGP.Count);
		CLIAHLKGDMK.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void KFEJNDJOOMF(bool LAPECPONGPF)
	{
		LHBCDAODAKN();
	}

	private void LFPKAMKDNLC(MNIOPINGLIN OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && !IHCCBBPKKLG())
		{
			int num = OIAPNLFMIFI.JGHOMMNALCB;
			if (NAECDLFKEGI == num)
			{
				LoggerHelper.Error("尝试选中已选中的Tab!!");
			}
			else if (num >= 0 && num < AELPKJJDEGP.Count)
			{
				EGOHICFILGN(OIAPNLFMIFI);
				NEBBAOFNJNH = NAECDLFKEGI;
				NAECDLFKEGI = num;
				FMCAHELBHNJ(OIAPNLFMIFI);
			}
		}
	}

	private void GIEOBPPMBMK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GMDIKMGMOOP.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
	}

	private bool IHCCBBPKKLG()
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(ADDKIFNONCJ.HLGOBEKGCCA);
		if (dataById == null)
		{
			return true;
		}
		return Singleton<MGAKAMGODCN>.Instance.GCBGJNMEKEH(dataById.PFINJNBFBFG, () =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		Singleton<MGAKAMGODCN>.Instance.OGFOIHOOLAM(DDAFKJLJKMB);
	}

	private void OONPCFFJLGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<MGAKAMGODCN>.Instance.OGFOIHOOLAM(DDAFKJLJKMB);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void INBCAKGPCNG()
	{
		base.INBCAKGPCNG();
		LuaBindingNew componentInChildren = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DMIKCECDGDC = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RewardRedPoint");
		GDBPLBKAJGP = componentInChildren.GMBACJEEACH<Text>("mText_ChapterName");
		FPEEIBOAPIJ = componentInChildren.GMBACJEEACH<Text>("mText_RewardNum");
		GJFKJBCODGE = componentInChildren.GMBACJEEACH<GFButton>("mBtn_ChapterReward");
		KNLOEPNJDIK = componentInChildren.GMBACJEEACH<Animator>("mAnimator_Root");
		OMBLGEKENFA = componentInChildren.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = componentInChildren.GMBACJEEACH<Button>("mBtn_Home");
		JIJFBPOCODN = componentInChildren.GMBACJEEACH<Button>("mBtn_Guide");
		NNOPGIEGMPN = componentInChildren.GMBACJEEACH<Component>("mTrans_DetailsList");
		EGIEPGNJBLH = componentInChildren.GMBACJEEACH<RectTransform>("mObject_RedPoint");
		PIDFNONKNAN = componentInChildren.GMBACJEEACH<BgScrollHelper>("mBgScrollHelper");
		MNKKBCOADOF = componentInChildren.GMBACJEEACH<Component>("mScrollRect_GrpDetailsList");
		KJKAMEKDEBF = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Bubble");
		GNMDEMAPHGN = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Received");
		LMBHCBGDEGI = componentInChildren.GMBACJEEACH<Text>("mText_RewardText");
		PECOHJBOCGA = componentInChildren.GMBACJEEACH<Image>("mImg_RewardIcon");
		GKKAJKLLHJB = componentInChildren.GMBACJEEACH<Text>("mText_RewardBubbleNum");
		HDNOCBKKKCH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		FADLIAOMDFA = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Reward");
		FFMKONOGMHJ = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Root");
		PEIJGHAGHEH = componentInChildren.GMBACJEEACH<Image>("mImg_QualityCor");
		PAFEGIPLCBN = componentInChildren.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		ECCDOLHOMAP = componentInChildren.GMBACJEEACH<CanvasGroup>("mCanvasGroup_DaiyanChapterPanel");
		AEJKHIPKDNJ = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Action");
		MAPPPADFFEB = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Challenge");
		GMDIKMGMOOP = componentInChildren.GMBACJEEACH<Button>("mBtn_CloseNew");
		CLIAHLKGDMK = componentInChildren.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_Challenge");
		ODMAPHHAGMC = componentInChildren.GMBACJEEACH<GFButton>("mBtn_Challenge");
		HFGHFMJGDEH = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_Content");
		PIGKLNGOKAG = componentInChildren.GMBACJEEACH<Text>("mText_ActivityText");
		GGONFMFLAEI = componentInChildren.GMBACJEEACH<Text>("mText_ChallengeText");
		EKGKGMEMMGK = componentInChildren.GMBACJEEACH<Image>("mImg_Dot");
		POMMBMKFGKD = componentInChildren.GMBACJEEACH<RectTransform>("mTrans_HeroMode");
		MAPPPADFFEB.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
		ADDKIFNONCJ = (LMPOGDFLNBF)MMCIMBBDCPD.CEGOMBCLFEM;
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = OONPCFFJLGJ;
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN).onClick = AEEILKBIADE;
		MHCKECCEIAH.DCCGIKDBLPO(ODMAPHHAGMC).onClick = AFHGCPOEEGC;
		Color color = Singleton<MGAKAMGODCN>.Instance.OHIBGBIBDHK(ADDKIFNONCJ.HLGOBEKGCCA);
		Image component = OMBLGEKENFA.transform.Find("IconNor").GetComponent<Image>();
		Image component2 = EOEFCKDNDBN.transform.Find("IconNor").GetComponent<Image>();
		component.color = color;
		component2.color = color;
	}

	[CompilerGenerated]
	private void NJOMJJDJABA(GameObject PJIBLJBPEAO)
	{
		_ = 7;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void AEEILKBIADE(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void EGOHICFILGN(MNIOPINGLIN OIAPNLFMIFI)
	{
		KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO();
		if (mCCHHLJGDBF != null && mCCHHLJGDBF.LLODOHKONNJ.NHKPCEKHMKG == 586)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(mCCHHLJGDBF);
			LHBCDAODAKN();
		}
	}

	private void AEPIBJBLBOK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GOJGJMMPJAG = true;
	}

	public PMNLBNJDBDB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}
}
