using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using Utage;
using XLua.LuaUiBind;

public class CBLKCEHEMLA : PAGBNLMPGGO
{
	public class IEKDLMKLIJL
	{
		public LDLDDKKCPLH PKHLELKHHIC;

		public Action JHACCJGBIGH;

		public IEKDLMKLIJL(LDLDDKKCPLH AEMNBFLDPLA, Action ANAMAJMJKBF = null)
		{
			PKHLELKHHIC = AEMNBFLDPLA;
			JHACCJGBIGH = ANAMAJMJKBF;
		}
	}

	[CompilerGenerated]
	private sealed class HHONDDCONPH
	{
		public CBLKCEHEMLA _003C_003E4__this;

		public GameObject btn;

		public HHONDDCONPH()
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

		internal void FBGFGDBACAH(object _)
		{
			_003C_003E4__this.DHKANLEIBBF(btn);
		}

		internal void HEECLOENELE(object _)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)_003C_003E4__this.AEMNBFLDPLA.KMDJNEJNOAM);
		}

		internal void KEFHIOMNMJG(object _)
		{
			_003C_003E4__this.JBPKCCPHNCO();
		}
	}

	private OHIHBBAEOBM EHFHBACJHIG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private ScrollListChild HJPCHFAGFPM;

	private Button GDAFPBPJKPG;

	private Image BPONGNCGKKB;

	private Text GPKHIHDGBNO;

	private Text JLANDIPLNBF;

	private SuperGridScrollerController ELNIFPGLPPO;

	private Text ABPELBDGDDL;

	private RectTransform HBKALKAHNIK;

	private Text GMDNGJAEOBJ;

	private RectTransform OKLDBLBAHGG;

	private RectTransform KPLMBLGFGHB;

	private RectTransform NLCPIPOFGGN;

	private RectTransform GPODBHLHPDP;

	private Text AEAEMNGPIFA;

	private Text MCKDIJJNMLD;

	private Component IPIKCNCHHGC;

	private Text KGDHIMANOEB;

	private Text DFAKDOIGNLB;

	private GFButton PLBJEPNIECL;

	private GFButton HNCECJCGPHD;

	private Animator BIDJKONIEIL;

	private Animator BGEDBKPHFGC;

	private Text ALMDGALNGOA;

	private Text JHGDBLBNBAK;

	private RectTransform JPIDCEPDCAO;

	private Button CLGCPGOHAND;

	private ScrollListChild GNAPAAFLBIM;

	private RectTransform PPMDFHMGJJI;

	private Text LNEJPONACNL;

	private Image LMOJAIEHJMC;

	private Image LGKCGGMGLAH;

	private RectTransform DLABECIBKKA;

	private Image GCLAMIDCKEG;

	private RectTransform DPFPGPIKACP;

	private Image GHAHPDCFJOK;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1381u, CJOOFPOCMDN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(130004u, DEHBKDCEJAK);
		if (EHFHBACJHIG != null)
		{
			EHFHBACJHIG.MHEEICBDOEE();
			EHFHBACJHIG = null;
		}
	}

	private void MPDFHKBEHBP(GameObject ILBHDFODPJI)
	{
		HHONDDCONPH CS_0024_003C_003E8__locals7 = new HHONDDCONPH();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.btn = ILBHDFODPJI;
		if (PCDLFIPIEOC.DINPLDJLGLK(AEMNBFLDPLA.IHCHOJFOAAJ) && AEMNBFLDPLA.NDNLKANMBJF().NNIGEIDJMFH == 2)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(AEMNBFLDPLA.NDNLKANMBJF().EPAKHCCCINF);
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(279050), HOMJKCMHFCE.OEFJKLGKDEC(279051, ColorUtil.AddColorTag(dataById.LOFOELMBDBM.EFBNCCHMFCE, HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL))), (object _) =>
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP((int)CS_0024_003C_003E8__locals7._003C_003E4__this.AEMNBFLDPLA.KMDJNEJNOAM);
			}, (object _) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.DHKANLEIBBF(CS_0024_003C_003E8__locals7.btn);
			}, (object _) =>
			{
			}, HOMJKCMHFCE.OEFJKLGKDEC(279053), HOMJKCMHFCE.OEFJKLGKDEC(279052));
		}
		else if (EHFHBACJHIG != null && EHFHBACJHIG.PKHLELKHHIC != null && EHFHBACJHIG.PKHLELKHHIC.IHCHOJFOAAJ == AEMNBFLDPLA.IHCHOJFOAAJ && !AEMNBFLDPLA.ODNAMBKBKGN(GMALPIDMFKE.DiscountTicket))
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(106314), (object _) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.JBPKCCPHNCO();
			});
		}
		else
		{
			DHKANLEIBBF(CS_0024_003C_003E8__locals7.btn);
		}
	}

	private void CBABOGICKJC()
	{
		if (CJHOKEMBKMF.CFACBHFGIJJ)
		{
			LMOJAIEHJMC.sprite = APCFNMEIDEM.JDOODAFMHIC(CJHOKEMBKMF.ODKBAMLOAGJ);
			LGKCGGMGLAH.sprite = APCFNMEIDEM.JDOODAFMHIC(CJHOKEMBKMF.ODKBAMLOAGJ);
		}
		bool flag = GEFIEKLMCHL.CFACBHFGIJJ && !GEFIEKLMCHL.NCKMBNOAKOC;
		DLABECIBKKA.KJKHOEOBEPE(flag);
		DPFPGPIKACP.KJKHOEOBEPE(flag);
		if (flag)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(GEFIEKLMCHL.ODKBAMLOAGJ);
			GHAHPDCFJOK.sprite = APCFNMEIDEM.JDOODAFMHIC(GEFIEKLMCHL.ODKBAMLOAGJ);
		}
		ABPELBDGDDL.KJKHOEOBEPE(GEFIEKLMCHL.CFACBHFGIJJ);
		HBKALKAHNIK.KJKHOEOBEPE(GEFIEKLMCHL.CFACBHFGIJJ);
		PLBJEPNIECL.KJKHOEOBEPE(GEFIEKLMCHL.CFACBHFGIJJ);
		if (GEFIEKLMCHL.CFACBHFGIJJ)
		{
			string text = (GEFIEKLMCHL.NCKMBNOAKOC ? GEFIEKLMCHL.EHEDKCFBMOH : GEFIEKLMCHL.EKOENOGDBJP);
			ABPELBDGDDL.text = text;
			KGDHIMANOEB.text = text;
			ALMDGALNGOA.KJKHOEOBEPE(GEFIEKLMCHL.FPBDBBMMKPM);
			ALMDGALNGOA.text = GEFIEKLMCHL.PBLEOLLEPFM;
		}
		GMDNGJAEOBJ.text = CJHOKEMBKMF.EKOENOGDBJP;
		DFAKDOIGNLB.text = CJHOKEMBKMF.EKOENOGDBJP;
		JHGDBLBNBAK.KJKHOEOBEPE(CJHOKEMBKMF.FPBDBBMMKPM);
		JHGDBLBNBAK.text = CJHOKEMBKMF.PBLEOLLEPFM;
	}

	private void LKBAAJMEKFO(GameObject PJIBLJBPEAO)
	{
		PIGNLHOKLHJ = CJHOKEMBKMF;
		MFDGDPIOKFO();
	}

	private void DDBHKMCIAFC(GameObject PJIBLJBPEAO)
	{
		KBFHKGOLKCE.POBGIKNJNHE(new HJGCGGAPJOO.HBNOENCJMJO((uint)HOMJKCMHFCE.FKPHOLEIBBK(LIBJHDKCLGM.NLDIEBOKMDP).get_Item(0).IMJMMNPMIEH, LIBJHDKCLGM));
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		HJPCHFAGFPM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSlc_Currency");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		BPONGNCGKKB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Banner");
		GPKHIHDGBNO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StoreName");
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		ELNIFPGLPPO = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList_Item");
		ABPELBDGDDL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Money");
		HBKALKAHNIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MoneyLine");
		GMDNGJAEOBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cost");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		KPLMBLGFGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount");
		NLCPIPOFGGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hot");
		GPODBHLHPDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Recommend");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		IPIKCNCHHGC = EBPOFLJGDIC.GMBACJEEACH<Component>("mAnimator_Switch");
		KGDHIMANOEB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PriceMoney");
		DFAKDOIGNLB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PriceCost");
		PLBJEPNIECL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Money");
		HNCECJCGPHD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Cost");
		BIDJKONIEIL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Money");
		BGEDBKPHFGC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Cost");
		ALMDGALNGOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PriceMoneyBase");
		JHGDBLBNBAK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PriceCostBase");
		JPIDCEPDCAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSellout");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		GNAPAAFLBIM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_DiscountTicket");
		PPMDFHMGJJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_DiscountTicket");
		LNEJPONACNL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_DiscountTicket");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		LGKCGGMGLAH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon_1");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DPFPGPIKACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon_1");
		GHAHPDCFJOK = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon_1");
	}

	private void DEHBKDCEJAK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JBPKCCPHNCO();
	}

	private void MFDGDPIOKFO()
	{
		PLBJEPNIECL.interactable = FKPICAEGGEI != GEFIEKLMCHL.ODKBAMLOAGJ;
		HNCECJCGPHD.interactable = FKPICAEGGEI != CJHOKEMBKMF.ODKBAMLOAGJ;
		BIDJKONIEIL.SetTrigger((FKPICAEGGEI == GEFIEKLMCHL.ODKBAMLOAGJ) ? "Disabled" : "Normal");
		BGEDBKPHFGC.SetTrigger((FKPICAEGGEI == CJHOKEMBKMF.ODKBAMLOAGJ) ? "Disabled" : "Normal");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		PIENLHHAGHK = false;
		if (MMCIMBBDCPD.CEGOMBCLFEM is IEKDLMKLIJL iEKDLMKLIJL)
		{
			AEMNBFLDPLA = iEKDLMKLIJL.PKHLELKHHIC;
			ANAMAJMJKBF = iEKDLMKLIJL.JHACCJGBIGH;
			LIBJHDKCLGM = AEMNBFLDPLA.NDNLKANMBJF();
		}
		KEOEILAFIEH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		NNCDDILDEHO();
		JBPKCCPHNCO();
		ELNIFPGLPPO.FNDPOPNPFMI = IMEGMNLEKDE;
		ELNIFPGLPPO.PLPAJEHLGFB = IBKHNIKNMJB;
		CEKCHDFLCKG();
		Singleton<MessageSystemEx>.Instance.AddListener(1381u, CJOOFPOCMDN);
		Singleton<MessageSystemEx>.Instance.AddListener(130004u, DEHBKDCEJAK);
	}

	private void LJNMAOGNHPP(GameObject PJIBLJBPEAO)
	{
		PIGNLHOKLHJ = GEFIEKLMCHL;
		MFDGDPIOKFO();
	}

	private void CEKCHDFLCKG()
	{
		if (AEMNBFLDPLA != null && LIBJHDKCLGM != null)
		{
			ELNIFPGLPPO.NDHGHLJMJKB = AEMNBFLDPLA.HNBNOGKEIIL.Count;
			ELNIFPGLPPO.OOBMAFNFHCM();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override bool DLMENDMGKHG()
	{
		return Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<CBLKCEHEMLA>(LODPNJFOIBN.UIStoreWeaponSkinSuiteBuyDialog) == this;
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	private void JBPKCCPHNCO()
	{
		if (AEMNBFLDPLA == null || LIBJHDKCLGM == null)
		{
			return;
		}
		GPKHIHDGBNO.text = LIBJHDKCLGM.MOLMKCBPIAH.EFBNCCHMFCE;
		JLANDIPLNBF.text = LIBJHDKCLGM.CBKAMNBKFLA.EFBNCCHMFCE;
		BPONGNCGKKB.sprite = APCFNMEIDEM.NHGGKBLHKCC("WeaponSet/Img_" + LIBJHDKCLGM.GPCAEFFCAME + "_Dialog");
		DHCEEFBBIEA();
		PLBJEPNIECL.transform.parent.KJKHOEOBEPE(!AEMNBFLDPLA.NGIAOPAAMNG());
		EKLHLCICAGO.transform.parent.KJKHOEOBEPE(!AEMNBFLDPLA.NGIAOPAAMNG());
		HLBCLDBCECP.transform.parent.KJKHOEOBEPE(!AEMNBFLDPLA.NGIAOPAAMNG());
		JPIDCEPDCAO.KJKHOEOBEPE(AEMNBFLDPLA.NGIAOPAAMNG());
		GNAPAAFLBIM.KJKHOEOBEPE(JLDANEKNAAH: false);
		EHFHBACJHIG?.PKBKGFGNFBL(null);
		GMALPIDMFKE gMALPIDMFKE = AEMNBFLDPLA.KFLGEBPKECI();
		if (gMALPIDMFKE == GMALPIDMFKE.DiscountTicket)
		{
			GNAPAAFLBIM.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (EHFHBACJHIG == null)
			{
				EHFHBACJHIG = new OHIHBBAEOBM(GNAPAAFLBIM.JBJILGPFMHJ());
				EHFHBACJHIG.AKOHACININD(KCOOEMHDNNA);
				EHFHBACJHIG.NKKEJDKGIKJ(BBIDFCCAKMM: true);
			}
			EHFHBACJHIG.PKBKGFGNFBL(AEMNBFLDPLA);
			GEFIEKLMCHL.PJFHEMCFMOC = EHFHBACJHIG.IGCFMDGKKEH;
			CJHOKEMBKMF.PJFHEMCFMOC = EHFHBACJHIG.IGCFMDGKKEH;
		}
		else
		{
			KCOOEMHDNNA(HAMJCPFIONN: false);
		}
		CBABOGICKJC();
		PIGNLHOKLHJ = (GEFIEKLMCHL.CFACBHFGIJJ ? GEFIEKLMCHL : CJHOKEMBKMF);
		MFDGDPIOKFO();
	}

	private void EAIELJDFLDI()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(HLBCLDBCECP).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(EKLHLCICAGO).onClick = MPDFHKBEHBP;
		ButtonEventTriggerListener.GMBACJEEACH(PLBJEPNIECL).onClick = LJNMAOGNHPP;
		ButtonEventTriggerListener.GMBACJEEACH(HNCECJCGPHD).onClick = LKBAAJMEKFO;
		ButtonEventTriggerListener.GMBACJEEACH(CLGCPGOHAND).onClick = DDBHKMCIAFC;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JBPKCCPHNCO();
	}

	private void CJOOFPOCMDN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private void DHCEEFBBIEA()
	{
		GPODBHLHPDP.KJKHOEOBEPE(AEMNBFLDPLA.PAIJGOBEIGO);
		NLCPIPOFGGN.KJKHOEOBEPE(AEMNBFLDPLA.IIDGNIKJDOP);
		OKLDBLBAHGG.KJKHOEOBEPE(AEMNBFLDPLA.CCOBLPIKEFE);
		AEAEMNGPIFA.text = AEMNBFLDPLA.OEMMIPHLAGD;
		PPMDFHMGJJI.KJKHOEOBEPE(JLDANEKNAAH: false);
		KPLMBLGFGHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		switch (AEMNBFLDPLA.KFLGEBPKECI())
		{
		case GMALPIDMFKE.DiscountTicket:
		{
			PPMDFHMGJJI.KJKHOEOBEPE(JLDANEKNAAH: true);
			long num = AEMNBFLDPLA.ODNGELELIJA();
			if (num >= 0)
			{
				TimeSpan lFKBGHAIOAA = TimeSpan.FromSeconds(num);
				string text = Singleton<OILGONAIODM>.Instance.GOEHHCNAMDM(lFKBGHAIOAA);
				LNEJPONACNL.text = HOMJKCMHFCE.OEFJKLGKDEC(279054, text);
			}
			break;
		}
		case GMALPIDMFKE.Default:
			KPLMBLGFGHB.KJKHOEOBEPE(AEMNBFLDPLA.JOPFAHLGKHJ || AEMNBFLDPLA.OBEKMJGNOBK);
			IJEJOMCEIAJ.MEIHNLPJNHI(MCKDIJJNMLD, AEMNBFLDPLA);
			break;
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void KCOOEMHDNNA(bool HAMJCPFIONN)
	{
		GEFIEKLMCHL.PJFHEMCFMOC = HAMJCPFIONN;
		CJHOKEMBKMF.PJFHEMCFMOC = HAMJCPFIONN;
		CBABOGICKJC();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JBPKCCPHNCO();
	}

	public CBLKCEHEMLA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 3;
		/*Error near IL_0005: Unknown opcode: 0xC1*/;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < AEMNBFLDPLA.HNBNOGKEIIL.Count && OIAPNLFMIFI.DMLAAAJAFLL is MJHJCPICCOD mJHJCPICCOD)
		{
			MPCAEBJJGFD mPCAEBJJGFD = AEMNBFLDPLA.HNBNOGKEIIL.get_Item(JFDBEBMJNEE);
			mJHJCPICCOD.OEFDOBHINHI((uint)mPCAEBJJGFD.IMJMMNPMIEH, mPCAEBJJGFD.INBEPFFJIJG, 0L);
		}
	}
}
