using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MAJOAGHHCEK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MEGNPFKBCJE
	{
		public bool CDOGHABEADK;

		public MEGNPFKBCJE()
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

	public class FFBEHAILIAH : IBNLLLOGGOM
	{
		private Action<CCLIEPEBJPB> DIHGGAKKAFA;

		public CCLIEPEBJPB GIOFAHDIIPH()
		{
			if (HEGOMCNBIKL == null || HEGOMCNBIKL.Count == 0 || MINCOOPPMND >= HEGOMCNBIKL.Count)
			{
				return null;
			}
			return HEGOMCNBIKL.get_Item(MINCOOPPMND);
		}

		public void LBMICNEJAMI(Action<CCLIEPEBJPB> GOFPMNFGALJ)
		{
			DIHGGAKKAFA = GOFPMNFGALJ;
		}

		public FFBEHAILIAH(List<CCLIEPEBJPB> IIDLDNBIBJA)
			: base(IIDLDNBIBJA)
		{
		}

		public override CCLIEPEBJPB MGOPHNFALDN(bool GNNMPHMIFFF)
		{
			CCLIEPEBJPB cCLIEPEBJPB = CEKFNEOMFLF(GNNMPHMIFFF);
			DIHGGAKKAFA?.Invoke(cCLIEPEBJPB);
			return cCLIEPEBJPB;
		}
	}

	private bool HILKPKEFGCD;

	private Transform DAJLMFKMLJK;

	private Transform GHMDICFLJLG;

	private Transform LDPBKBEMOHH;

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private List<CCLIEPEBJPB> EFFHJMDBPBN;

	private CCLIEPEBJPB CDCDKCBJPGI;

	private IBBDIFOJNDG EFEOOOPJFAL;

	private bool KEDLINPKNFJ;

	private ComScreenItemV2Weapon KPNDAMCKGHI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KLDJONFHKHM;

	private Text BALPIFAECBK;

	private Button APGAMIJCDHE;

	private GFButton NAOJFEMEPIJ;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private ScrollListChild EIOLKJPFNDD;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController OHLGHBMPEHA;

	private Animator KNLOEPNJDIK;

	private CanvasGroup PAFEGIPLCBN;

	private Text ALECGJNLLNK;

	private GFToggle NFEEGNCDKNL;

	private BarrackCameraManager JPLAOKPLEJF
	{
		get
		{
			_ = HILKPKEFGCD;
			return BarrackHelper.JPLAOKPLEJF;
		}
	}

	private KPAPOJAFCEN JNODPEICECO
	{
		get
		{
			if (!HILKPKEFGCD)
			{
				return BarrackHelper.JNODPEICECO;
			}
			return null;
		}
	}

	private void BDKNOKGCHKB()
	{
		GBABPAOAABH();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void LJMLHJDBNOH(CCLIEPEBJPB DMLAAAJAFLL)
	{
		CDCDKCBJPGI = DMLAAAJAFLL;
		MFIGKICNJOP();
	}

	private void EKIFFOHJCLB()
	{
		EFFHJMDBPBN?.Clear();
		EFFHJMDBPBN = new List<CCLIEPEBJPB>();
		long count = LKPKEOCIFAI.DGINJBPBGEM.Count;
		for (int i = 0; i < count; i++)
		{
			EJNIMGOPKGL dataByIndex = LKPKEOCIFAI.DGINJBPBGEM.GetDataByIndex(i);
			if (!dataByIndex.BDOACHPHOKE && Singleton<KOBBPNOHLFJ>.Instance.AOCOOLDHOKA(dataByIndex.IHCHOJFOAAJ))
			{
				CCLIEPEBJPB item = Singleton<KOBBPNOHLFJ>.Instance.FAEAMLEAFAJ(dataByIndex.IHCHOJFOAAJ);
				EFFHJMDBPBN.Add(item);
			}
		}
		int num = 0;
		foreach (CCLIEPEBJPB item2 in EFFHJMDBPBN)
		{
			if (Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, item2.JKBFIAPPDKF.IHCHOJFOAAJ))
			{
				num++;
			}
		}
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(410011) + HOMJKCMHFCE.OEFJKLGKDEC(410012, num, EFFHJMDBPBN.Count);
		OHLGHBMPEHA.FNDPOPNPFMI = IMEGMNLEKDE;
		OHLGHBMPEHA.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void PKBKGFGNFBL()
	{
		if (CDCDKCBJPGI.HLBEMDFFEFE != null)
		{
			KLDJONFHKHM.text = CDCDKCBJPGI.HLBEMDFFEFE.LOFOELMBDBM.EFBNCCHMFCE;
		}
		BALPIFAECBK.text = CDCDKCBJPGI.JKBFIAPPDKF.CBKAMNBKFLA.EFBNCCHMFCE;
		MFIGKICNJOP();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		PFICLEPBOCG();
		MFIGKICNJOP();
		int num = EFFHJMDBPBN.IndexOf(CDCDKCBJPGI);
		if (num >= 0)
		{
			LoopGridViewItem loopGridViewItem = OHLGHBMPEHA.LKJODPPBHEN(num);
			if (null == loopGridViewItem)
			{
				OHLGHBMPEHA.CHMBEHKCGJE(num);
			}
			else
			{
				OHLGHBMPEHA.HDEDIAFPEKN(num);
			}
			OHLGHBMPEHA.FFBODONHIOJ();
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DAJLMFKMLJK.KJKHOEOBEPE(JLDANEKNAAH: true);
		GHMDICFLJLG.KJKHOEOBEPE(JLDANEKNAAH: false);
		EFEOOOPJFAL?.CBIPHMHCHHI(HAGLNLAFGNA: false);
		EFEOOOPJFAL = null;
		CDCDKCBJPGI = null;
		EFFHJMDBPBN?.Clear();
		OHLGHBMPEHA.FHFAPLPACHG(0);
		Singleton<KELJMBAIJAC>.Instance.DLJCFKCDACF();
		Singleton<KELJMBAIJAC>.Instance.DHMKLAHFEDD();
		JPLAOKPLEJF.DEJNBOGKFLG();
		JNODPEICECO?.OEEGIHNKBGK(ECACABAAFDJ: true);
		Singleton<KELJMBAIJAC>.Instance.LDKOOJIPNPH();
		JPLAOKPLEJF.OFGMEIJKOIF.JMALAHJDJCK(DOPNDNCHIAB: false);
		if (null != KPNDAMCKGHI)
		{
			KPNDAMCKGHI.MHEEICBDOEE();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		EKIFFOHJCLB();
		LDHEBOHNDDC();
		GIDNNCFDGLB();
	}

	private void MFIGKICNJOP()
	{
		Singleton<KELJMBAIJAC>.Instance.LIHEPEOLCDH(() =>
		{
			MODKHCGLMJL(FOONEFDNIBD: true);
		});
		Singleton<KELJMBAIJAC>.Instance.ENOHOOMPAOA(() =>
		{
			MODKHCGLMJL(FOONEFDNIBD: false);
		});
		Singleton<KELJMBAIJAC>.Instance.KBPEOFBDIHK(CDCDKCBJPGI, EALCPMALNGP: false, DNAJHFILKBI: true, MGJCCLKOJLI: false);
		bool flag = Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, CDCDKCBJPGI.JKBFIAPPDKF.IHCHOJFOAAJ);
		Singleton<KELJMBAIJAC>.Instance.FADBCIJPLIH(!flag);
		LDPBKBEMOHH.gameObject.KJKHOEOBEPE(!flag);
		if (flag)
		{
			Singleton<KELJMBAIJAC>.Instance.CBMCAILKABF();
		}
		else
		{
			Singleton<KELJMBAIJAC>.Instance.JFLLFOBKDNC();
		}
	}

	[CompilerGenerated]
	private void DDCIOHKKLPP()
	{
		MODKHCGLMJL(FOONEFDNIBD: false);
	}

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	private void JAFCOOJINDB()
	{
		List<CCLIEPEBJPB> list = new List<CCLIEPEBJPB>();
		long count = LKPKEOCIFAI.DGINJBPBGEM.Count;
		for (int i = 0; i < count; i++)
		{
			EJNIMGOPKGL dataByIndex = LKPKEOCIFAI.DGINJBPBGEM.GetDataByIndex(i);
			if (!dataByIndex.BDOACHPHOKE && Singleton<KOBBPNOHLFJ>.Instance.AOCOOLDHOKA(dataByIndex.IHCHOJFOAAJ))
			{
				CCLIEPEBJPB item = Singleton<KOBBPNOHLFJ>.Instance.MCCIABBBANE(dataByIndex.IHCHOJFOAAJ);
				list.Add(item);
			}
		}
		List<CCLIEPEBJPB> list2;
		if (!KEDLINPKNFJ)
		{
			list2 = list.ToList();
		}
		else
		{
			list2 = new List<CCLIEPEBJPB>();
			foreach (CCLIEPEBJPB item2 in list)
			{
				if (Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, item2.CMJCEJMNODO))
				{
					list2.Add(item2);
				}
			}
		}
		KPNDAMCKGHI.MPCNKJNKGOL();
		KPNDAMCKGHI.ELJBEGGFCNM(list2);
		KPNDAMCKGHI.HJGEEPHJFBJ();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIWeaponShowDetailPanel);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(NAOJFEMEPIJ.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FFBEHAILIAH fFBEHAILIAH = new FFBEHAILIAH(EFFHJMDBPBN);
			fFBEHAILIAH.MINCOOPPMND = EFFHJMDBPBN.IndexOf(CDCDKCBJPGI);
			fFBEHAILIAH.LBMICNEJAMI((CCLIEPEBJPB DMLAAAJAFLL) =>
			{
				CDCDKCBJPGI = DMLAAAJAFLL;
				MFIGKICNJOP();
			});
			bool pCFOFONMFKO = Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, CDCDKCBJPGI.JKBFIAPPDKF.IHCHOJFOAAJ);
			KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
			{
				EICKOKPLAJM = CDCDKCBJPGI.JKBFIAPPDKF.IHCHOJFOAAJ,
				EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview,
				KNJHLACGNEB = fFBEHAILIAH,
				PCFOFONMFKO = pCFOFONMFKO
			});
		};
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	public MAJOAGHHCEK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is MEGNPFKBCJE mEGNPFKBCJE)
		{
			HILKPKEFGCD = mEGNPFKBCJE.CDOGHABEADK;
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void PFICLEPBOCG()
	{
		Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(HILKPKEFGCD ? OPAIOHOAACK.LobbyWeaponDetail : OPAIOHOAACK.Barrack);
		DAJLMFKMLJK.KJKHOEOBEPE(JLDANEKNAAH: false);
		GHMDICFLJLG.KJKHOEOBEPE(JLDANEKNAAH: true);
		JPLAOKPLEJF.PKMCADKMLAF(BBBNMHJHDJO.Weapon);
		Singleton<KELJMBAIJAC>.Instance.ADBEDPFPPGB(KELJMBAIJAC.DLCGLEACMJL.Overview, ICMIEHAKDDN: false);
		JPLAOKPLEJF.OFGMEIJKOIF.JMALAHJDJCK(DOPNDNCHIAB: true);
		JPLAOKPLEJF.CPOEAPPAFAB();
		JNODPEICECO?.OEEGIHNKBGK(ECACABAAFDJ: false);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KLDJONFHKHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponName");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		APGAMIJCDHE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_TouchPad");
		NAOJFEMEPIJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Preview");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OHLGHBMPEHA = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpWeaponList");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PAFEGIPLCBN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Root");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		NFEEGNCDKNL = EBPOFLJGDIC.GMBACJEEACH<GFToggle>("mToggle_Hold");
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		if (BFNMHCFDELN != APPKLJPNHMB.Show)
		{
			return;
		}
		IBBDIFOJNDG iBBDIFOJNDG = FJBGLHBOJJI.DMLAAAJAFLL as IBBDIFOJNDG;
		CCLIEPEBJPB cCLIEPEBJPB = EFFHJMDBPBN.get_Item(LMOJOLOLOCJ);
		if (iBBDIFOJNDG != null)
		{
			iBBDIFOJNDG.HGPHAOJIIHC(null, cCLIEPEBJPB, CFHIPHDPNFF, GIPKNPHAONB: false, AECNFHNBKEM: false);
			iBBDIFOJNDG.DINIBOOBFFP(HAGLNLAFGNA: false);
			iBBDIFOJNDG.LJAEABJONNK(HAGLNLAFGNA: false);
			iBBDIFOJNDG.CBIPHMHCHHI(HAGLNLAFGNA: false);
			bool flag = Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, cCLIEPEBJPB.JKBFIAPPDKF.IHCHOJFOAAJ);
			iBBDIFOJNDG.ILNKJDLPCLL(!flag);
			if ((CDCDKCBJPGI == null && LMOJOLOLOCJ == 0) || CDCDKCBJPGI == cCLIEPEBJPB)
			{
				CFHIPHDPNFF(iBBDIFOJNDG);
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		DAJLMFKMLJK = JPLAOKPLEJF.JIOEMOJHACM.transform.Find("Panel");
		GHMDICFLJLG = JPLAOKPLEJF.JIOEMOJHACM.transform.Find("WeaponShowDetailPanel");
		LDPBKBEMOHH = JPLAOKPLEJF.JIOEMOJHACM.transform.Find("WeaponShowDetailPanel/GrpLockIcon");
		PFICLEPBOCG();
		GBABPAOAABH();
	}

	private void AAJDNMBGJOI(bool JNFINIOCLBP)
	{
		KEDLINPKNFJ = JNFINIOCLBP;
		if (EFEOOOPJFAL != null)
		{
			EFEOOOPJFAL?.CBIPHMHCHHI(HAGLNLAFGNA: false);
			EFEOOOPJFAL = null;
		}
		JAFCOOJINDB();
		GBABPAOAABH();
	}

	private void MODKHCGLMJL(bool FOONEFDNIBD)
	{
		if (FOONEFDNIBD)
		{
			KNLOEPNJDIK.ResetTrigger(EKPALGJNNIE);
			KNLOEPNJDIK.SetTrigger(JFDGPGHLCKL);
		}
		else
		{
			KNLOEPNJDIK.ResetTrigger(JFDGPGHLCKL);
			KNLOEPNJDIK.SetTrigger(EKPALGJNNIE);
		}
		NAOJFEMEPIJ.enabled = !FOONEFDNIBD;
		NLHEFBAELJH.enabled = !FOONEFDNIBD;
		MKFMPMFFOLA.enabled = !FOONEFDNIBD;
		PAFEGIPLCBN.blocksRaycasts = !FOONEFDNIBD;
	}

	private void LDHEBOHNDDC()
	{
		KPNDAMCKGHI = Singleton<NNHAJKKJGGJ>.Instance.GIPMDINICKO(EIOLKJPFNDD.gameObject, EFFHJMDBPBN, BDKNOKGCHKB, null, MJFOEKIIKNI: false, false) as ComScreenItemV2Weapon;
		if (KPNDAMCKGHI != null)
		{
			KPNDAMCKGHI.IsDown = false;
			KPNDAMCKGHI.SortId = 220068;
			KPNDAMCKGHI.AKHPANHMLIF();
		}
	}

	private void GBABPAOAABH()
	{
		List<CCLIEPEBJPB> list = new List<CCLIEPEBJPB>();
		if (KPNDAMCKGHI.FNOOFEDENDP() is List<CCLIEPEBJPB> collection)
		{
			list.AddRange(collection);
		}
		EFFHJMDBPBN = list;
		if (CDCDKCBJPGI != null && !EFFHJMDBPBN.Contains(CDCDKCBJPGI))
		{
			CDCDKCBJPGI = null;
		}
		int count = list.Count;
		OHLGHBMPEHA.NDHGHLJMJKB = count;
		OHLGHBMPEHA.CHMBEHKCGJE(0);
		OHLGHBMPEHA.FFBODONHIOJ();
	}

	private void CFHIPHDPNFF(IBBDIFOJNDG HPEOGENMAGP)
	{
		EFEOOOPJFAL?.CBIPHMHCHHI(HAGLNLAFGNA: false);
		EFEOOOPJFAL = HPEOGENMAGP;
		EFEOOOPJFAL?.CBIPHMHCHHI(HAGLNLAFGNA: true);
		CDCDKCBJPGI = HPEOGENMAGP.CCLIEPEBJPB;
		PKBKGFGNFBL();
	}

	private void GIDNNCFDGLB()
	{
		NFEEGNCDKNL.LIBEDOBEFKF();
		NFEEGNCDKNL.isOn = false;
		NFEEGNCDKNL.onValueChanged.AddListener(AAJDNMBGJOI);
	}

	[CompilerGenerated]
	private void IBDGALABNFJ(GameObject PJIBLJBPEAO)
	{
		FFBEHAILIAH fFBEHAILIAH = new FFBEHAILIAH(EFFHJMDBPBN);
		fFBEHAILIAH.MINCOOPPMND = EFFHJMDBPBN.IndexOf(CDCDKCBJPGI);
		fFBEHAILIAH.LBMICNEJAMI((CCLIEPEBJPB DMLAAAJAFLL) =>
		{
			CDCDKCBJPGI = DMLAAAJAFLL;
			MFIGKICNJOP();
		});
		bool pCFOFONMFKO = Singleton<BJMKLHLNMJL>.Instance.PKDFMFKJBBC(20u, CDCDKCBJPGI.JKBFIAPPDKF.IHCHOJFOAAJ);
		KBFHKGOLKCE.BAOOBAKNEIN(new KCDMAMEOMKH.NBLICLCCCJK
		{
			EICKOKPLAJM = CDCDKCBJPGI.JKBFIAPPDKF.IHCHOJFOAAJ,
			EDAIHHBPMAL = KCDMAMEOMKH.BELKMBONICL.GachaPreview,
			KNJHLACGNEB = fFBEHAILIAH,
			PCFOFONMFKO = pCFOFONMFKO
		});
	}

	[CompilerGenerated]
	private void PIOKOBNEONL()
	{
		MODKHCGLMJL(FOONEFDNIBD: true);
	}
}
