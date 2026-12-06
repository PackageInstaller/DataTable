using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BPFMJDGHJBG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<AGOFPLGPKPD> GBLGNOBFEOG = new List<AGOFPLGPKPD>();

	private int AFAIAHOHDHJ;

	private int BEJDCOAPECO;

	private AJFACHFNALD OGHCEKGBAOC;

	private DFPDMCLOOPC IEPKJEBJOIC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LDIMAGLOLCN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button NMLEDDFACCG;

	private RectTransform INDJIGPILHB;

	private ScrollListChild CAGOOGALKNF;

	private ScrollListChild PJELKAAHGML;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform MKHIDAGGAKH;

	private AutoScrollFade DGCBHFJCAIB;

	private void BECKCELCNCG(GameObject PJIBLJBPEAO)
	{
		if (AFAIAHOHDHJ == 1)
		{
			Singleton<BGOLELMCJCK>.Instance.HMEHIPBNNLL(0u, BBAHFHJFANH);
		}
		else
		{
			Singleton<BGOLELMCJCK>.Instance.CMLPCLLJGDN(0u, HEJGACGKEBN: true, BBAHFHJFANH);
		}
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		GBLGNOBFEOG.get_Item(AFAIAHOHDHJ).LIFGEAPPCNK(NGADOECMJMP: true);
		AFAIAHOHDHJ = JFDBEBMJNEE;
		DLJBHKHHFLG(AFAIAHOHDHJ);
		GBLGNOBFEOG.get_Item(AFAIAHOHDHJ).LIFGEAPPCNK(NGADOECMJMP: false);
		CMKMNMPAKDE.CHHMMJAGMHA();
	}

	private void FNDPOPNPFMI(LoopGridViewItem BPNAMLNEDMJ)
	{
		EHMJGONPHOD iMBDBDFDNLH = new EHMJGONPHOD(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		PJELKAAHGML = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabBtn");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		DGCBHFJCAIB = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mAutoScrollFade_Content");
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		for (int i = 0; i < GBLGNOBFEOG.Count; i++)
		{
			if (i == 0)
			{
				GBLGNOBFEOG.get_Item(i).OHCIPMJEGKO(Singleton<BGOLELMCJCK>.Instance.EKHEACPIBNH() > 0);
			}
			else
			{
				GBLGNOBFEOG.get_Item(i).OHCIPMJEGKO(Singleton<BGOLELMCJCK>.Instance.GFDCJKHNHBL() > 0);
			}
		}
	}

	private void OOHOFPOJEMC()
	{
		for (int i = 0; i < 2; i++)
		{
			FADFLBJMJCN fADFLBJMJCN = new FADFLBJMJCN();
			fADFLBJMJCN.JGHOMMNALCB = i;
			fADFLBJMJCN.MOLMKCBPIAH = HOMJKCMHFCE.OEFJKLGKDEC(390134 + i);
			fADFLBJMJCN.BPNKIHNBAED = JANJCJEIHJC;
			AGOFPLGPKPD item = new AGOFPLGPKPD(PJELKAAHGML.GHHMGPGKEBD(), fADFLBJMJCN);
			GBLGNOBFEOG.Add(item);
		}
	}

	private void DLJBHKHHFLG(int JFDBEBMJNEE)
	{
		NOJAGDBPOCG(JFDBEBMJNEE);
		HLIKNOKKJFB();
	}

	private void NOJAGDBPOCG(int JFDBEBMJNEE)
	{
		int iMBDBDFDNLH = 0;
		switch (JFDBEBMJNEE)
		{
		case 0:
			IEPKJEBJOIC = LKPKEOCIFAI.IBKPDIEEAOB.GetDataById(Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.ECBLNDALGCL);
			iMBDBDFDNLH = IEPKJEBJOIC.BJHIGAPDGBP.Count;
			break;
		case 1:
			OGHCEKGBAOC = LKPKEOCIFAI.JLOFHCEFPPF.GetDataById(Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.CIHGJDLCCFL);
			iMBDBDFDNLH = OGHCEKGBAOC.BJHIGAPDGBP.Count;
			break;
		}
		CMKMNMPAKDE.NDHGHLJMJKB = iMBDBDFDNLH;
		CMKMNMPAKDE.OOBMAFNFHCM();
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

	public BPFMJDGHJBG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void BBAHFHJFANH(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			NOJAGDBPOCG(AFAIAHOHDHJ);
			DLJBHKHHFLG(AFAIAHOHDHJ);
		}
	}

	private void PLPAJEHLGFB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		EHMJGONPHOD eHMJGONPHOD = MHKAFCPGLBK.DMLAAAJAFLL as EHMJGONPHOD;
		switch (AFAIAHOHDHJ)
		{
		case 0:
		{
			BBKEDJFEDDH dataById2 = LKPKEOCIFAI.DCNJCPPIJHJ.GetDataById(IEPKJEBJOIC.BJHIGAPDGBP[AJHOHMNKFJH]);
			eHMJGONPHOD.PKBKGFGNFBL(dataById2, BBAHFHJFANH);
			break;
		}
		case 1:
		{
			KEKJOAGEEFA dataById = LKPKEOCIFAI.HIMDGPCLKID.GetDataById(OGHCEKGBAOC.BJHIGAPDGBP[AJHOHMNKFJH]);
			eHMJGONPHOD.PKBKGFGNFBL(dataById, BBAHFHJFANH);
			break;
		}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < GBLGNOBFEOG.Count; i++)
		{
			GBLGNOBFEOG.get_Item(i).MHEEICBDOEE();
		}
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void HLIKNOKKJFB()
	{
		bool flag = false;
		MFOJJCADFLK.KJKHOEOBEPE(JLDANEKNAAH: (AFAIAHOHDHJ != 0) ? (Singleton<BGOLELMCJCK>.Instance.CLEHBMKFJNH(OGHCEKGBAOC.BJHIGAPDGBP) > Singleton<BGOLELMCJCK>.Instance.GLCKCPJGNOE.Count) : (Singleton<BGOLELMCJCK>.Instance.JPEJABCNHPA(IEPKJEBJOIC.BJHIGAPDGBP) > Singleton<BGOLELMCJCK>.Instance.JCLNOOOAGEN.Count), AAKDAINNPBB: MKHIDAGGAKH);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			AFAIAHOHDHJ = (int)MMCIMBBDCPD.CEGOMBCLFEM;
		}
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		OOHOFPOJEMC();
		JANJCJEIHJC(AFAIAHOHDHJ);
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = BECKCELCNCG;
	}
}
