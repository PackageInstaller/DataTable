using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LPFJDGEEENO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CAAGJNDBMKD
	{
		public List<IPBMGBAOIHH.GKEKIPEOKAJ> NGJCEMGOABF;

		public bool FJHIADICLKM;

		public Action JJKNCOLEFOO;

		public CAAGJNDBMKD()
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

	private List<IPBMGBAOIHH.GKEKIPEOKAJ> PAADKILBFMN;

	private List<int> BNGBFFBHEJJ = new List<int>();

	private CAAGJNDBMKD PIHNHAGCCOM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController DHFELOPCHBM;

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		MMENEJOFHGA iMBDBDFDNLH = new MMENEJOFHGA(BPNAMLNEDMJ.HEBBAPGFALO);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		BNGBFFBHEJJ.Clear();
		DHFELOPCHBM.NDHGHLJMJKB = PAADKILBFMN.Count;
		DHFELOPCHBM.OOBMAFNFHCM();
		if (!PIHNHAGCCOM.FJHIADICLKM)
		{
			return;
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPNAMLNEDMJ) =>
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
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		DHFELOPCHBM = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpChList");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BKLNOBHICGJ();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		Singleton<IPBMGBAOIHH>.Instance.PAADKILBFMN.Clear();
		DHFELOPCHBM.BONEDDNPILJ -= BONEDDNPILJ;
		DHFELOPCHBM.CHMBEHKCGJE(0);
		base.FALCDMCOLAO();
		PIHNHAGCCOM.JJKNCOLEFOO?.Invoke();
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

	[CompilerGenerated]
	private void HBGNIIBGBPC(GameObject PJIBLJBPEAO)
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

	private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL)
	{
		for (int i = 0; i < PAADKILBFMN.Count; i++)
		{
			if (!BNGBFFBHEJJ.Contains(i))
			{
				BNGBFFBHEJJ.Add(i);
			}
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem BPNAMLNEDMJ)
	{
		MMENEJOFHGA mMENEJOFHGA = BPNAMLNEDMJ.DMLAAAJAFLL as MMENEJOFHGA;
		mMENEJOFHGA.PKBKGFGNFBL(PAADKILBFMN.get_Item(JFDBEBMJNEE));
		if (!BNGBFFBHEJJ.Contains(JFDBEBMJNEE))
		{
			BNGBFFBHEJJ.Add(JFDBEBMJNEE);
			mMENEJOFHGA.JCAGGFOAOOJ();
		}
	}

	private void BKLNOBHICGJ()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = (GameObject PJIBLJBPEAO) =>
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
		};
		DHFELOPCHBM.FNDPOPNPFMI = KFPHNKPNIPP;
		DHFELOPCHBM.PLPAJEHLGFB = IBKHNIKNMJB;
		DHFELOPCHBM.BONEDDNPILJ += BONEDDNPILJ;
	}

	public LPFJDGEEENO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		PAADKILBFMN = BLBAOLKJKLI.CEGOMBCLFEM as List<IPBMGBAOIHH.GKEKIPEOKAJ>;
		PIHNHAGCCOM = BLBAOLKJKLI.CEGOMBCLFEM as CAAGJNDBMKD;
		PAADKILBFMN = PIHNHAGCCOM.NGJCEMGOABF;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void PEHKBEBGHKP(object BPNAMLNEDMJ)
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
}
