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

public class DKLBKDNLHCJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Transform OBLKPLGIHBM;

	private List<EOICOPLMKAL> FFHAFGCCHHG;

	private ComScreenItemV2Gun PADBMGPLEPK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Text ALECGJNLLNK;

	private Text LDIMAGLOLCN;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button KIMPAGMMMCC;

	private Button MHEFLNCCLNO;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild EIOLKJPFNDD;

	private SuperGridScrollerController GDIDFGPCENB;

	private RectTransform POOHDDMMMLJ;

	private Image DFPALKFMADL;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform KNGFDEPDMFJ;

	private TextImgColorList FDBBOPGJFGJ;

	private Text BFJFLDAMIPC;

	private Image GCLAMIDCKEG;

	private GFButton GMDDCNNIBMO;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void EKIFFOHJCLB()
	{
		FFHAFGCCHHG?.Clear();
		FFHAFGCCHHG = new List<EOICOPLMKAL>(Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK());
		FFHAFGCCHHG = ((IEnumerable<EOICOPLMKAL>)FFHAFGCCHHG).OrderBy((Func<EOICOPLMKAL, int>)checked((EOICOPLMKAL o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (long)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x77*/;
		})).ThenByDescending((Func<EOICOPLMKAL, uint>)((EOICOPLMKAL o) =>
		{
			/*Error: Unknown opcode: 0x24*/;
		})).ThenByDescending((Func<EOICOPLMKAL, int>)((EOICOPLMKAL o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFF*/;
		}))
			.ThenBy((EOICOPLMKAL o) => o.OMPKIALFHKL)
			.ToList();
		FFHAFGCCHHG.AddRange(Singleton<JPNCPBHPNLA>.Instance.NMOAAEPELKA);
		GDIDFGPCENB.FNDPOPNPFMI = IMEGMNLEKDE;
		GDIDFGPCENB.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void IBKHNIKNMJB(int LMOJOLOLOCJ, LoopGridViewItem FJBGLHBOJJI)
	{
		BKKGACKOHHE bKKGACKOHHE = FJBGLHBOJJI.DMLAAAJAFLL as BKKGACKOHHE;
		EOICOPLMKAL eOICOPLMKAL = FFHAFGCCHHG.get_Item(LMOJOLOLOCJ);
		bKKGACKOHHE.NHICBKADMAO(eOICOPLMKAL, CFHIPHDPNFF);
		string eFAOABPGIJN = HOMJKCMHFCE.OEFJKLGKDEC(400084, eOICOPLMKAL.PIGLACPFJPI, EOICOPLMKAL.KFNCBFBNPHH);
		if (!eOICOPLMKAL.AFJBHENALFN)
		{
			bKKGACKOHHE.OFDJOIFNJJO(eFAOABPGIJN);
		}
	}

	private void PKBKGFGNFBL()
	{
		GAPBBEOBNKF.text = HOMJKCMHFCE.OEFJKLGKDEC(400004, Singleton<MAIACLPCDLN>.Instance.JFGFLKDIIEG.CBLHHMLLKCE.ToString());
		long num = Singleton<MAIACLPCDLN>.Instance.EMPJOMGHPDH;
		uint num2 = Singleton<MAIACLPCDLN>.Instance.JGIEOIGBKGA.GOLBJICPKEE;
		string text = ((num >= num2) ? ("<color=#F0AF14>" + num + "</color>") : ("<color=#FF5E41>" + num + "</color>"));
		string text2 = HOMJKCMHFCE.OEFJKLGKDEC(400084, text, num2);
		BFJFLDAMIPC.text = text2;
		DFPALKFMADL.fillAmount = Singleton<MAIACLPCDLN>.Instance.NLHNOMGDCDH;
		DFPALKFMADL.color = ((Math.Abs(DFPALKFMADL.fillAmount - 1f) < 1E-06f) ? FDBBOPGJFGJ.ImageColor.get_Item(1) : FDBBOPGJFGJ.ImageColor.get_Item(0));
		bool flag = Singleton<MAIACLPCDLN>.Instance.IDGJGFOCDPD;
		POOHDDMMMLJ.KJKHOEOBEPE(flag);
		KIMPAGMMMCC.transform.parent.KJKHOEOBEPE(!flag && Singleton<MAIACLPCDLN>.Instance.AIFENDEHCOM);
		KIFDANJGOBA kIFDANJGOBA = Singleton<MAIACLPCDLN>.Instance.JGIEOIGBKGA;
		uint num3 = kIFDANJGOBA.OPALIHJECHF.OMLJOLDNBOE[0];
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num3);
		int num4 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num3, 0L);
		uint num5 = kIFDANJGOBA.OPALIHJECHF.DNKINNAGKKE[0];
		bool flag2 = num4 >= num5;
		OBLKPLGIHBM.KJKHOEOBEPE((!flag && Singleton<MAIACLPCDLN>.Instance.AIFENDEHCOM) & flag2);
		MHEFLNCCLNO.transform.parent.KJKHOEOBEPE(!flag && !Singleton<MAIACLPCDLN>.Instance.AIFENDEHCOM);
		string text3 = MHCKECCEIAH.DCGHMCOFJIE(num4);
		string text4 = MHCKECCEIAH.DCGHMCOFJIE((int)num5);
		if (!flag2)
		{
			ALECGJNLLNK.text = "<color=#FF5E41>" + text3 + "</color>/" + text4;
		}
		else
		{
			ALECGJNLLNK.text = "<color=#F0AF14>" + text3 + "</color>/" + text4;
		}
		GCLAMIDCKEG.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.HJANMMINPGN);
		LDIMAGLOLCN.text = HOMJKCMHFCE.OEFJKLGKDEC(400062, Singleton<MAIACLPCDLN>.Instance.EMPJOMGHPDH, EOICOPLMKAL.KFNCBFBNPHH * Singleton<JPNCPBHPNLA>.Instance.ADOHHHDJEMC.Count);
		GDIDFGPCENB.NDHGHLJMJKB = FFHAFGCCHHG.Count;
		GDIDFGPCENB.OOBMAFNFHCM();
	}

	private void LDHEBOHNDDC()
	{
		EIOLKJPFNDD.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CFHIPHDPNFF(EOICOPLMKAL DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.AFJBHENALFN)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(400061));
			return;
		}
		EEFCBINIDCE.GOOPFJBOMFB gOOPFJBOMFB = new EEFCBINIDCE.GOOPFJBOMFB();
		gOOPFJBOMFB.EOICOPLMKAL = DMLAAAJAFLL;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomChrExpDialog, gOOPFJBOMFB);
	}

	public DKLBKDNLHCJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GMPFHOPKAEN()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomLvInfoDialog);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		Singleton<MAIACLPCDLN>.Instance.BFGDLCJNHGK();
		PKBKGFGNFBL();
	}

	private void BDKNOKGCHKB()
	{
		IFKFMAKFBGJ();
	}

	[CompilerGenerated]
	private void LIFKGPPHNPF(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloc 192 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		KIMPAGMMMCC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLvUp");
		MHEFLNCCLNO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnInfo");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EIOLKJPFNDD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpScreen");
		GDIDFGPCENB = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpAchievementList");
		POOHDDMMMLJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LvMax");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		KNGFDEPDMFJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AchievementList");
		FDBBOPGJFGJ = EBPOFLJGDIC.GMBACJEEACH<TextImgColorList>("mTextImgColorList_ProgressBar");
		BFJFLDAMIPC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExpNum");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		GMDDCNNIBMO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Num");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PKBKGFGNFBL();
	}

	[CompilerGenerated]
	private void NEHFPIMPMEK(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloc 192 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IFKFMAKFBGJ();
		PKBKGFGNFBL();
	}

	private void IFKFMAKFBGJ()
	{
		int count = FFHAFGCCHHG.Count;
		GDIDFGPCENB.NDHGHLJMJKB = count;
		GDIDFGPCENB.OOBMAFNFHCM();
		OBOEPKHJEBJ.KJKHOEOBEPE(FFHAFGCCHHG.Count == 0);
		KNGFDEPDMFJ.KJKHOEOBEPE(FFHAFGCCHHG.Count != 0);
		GDIDFGPCENB.ABIEAFHLELM = 1f;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		EKIFFOHJCLB();
		LDHEBOHNDDC();
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		PKBKGFGNFBL();
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomChrEnterPanel);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(KIMPAGMMMCC.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloc 192 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MHEFLNCCLNO.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldloc 192 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GMDDCNNIBMO.gameObject).onClick = (GameObject go) =>
		{
			uint num = Singleton<MAIACLPCDLN>.Instance.JGIEOIGBKGA.OPALIHJECHF.OMLJOLDNBOE[0];
			NLMJDPDDGON.JLKLAKGIIAK(LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num), 0, BIOLIGKLMKG: false, NHFOLONOJIO: false, 0uL);
		};
		OBLKPLGIHBM = KIMPAGMMMCC.transform.Find("Root/Trans_RedPoint");
	}
}
