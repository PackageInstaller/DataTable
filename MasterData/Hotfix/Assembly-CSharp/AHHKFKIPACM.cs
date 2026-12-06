using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AHHKFKIPACM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Tuple<int, bool, bool, bool> IPCJOCKCPFK;

	private PFNHLFIJGDG[] BBJBLFPMNDE;

	private const int NPEIFNJGJLJ = 3;

	private List<string> JHHOAFNOCCJ = new List<string> { "Darkzone/Icon_AttackBenefit_Behind", "Darkzone/Icon_AttackBenefit_Cover", "Darkzone/Icon_AttackBenefit_BestDistance" };

	private List<int> FHCBLPFHCBP = new List<int> { 903466, 903467, 903468 };

	private LuaBindingNew EBPOFLJGDIC;

	private Animator OELDFBBGJDO;

	private Text FOKIHHLGAAI;

	private ScrollListChild OADGAHEFKBP;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < BBJBLFPMNDE.Length; i++)
		{
			BBJBLFPMNDE[i]?.BNMIMODLHDJ();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void GFMFPBDIBDH(int JFDBEBMJNEE, bool IDJOLHPECMD)
	{
		if (JFDBEBMJNEE < 3 && IDJOLHPECMD)
		{
			PFNHLFIJGDG pFNHLFIJGDG = BBJBLFPMNDE[JFDBEBMJNEE];
			if (pFNHLFIJGDG == null)
			{
				pFNHLFIJGDG = new PFNHLFIJGDG();
				GameObject jKMODABLHPC = AGAKLCLLJEN.KELFAFLJCMA(OADGAHEFKBP.childItem.gameObject, OADGAHEFKBP.transform);
				pFNHLFIJGDG.GDCNKNLNPAN(AGAKLCLLJEN.HFDJAMHIMAA<LuaBindingNew>(jKMODABLHPC));
				BBJBLFPMNDE[JFDBEBMJNEE] = pFNHLFIJGDG;
			}
			pFNHLFIJGDG.PKBKGFGNFBL(APCFNMEIDEM.GAAKIGODILO(JHHOAFNOCCJ.get_Item(JFDBEBMJNEE)), HOMJKCMHFCE.OEFJKLGKDEC(FHCBLPFHCBP.get_Item(JFDBEBMJNEE)));
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OELDFBBGJDO = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_AttackDialog");
		FOKIHHLGAAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AttType");
		OADGAHEFKBP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTran_AttackItemRoot");
	}

	public AHHKFKIPACM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
		BBJBLFPMNDE = new PFNHLFIJGDG[3];
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IPCJOCKCPFK = (Tuple<int, bool, bool, bool>)MMCIMBBDCPD.CEGOMBCLFEM;
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		AGAKLCLLJEN.AJCJJBBPHFH(OELDFBBGJDO, "Switch", IPCJOCKCPFK.Item1);
		bool flag = IPCJOCKCPFK.Item1 == 0;
		AGAKLCLLJEN.FPNPPHIPMGF(OADGAHEFKBP.gameObject, flag);
		if (flag)
		{
			bool item = IPCJOCKCPFK.Item2;
			bool item2 = IPCJOCKCPFK.Item3;
			bool item3 = IPCJOCKCPFK.Item4;
			GFMFPBDIBDH(0, item);
			GFMFPBDIBDH(1, item2);
			GFMFPBDIBDH(2, item3);
		}
	}
}
