using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POKADJOEFBK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class HJEHPACPHHL
	{
		public POKADJOEFBK _003C_003E4__this;

		public Action callback;

		internal void GAOOPNFJFHG(float value)
		{
			_003C_003E4__this.PAKMKIAJCOH.alpha = value;
		}

		public HJEHPACPHHL()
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

		internal void FHIOKKIKCBN()
		{
			callback?.Invoke();
		}

		internal float FEGIOOANKNA()
		{
			return _003C_003E4__this.PAKMKIAJCOH.alpha;
		}
	}

	[CompilerGenerated]
	private sealed class PHAPBHLIGGG
	{
		public POKADJOEFBK _003C_003E4__this;

		public uint loveId;

		public PHAPBHLIGGG()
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

		internal void GJCODMOJHNH(int ret)
		{
			if (ret == -1000001)
			{
				if (_003C_003E4__this.EPKCNLCKBAA.BJHIGAPDGBP == Singleton<CBKFICBBIIB>.Instance.EBDAJHPEPAB)
				{
					_003C_003E4__this.HAGPOJMOFNK.SetInteger("IntLight", 1);
					_003C_003E4__this.EBPOFLJGDIC.MCLAGDIJIDN(_003C_003E4__this.FLNFJBPAKJG, 710076);
				}
				else
				{
					_003C_003E4__this.HAGPOJMOFNK.SetInteger("IntLight", 0);
					_003C_003E4__this.EBPOFLJGDIC.MCLAGDIJIDN(_003C_003E4__this.FLNFJBPAKJG, 710034);
				}
				if (loveId != 0)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(280025));
				}
				_003C_003E4__this.IEMGPEGAELI.BBAHFHJFANH();
			}
		}
	}

	private NLLOAOELOLN IEMGPEGAELI;

	private EOICOPLMKAL EPKCNLCKBAA;

	private CLHFHGJABNF CBNKLIMPCHG;

	private bool LNBLKFEMIBK;

	private bool IKANENPOEDJ;

	private bool OMKMEHJIMOF;

	private List<ENPKDDDCOJI> POFAOOAGIPB = new List<ENPKDDDCOJI>();

	private AJKNCHEJGEA JABINNLCKIC;

	private bool LKFDLGMOBJL;

	private float BGOONPHKECD;

	private uint BFJFHPGELNF;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private GFButton KCJKGAOLOFC;

	private Text MDPHBEDHNFI;

	private RectTransform JPPDDIIHIAB;

	private RectTransform FMMHHDAFLAK;

	private ScrollListChild NKICGCLOJEB;

	private RectTransform HLIDBIPDJLD;

	private GFButton AFEODGDFMED;

	private GFButton NFDNEGGGONC;

	private RectTransform MDDJDMHGPPO;

	private RectTransform OPDKEBNHCKJ;

	private RectTransform PAPPKKDMJKA;

	private Button APGAMIJCDHE;

	private RectTransform DDKJEHBNIIB;

	private Animator PMDCOHBLHLO;

	private TouchPad MOGMAAEJBAB;

	private RectTransform HDNOCBKKKCH;

	private Text ALECGJNLLNK;

	private GFButton ECCGDOGNDBE;

	private RectTransform ALNGOPFLMAD;

	private RectTransform NCHBMDOMGEG;

	private Animator HAGPOJMOFNK;

	private RectTransform HAEGLHJDGDA;

	private RectTransform FLNFJBPAKJG;

	private ScrollListChild CLLEPEPAIFO;

	private Image IOOFCPOJJLG;

	private CanvasGroup PAKMKIAJCOH;

	private Animator KNLOEPNJDIK;

	private void LJMDALJKLAI()
	{
		for (int i = 0; i < 4; i++)
		{
			ENPKDDDCOJI eNPKDDDCOJI;
			if (POFAOOAGIPB.Count <= i)
			{
				eNPKDDDCOJI = new ENPKDDDCOJI(NKICGCLOJEB.GHHMGPGKEBD());
				POFAOOAGIPB.Add(eNPKDDDCOJI);
			}
			else
			{
				eNPKDDDCOJI = POFAOOAGIPB.get_Item(i);
			}
			switch (i)
			{
			case 0:
				eNPKDDDCOJI.FAKAFFOENGB(HOMJKCMHFCE.OEFJKLGKDEC(280020));
				eNPKDDDCOJI.LIECKMJFODD(JMIBAFKJDJF: false);
				eNPKDDDCOJI.HACMGHNIMIE("Icon_DormFunction_Behaviour");
				eNPKDDDCOJI.AGHHMENBCAK(IDJOLHPECMD: true);
				eNPKDDDCOJI.BAIMCHGAJMC(() =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormChrBehaviourPanel);
				});
				continue;
			case 1:
				eNPKDDDCOJI.FAKAFFOENGB(HOMJKCMHFCE.OEFJKLGKDEC(280021));
				eNPKDDDCOJI.HACMGHNIMIE("Icon_DormFunction_Skin");
				eNPKDDDCOJI.AGHHMENBCAK(IDJOLHPECMD: true);
				eNPKDDDCOJI.BAIMCHGAJMC(() =>
				{
					Singleton<CBKFICBBIIB>.Instance.JODKNCIENOE = true;
					object[] lCHDHKPOFMB = new object[1] { EPKCNLCKBAA };
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormSkinChangePanel, lCHDHKPOFMB);
				});
				continue;
			case 2:
				eNPKDDDCOJI.FAKAFFOENGB(HOMJKCMHFCE.OEFJKLGKDEC(300001));
				eNPKDDDCOJI.HACMGHNIMIE("Icon_DormFunction_Record");
				eNPKDDDCOJI.BAIMCHGAJMC(() =>
				{
					if (!LNBLKFEMIBK)
					{
						PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(103051));
					}
					else
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormArchivesCenterSelectPanel);
					}
				});
				continue;
			}
			eNPKDDDCOJI.FAKAFFOENGB(HOMJKCMHFCE.OEFJKLGKDEC(300002));
			eNPKDDDCOJI.HACMGHNIMIE("Icon_DormFunction_Gift");
			eNPKDDDCOJI.GEDICHJCIBN(JMIBAFKJDJF: false);
			eNPKDDDCOJI.BAIMCHGAJMC(() =>
			{
				if (!LNBLKFEMIBK)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(103051));
				}
				else
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormGiftPanel);
				}
			});
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		KCJKGAOLOFC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Visual");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		JPPDDIIHIAB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconFavor");
		FMMHHDAFLAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_IconNormal");
		NKICGCLOJEB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabFunctionList");
		HLIDBIPDJLD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_L");
		AFEODGDFMED = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnChrChange");
		NFDNEGGGONC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Feel");
		MDDJDMHGPPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NormalFeel");
		OPDKEBNHCKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_FavorFeel");
		PAPPKKDMJKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTransChr_RedPoint");
		APGAMIJCDHE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_TouchPad");
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		PMDCOHBLHLO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Feel");
		MOGMAAEJBAB = EBPOFLJGDIC.GMBACJEEACH<TouchPad>("mTouchPad");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		ECCGDOGNDBE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpFeel");
		ALNGOPFLMAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Love");
		NCHBMDOMGEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Vow");
		HAGPOJMOFNK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_BtnFavor");
		HAEGLHJDGDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Inter");
		FLNFJBPAKJG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PS_Favor");
		CLLEPEPAIFO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ComChrSelect");
		IOOFCPOJJLG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgBlack");
		PAKMKIAJCOH = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ImgBlack");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void DMBFCHCCDFK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GCBCNBCIJCO();
		KNLOEPNJDIK.SetTrigger("Switch_Out");
		FEICKKOMCGA(MCHCBNJDIDL: true, 0.5f);
	}

	private void FEICKKOMCGA(bool MCHCBNJDIDL, float LMPKNNDBFFF, Action JJKNCOLEFOO = null)
	{
		HJEHPACPHHL CS_0024_003C_003E8__locals5 = new HJEHPACPHHL();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		DLODMMBEMDK(!MCHCBNJDIDL);
		IOOFCPOJJLG.raycastTarget = MCHCBNJDIDL;
		DOTween.To(() => CS_0024_003C_003E8__locals5._003C_003E4__this.PAKMKIAJCOH.alpha, (float value) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.PAKMKIAJCOH.alpha = value;
		}, MCHCBNJDIDL ? 1 : 0, LMPKNNDBFFF).SetEase(Ease.Linear).OnStepComplete(() =>
		{
			CS_0024_003C_003E8__locals5.callback?.Invoke();
		});
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
		IIIMFDMEEJH();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		IEMGPEGAELI?.JMKDJIDEIFL(HDLCPDJDIEG: false);
	}

	private void LAPJKEEMGFK()
	{
		if (POFAOOAGIPB.Count > 2)
		{
			POFAOOAGIPB.get_Item(2).FPKLOCCELIG(LNBLKFEMIBK);
		}
		if (POFAOOAGIPB.Count > 3)
		{
			POFAOOAGIPB.get_Item(3).FPKLOCCELIG(LNBLKFEMIBK);
			POFAOOAGIPB.get_Item(3).AGHHMENBCAK(IKANENPOEDJ);
		}
	}

	public POKADJOEFBK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		EIJFLKEIEOB = false;
		DLODMMBEMDK(NGADOECMJMP: false);
		if (Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME)
		{
			Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP().FCHGPGONDMM(HAMJCPFIONN: false);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.3f);
		}
	}

	[CompilerGenerated]
	private void OMFJHLNNAKH()
	{
		if (!LNBLKFEMIBK)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(103051));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormArchivesCenterSelectPanel);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		if (Singleton<CBKFICBBIIB>.Instance.GJNCGEKHEFP)
		{
			Singleton<KOOODOBOGBA>.Instance.CCCAGDFBFGD(GMAAODLDPNI: false, 0.5f);
			Singleton<CBKFICBBIIB>.Instance.GJNCGEKHEFP = false;
		}
		Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
		LoungeHelper.OKCIGDAPKMO.FHFDFDFFOLH(LHAKAMMMCHM: true);
		BLNADMDHGNK();
		LAPJKEEMGFK();
		IEMGPEGAELI.PAKDFLPCMOL();
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = false;
	}

	public void JMIMJLGFKGJ()
	{
		if (POFAOOAGIPB.Count > 3)
		{
			POFAOOAGIPB.get_Item(1).LIECKMJFODD(Singleton<CPEBOKAGMIK>.Instance.INAIFCABLOA((uint)EPKCNLCKBAA.IHCHOJFOAAJ));
			if (LNBLKFEMIBK)
			{
				POFAOOAGIPB.get_Item(2).LIECKMJFODD(Singleton<CBKFICBBIIB>.Instance.NCGHMAOHMAB(0) || Singleton<CBKFICBBIIB>.Instance.NCGHMAOHMAB(1) || Singleton<CBKFICBBIIB>.Instance.NCGHMAOHMAB(2));
				POFAOOAGIPB.get_Item(3).LIECKMJFODD(Singleton<CBKFICBBIIB>.Instance.FMGEAHCJOCF(EPKCNLCKBAA));
			}
			else
			{
				POFAOOAGIPB.get_Item(2).LIECKMJFODD(JMIBAFKJDJF: false);
				POFAOOAGIPB.get_Item(3).LIECKMJFODD(JMIBAFKJDJF: false);
			}
		}
		PAPPKKDMJKA.KJKHOEOBEPE(Singleton<CBKFICBBIIB>.Instance.DIMKCIDADFG());
		HDNOCBKKKCH.KJKHOEOBEPE(Singleton<CBKFICBBIIB>.Instance.KJOAFJPIJEI((uint)EPKCNLCKBAA.IHCHOJFOAAJ));
	}

	public void NPINKNGNHGO()
	{
		PHAPBHLIGGG CS_0024_003C_003E8__locals14 = new PHAPBHLIGGG();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.loveId = (uint)EPKCNLCKBAA.BJHIGAPDGBP;
		if (CS_0024_003C_003E8__locals14.loveId == Singleton<CBKFICBBIIB>.Instance.EBDAJHPEPAB)
		{
			CS_0024_003C_003E8__locals14.loveId = 0u;
		}
		Singleton<CBKFICBBIIB>.Instance.KGFPNLDIBIE(CS_0024_003C_003E8__locals14.loveId, (int ret) =>
		{
			if (ret == -1000001)
			{
				if (CS_0024_003C_003E8__locals14._003C_003E4__this.EPKCNLCKBAA.BJHIGAPDGBP == Singleton<CBKFICBBIIB>.Instance.EBDAJHPEPAB)
				{
					CS_0024_003C_003E8__locals14._003C_003E4__this.HAGPOJMOFNK.SetInteger("IntLight", 1);
					CS_0024_003C_003E8__locals14._003C_003E4__this.EBPOFLJGDIC.MCLAGDIJIDN(CS_0024_003C_003E8__locals14._003C_003E4__this.FLNFJBPAKJG, 710076);
				}
				else
				{
					CS_0024_003C_003E8__locals14._003C_003E4__this.HAGPOJMOFNK.SetInteger("IntLight", 0);
					CS_0024_003C_003E8__locals14._003C_003E4__this.EBPOFLJGDIC.MCLAGDIJIDN(CS_0024_003C_003E8__locals14._003C_003E4__this.FLNFJBPAKJG, 710034);
				}
				if (CS_0024_003C_003E8__locals14.loveId != 0)
				{
					PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(280025));
				}
				CS_0024_003C_003E8__locals14._003C_003E4__this.IEMGPEGAELI.BBAHFHJFANH();
			}
		});
	}

	[CompilerGenerated]
	private void DEMJFIGNCNE()
	{
		if (!LNBLKFEMIBK)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(103051));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormGiftPanel);
		}
	}

	protected override void EOOJECNCONI(IMHOCDOPHBO MKNJOJLENFF, bool LNNJAJPDCIK)
	{
		if (LNNJAJPDCIK)
		{
			LoungeHelper.OKCIGDAPKMO.JMCKOMCKCMH(ENJJOABNCPO: true);
			LKFDLGMOBJL = Physics.autoSimulation;
			LoungeHelper.ILNFNOGCAIG(DOPNDNCHIAB: false);
			Singleton<CBKFICBBIIB>.Instance.LKNDMLLFEOM(ONMEDFCHEMJ: false);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		HJOMJBKODMC();
		LJMDALJKLAI();
		KPLJEFKLCHA();
		BLNADMDHGNK();
		MNGCLALLKIK();
		Singleton<FHBNACNALEO>.Instance.HPBHHHLIENN();
	}

	private void PMHPNGHHMKA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BLNADMDHGNK();
		LAPJKEEMGFK();
		MNGCLALLKIK();
		KNLOEPNJDIK.SetTrigger("Switch_In");
		FEICKKOMCGA(MCHCBNJDIDL: false, 0.5f);
	}

	private void GCBCNBCIJCO()
	{
		if (BFJFHPGELNF != 0)
		{
			PEPDMKLHNMH pEPDMKLHNMH = new PEPDMKLHNMH(2u, BFJFHPGELNF, BGOONPHKECD, Singleton<CBKFICBBIIB>.Instance.BCBECHGEIGO(BFJFHPGELNF));
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OnLoungeLog, null, pEPDMKLHNMH);
		}
	}

	private void OCIFBHCGKJD()
	{
		_ = 6;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GCBCNBCIJCO();
		EBPOFLJGDIC.BOMPAAMLPKN();
		if (!Singleton<CBKFICBBIIB>.Instance.CEIIPPLLHKO)
		{
			Singleton<CBKFICBBIIB>.Instance.CEIIPPLLHKO = false;
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
		}
		LoungeHelper.ILNFNOGCAIG(LKFDLGMOBJL);
		Singleton<CBKFICBBIIB>.Instance.BIOLPLNOJDC();
		LoungeHelper.OKCIGDAPKMO.LAGIDKAGKLF();
		Singleton<CBKFICBBIIB>.Instance.LKNDMLLFEOM(ONMEDFCHEMJ: false);
		Singleton<CBKFICBBIIB>.Instance.OJKGJDMCGOB(LFPGDIIJMKF: false);
		for (int num = POFAOOAGIPB.Count - 1; num >= 0; num--)
		{
			POFAOOAGIPB.get_Item(num).MHEEICBDOEE();
		}
		POFAOOAGIPB.Clear();
		IIIMFDMEEJH();
		LoungeHelper.OKCIGDAPKMO.JMCKOMCKCMH(ENJJOABNCPO: false);
		if (Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF && Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM == EBENCENPCAO.CPDENFHDEBP)
		{
			Singleton<CBKFICBBIIB>.Instance.GGMBBFPLMHH();
			Singleton<FBMILMFLJFI>.Instance.PKNMDDKMCLH()?.IEHELNOGDLE(Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM);
			Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: true);
		}
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = true;
		Singleton<CBKFICBBIIB>.Instance.MCNMBNMMNOD();
		if (LobbyHelper.CPNLJKGNMAK() && !MonoSingleton<LobbyHelper>.IMEHFOJFKKB.isHallScene)
		{
			EFBEJOEMLPE eFBEJOEMLPE = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<EFBEJOEMLPE>();
			if (eFBEJOEMLPE != null)
			{
				Singleton<FBMILMFLJFI>.Instance.FANDBEMGLCM(eFBEJOEMLPE);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(BEPKGMHGKDF.ChangeGunLobbySkinOrPart, null, null);
		}
	}

	public void JJLIICHGMAP()
	{
		if (EPKCNLCKBAA.BJHIGAPDGBP == Singleton<CBKFICBBIIB>.Instance.EBDAJHPEPAB)
		{
			HAGPOJMOFNK.SetInteger("IntLight", 2);
			EBPOFLJGDIC.MCLAGDIJIDN(FLNFJBPAKJG, 710076);
		}
		else
		{
			HAGPOJMOFNK.SetInteger("IntLight", 0);
			EBPOFLJGDIC.MCLAGDIJIDN(FLNFJBPAKJG, 710034);
		}
	}

	private void KPLJEFKLCHA()
	{
		if (IEMGPEGAELI == null)
		{
			IEMGPEGAELI = new NLLOAOELOLN(CLLEPEPAIFO.GHHMGPGKEBD());
		}
		IEMGPEGAELI.JMLBIHFIGJC();
		IEMGPEGAELI.JMKDJIDEIFL(HDLCPDJDIEG: false);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		BGOONPHKECD += Time.deltaTime;
	}

	private void MNGCLALLKIK()
	{
		BGOONPHKECD = 0f;
		BFJFHPGELNF = Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH();
		PEPDMKLHNMH pEPDMKLHNMH = new PEPDMKLHNMH(1u, BFJFHPGELNF, BGOONPHKECD, Singleton<CBKFICBBIIB>.Instance.BCBECHGEIGO(BFJFHPGELNF));
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.OnLoungeLog, null, pEPDMKLHNMH);
		Singleton<CBKFICBBIIB>.Instance.DCFENOPGAOB(BFJFHPGELNF);
	}

	[CompilerGenerated]
	private void BIOCKLPEGEI(GameObject PJIBLJBPEAO)
	{
		NPINKNGNHGO();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
		BLNADMDHGNK();
		LAPJKEEMGFK();
		IEMGPEGAELI.BBAHFHJFANH();
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = false;
	}

	[CompilerGenerated]
	private void AIKEPBHHLFH()
	{
		Singleton<CBKFICBBIIB>.Instance.JODKNCIENOE = true;
		object[] lCHDHKPOFMB = new object[1] { EPKCNLCKBAA };
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormSkinChangePanel, lCHDHKPOFMB);
	}

	private unsafe void HJOMJBKODMC()
	{
		MLMKNPCIAIB(MHLBHAGNBMO.ModelRemoved, DMBFCHCCDFK);
		MLMKNPCIAIB(MHLBHAGNBMO.ModelChanged, PMHPNGHHMKA);
		OMBLGEKENFA.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			LoungeHelper.JPDJAOLLJPE.MELLBHMPEDF();
			Singleton<CBKFICBBIIB>.Instance.CEIIPPLLHKO = false;
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
		EOEFCKDNDBN.HNHNMLLJGOI((GameObject go) =>
		{
			LoungeHelper.JPDJAOLLJPE.MELLBHMPEDF();
			Singleton<CBKFICBBIIB>.Instance.CEIIPPLLHKO = false;
			Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = true;
			Singleton<KOOODOBOGBA>.Instance.CDKNLJENFCO();
		});
		KCJKGAOLOFC.HNHNMLLJGOI((GameObject go) =>
		{
			if (/*Error near IL_0004: Stack underflow*/ != /*Error: ldloc 64 (out-of-bounds)*/)
			{
				if (/*Error near IL_0036: Stack underflow*/ > /*Error near IL_0036: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0036: starg 29 (out-of-bounds)*/;
				/*Error: End of method reached without returning.*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000b: starg 79 (out-of-bounds)*/;
			if (/*Error near IL_000f: Stack underflow*/ < /*Error near IL_000f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0014: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(float*)4;
			/*Error near IL_0018: Invalid branch target*/;
		});
		NFDNEGGGONC.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			NPINKNGNHGO();
		});
		ECCGDOGNDBE.HNHNMLLJGOI((GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormLoveRewardDialog, false);
		});
		MOGMAAEJBAB.PointerDownHandler = (PointerEventData eventData) =>
		{
			Singleton<IMKEPHDNLPG>.Instance.CPIKNGNMFGK(eventData);
		};
		AFEODGDFMED.KJKHOEOBEPE(JLDANEKNAAH: false);
		EBPOFLJGDIC.HEGNACLEPMC(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square, HAEGLHJDGDA, OCIFBHCGKJD);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		LAPJKEEMGFK();
		if (LoungeHelper.OKCIGDAPKMO != null)
		{
			LoungeHelper.OKCIGDAPKMO.isDebug = false;
		}
		else
		{
			IIIMFDMEEJH();
			JABINNLCKIC = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object x) =>
			{
				if (LoungeHelper.OKCIGDAPKMO != null)
				{
					LoungeHelper.OKCIGDAPKMO.isDebug = false;
				}
			});
		}
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = false;
		DLODMMBEMDK(NGADOECMJMP: true);
		if (Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME)
		{
			Singleton<CBKFICBBIIB>.Instance.OAOIOBPIPME = false;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.3f, () =>
			{
				Singleton<FBMILMFLJFI>.Instance.PMGKAGLNBOP().FCHGPGONDMM(HAMJCPFIONN: true);
			}, Ease.InOutSine);
		}
	}

	public void BLNADMDHGNK()
	{
		EPKCNLCKBAA = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		if (EPKCNLCKBAA != null)
		{
			LNBLKFEMIBK = Singleton<CBKFICBBIIB>.Instance.CCKMLEKLIOA((uint)EPKCNLCKBAA.IHCHOJFOAAJ);
			IKANENPOEDJ = Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100019) == 1;
			CBNKLIMPCHG = EPKCNLCKBAA.FFHKAFDGNAD;
			if (CBNKLIMPCHG != null)
			{
				MDPHBEDHNFI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(280019), CBNKLIMPCHG.LOFOELMBDBM.EFBNCCHMFCE);
			}
			if (EPKCNLCKBAA.GNJKHHNHNDO != null)
			{
				OMKMEHJIMOF = EPKCNLCKBAA.GNJKHHNHNDO.HJHIMCMNHJD;
				ALECGJNLLNK.text = $"0{EPKCNLCKBAA.GNJKHHNHNDO.IKFEJIEOGIP}";
			}
			else
			{
				ALECGJNLLNK.text = "0";
			}
			ALNGOPFLMAD.KJKHOEOBEPE(LNBLKFEMIBK && !OMKMEHJIMOF && IKANENPOEDJ);
			NCHBMDOMGEG.KJKHOEOBEPE(LNBLKFEMIBK && OMKMEHJIMOF && IKANENPOEDJ);
			ECCGDOGNDBE.KJKHOEOBEPE(LNBLKFEMIBK && IKANENPOEDJ);
			JMIMJLGFKGJ();
			JJLIICHGMAP();
		}
	}

	public void IIIMFDMEEJH()
	{
		if (JABINNLCKIC != null)
		{
			JABINNLCKIC.OFCHJEBIIKP();
			JABINNLCKIC = null;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
		Singleton<CBKFICBBIIB>.Instance.GGJMKBAOFNF = false;
		LoungeHelper.OKCIGDAPKMO.CameraPreObj.PDLJLNELPNK();
		LoungeHelper.OKCIGDAPKMO.enabled = true;
		Singleton<CBKFICBBIIB>.Instance.OKNJGAMIAAF = false;
	}

	[CompilerGenerated]
	private void IPALDNOKCDK(GameObject PJIBLJBPEAO)
	{
		LoungeHelper.JPDJAOLLJPE.MELLBHMPEDF();
		Singleton<CBKFICBBIIB>.Instance.CEIIPPLLHKO = false;
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
