using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IBKHLINPKHA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class MJOMGGFCJKO
	{
		public HEPFKLCBIDB.IMLEBFEAGAJ FIKPPBBGCNG;

		public bool CHOCCIPMBJC;

		public MJOMGGFCJKO(HEPFKLCBIDB.IMLEBFEAGAJ DJILJDFBFDM, bool HJONFIMEIGH = false)
		{
			FIKPPBBGCNG = DJILJDFBFDM;
			CHOCCIPMBJC = HJONFIMEIGH;
		}
	}

	private EOICOPLMKAL BHADJBBLBDL;

	private PCODPEIDJAH LFKMKHDANDG;

	private HBNAENDIDKG ELJKFODJLCM;

	private MJOMGGFCJKO CNHDMEEHLHO;

	private bool EGEOGAPBBNG;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KFHHCDPCGMJ;

	private Text GKMOCPNDNIE;

	private Text MNPGFBDPMJC;

	private GFButton IEJLLEMLGBL;

	private Image JLAOPHIJGLJ;

	private Text AEAEMNGPIFA;

	private Text NJOIOMNNCEP;

	private Text KHNNBHHBALE;

	private RectTransform MAMDEAANJID;

	private RectTransform DJDBMHMFLJL;

	private RectTransform EDOGGLLBNCF;

	private Button GDAFPBPJKPG;

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		IEJLLEMLGBL.interactable = true;
		MHCKECCEIAH.LAHMENLJLNI(MAMDEAANJID).interactable = true;
		MHCKECCEIAH.DCCGIKDBLPO(IEJLLEMLGBL).onClick = OHJPJBFHBIA;
		MHCKECCEIAH.DCCGIKDBLPO(MHCKECCEIAH.LAHMENLJLNI(MAMDEAANJID)).onClick = NODMPBIEKNK;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = NODMPBIEKNK;
	}

	[CompilerGenerated]
	private void HODJBKILILI(IMHOCDOPHBO ILNNHDBMNMF)
	{
		Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
		HEPFKLCBIDB hEPFKLCBIDB = Singleton<FBMILMFLJFI>.Instance.HPGFOLDMPGP();
		if (hEPFKLCBIDB != null)
		{
			MJOMGGFCJKO cNHDMEEHLHO = CNHDMEEHLHO;
			if (cNHDMEEHLHO != null && cNHDMEEHLHO.FIKPPBBGCNG == HEPFKLCBIDB.IMLEBFEAGAJ.GM)
			{
				hEPFKLCBIDB.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.GM);
			}
			else
			{
				hEPFKLCBIDB.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.Replay);
			}
		}
		Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GEPAPMGJOHF>(LODPNJFOIBN.UIDormGiftPanel)?.HGOHECHPDNE();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BHADJBBLBDL = Singleton<CBKFICBBIIB>.Instance.HBIKIDDDINF();
		LFKMKHDANDG = HOMJKCMHFCE.JCJLGIDCOMG(BHADJBBLBDL.OMPKIALFHKL);
		ELJKFODJLCM = HOMJKCMHFCE.NMLFEMACNPN(BHADJBBLBDL.OMPKIALFHKL);
		JKCEEGNPDOH dataById = LKPKEOCIFAI.JOAHDCIJHAP.GetDataById(BHADJBBLBDL.OMPKIALFHKL, ignoreEmpty: true);
		KFHHCDPCGMJ.text = dataById.KKAHMFDILKN.EFBNCCHMFCE;
		NJOIOMNNCEP.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(300029L).EIMFKKINHMG.EFBNCCHMFCE;
		GKMOCPNDNIE.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		KHNNBHHBALE.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(300030L).EIMFKKINHMG.EFBNCCHMFCE;
		MNPGFBDPMJC.text = LFKMKHDANDG.LOFOELMBDBM.EFBNCCHMFCE;
		JLAOPHIJGLJ.sprite = Singleton<JIHMNDGPNMF>.Instance.NGOEMBEOPEN("Avatar_Half_" + BHADJBBLBDL.KHPNDKKKENF.KDOFGHLOOCC);
		KFHHCDPCGMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (BHADJBBLBDL.GNJKHHNHNDO.LJNEHPNEOLD == 0L)
		{
			AEAEMNGPIFA.text = "--/--/--";
		}
		else
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(BHADJBBLBDL.GNJKHHNHNDO.LJNEHPNEOLD);
			AEAEMNGPIFA.text = $"{dateTime.Year}/{dateTime.Month:D2}/{dateTime.Day:D2}";
		}
		MHCKECCEIAH.LAHMENLJLNI(MAMDEAANJID).interactable = false;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public IBKHLINPKHA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void ODEPAELOGLO()
	{
		Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO ILNNHDBMNMF) =>
		{
			Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
			HEPFKLCBIDB hEPFKLCBIDB = Singleton<FBMILMFLJFI>.Instance.HPGFOLDMPGP();
			if (hEPFKLCBIDB != null)
			{
				MJOMGGFCJKO cNHDMEEHLHO = CNHDMEEHLHO;
				if (cNHDMEEHLHO != null && cNHDMEEHLHO.FIKPPBBGCNG == HEPFKLCBIDB.IMLEBFEAGAJ.GM)
				{
					hEPFKLCBIDB.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.GM);
				}
				else
				{
					hEPFKLCBIDB.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.Replay);
				}
			}
			Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GEPAPMGJOHF>(LODPNJFOIBN.UIDormGiftPanel)?.HGOHECHPDNE();
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		EGEOGAPBBNG = false;
		MHCKECCEIAH.DCCGIKDBLPO(IEJLLEMLGBL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(MHCKECCEIAH.LAHMENLJLNI(MAMDEAANJID)).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KFHHCDPCGMJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Talking");
		GKMOCPNDNIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Player");
		MNPGFBDPMJC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Chr");
		IEJLLEMLGBL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Vow");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		NJOIOMNNCEP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerTitle");
		KHNNBHHBALE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrTitle");
		MAMDEAANJID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpClose");
		DJDBMHMFLJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAvgBg");
		EDOGGLLBNCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBg");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
	}

	private void NODMPBIEKNK(GameObject BPHHALPPCME)
	{
		Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<IONHDDLBOPP>()?.ECGNALNEGOJ();
		Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = false;
		MJOMGGFCJKO cNHDMEEHLHO = CNHDMEEHLHO;
		if (cNHDMEEHLHO != null && cNHDMEEHLHO.FIKPPBBGCNG == HEPFKLCBIDB.IMLEBFEAGAJ.GM)
		{
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: false);
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.HallScene);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(554);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: false);
			Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GEPAPMGJOHF>(LODPNJFOIBN.UIDormGiftPanel)?.HMEDFPFPEAH();
			Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GEPAPMGJOHF>(LODPNJFOIBN.UIDormGiftPanel)?.FCHGPGONDMM(KGLHBNLBMMA: true);
		}
		Singleton<EEDEOLNDCFF>.Instance.JDBNGLNILAF(GNPEIJIEMJM: false);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EGEOGAPBBNG = false;
		CNHDMEEHLHO = MMCIMBBDCPD.CEGOMBCLFEM as MJOMGGFCJKO;
		MJOMGGFCJKO cNHDMEEHLHO = CNHDMEEHLHO;
		if (cNHDMEEHLHO != null && cNHDMEEHLHO.CHOCCIPMBJC)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.CCCEDIBMMAM(0.2f);
			EDOGGLLBNCF.KJKHOEOBEPE(JLDANEKNAAH: false);
			DJDBMHMFLJL.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			EDOGGLLBNCF.KJKHOEOBEPE(JLDANEKNAAH: true);
			DJDBMHMFLJL.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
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

	private void OHJPJBFHBIA(GameObject BPHHALPPCME)
	{
		if (EGEOGAPBBNG)
		{
			return;
		}
		EGEOGAPBBNG = true;
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.AKPGFBCHOBE(0.2f, () =>
		{
			Singleton<FBMILMFLJFI>.Instance.ODCADDIBDKM((IMHOCDOPHBO ILNNHDBMNMF) =>
			{
				Singleton<CBKFICBBIIB>.Instance.LDCLLOCGMFG = true;
				HEPFKLCBIDB hEPFKLCBIDB = Singleton<FBMILMFLJFI>.Instance.HPGFOLDMPGP();
				if (hEPFKLCBIDB != null)
				{
					MJOMGGFCJKO cNHDMEEHLHO = CNHDMEEHLHO;
					if (cNHDMEEHLHO != null && cNHDMEEHLHO.FIKPPBBGCNG == HEPFKLCBIDB.IMLEBFEAGAJ.GM)
					{
						hEPFKLCBIDB.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.GM);
					}
					else
					{
						hEPFKLCBIDB.NGMJEEHJKGB(HEPFKLCBIDB.IMLEBFEAGAJ.Replay);
					}
				}
				Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<GEPAPMGJOHF>(LODPNJFOIBN.UIDormGiftPanel)?.HGOHECHPDNE();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			});
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}
}
