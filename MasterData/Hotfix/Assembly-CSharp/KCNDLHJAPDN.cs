using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCNDLHJAPDN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class DJACKJOEMAB
	{
		public CLHFHGJABNF data;

		internal void BICOMKGPMGH(CLHFHGJABNF gunCharacterData)
		{
			CIAABPGHFNA.KFFOEIHKPHL kFFOEIHKPHL = new CIAABPGHFNA.KFFOEIHKPHL();
			kFFOEIHKPHL.AEHOBKJIEPP.AddRange(Singleton<DMDCDBLCFBL>.Instance.BLFNAHEDFHP(data.NLCEOGLCJCH));
			for (int i = 0; i < kFFOEIHKPHL.AEHOBKJIEPP.Count; i++)
			{
				if (kFFOEIHKPHL.AEHOBKJIEPP.get_Item(i).BJHIGAPDGBP == data.BJHIGAPDGBP)
				{
					kFFOEIHKPHL.INLLLLLKLDA = i;
					break;
				}
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrPanelV2, kFFOEIHKPHL);
		}

		public DJACKJOEMAB()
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

	private List<CLHFHGJABNF> BHHFHOIMIOI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private SuperGridScrollerController PHKPFJOBJFJ;

	private ScrollListChild FAALMOIFKAC;

	private CanvasGroup IPGPPIHIHAM;

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		PHKPFJOBJFJ = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx_AchievementList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		IPGPPIHIHAM = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_AchievementList");
	}

	private void KFPHNKPNIPP(LoopGridViewItem FJBGLHBOJJI)
	{
		KGNLPFBOOGI iMBDBDFDNLH = new KGNLPFBOOGI(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA.gameObject).onClick = (GameObject x) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIArchivesCenterChrEnterPanelV2);
		};
		MHCKECCEIAH.DCCGIKDBLPO(EOEFCKDNDBN.gameObject).onClick = (GameObject x) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		BHHFHOIMIOI = Singleton<DMDCDBLCFBL>.Instance.BNPHKMLAKOL();
		PHKPFJOBJFJ.FNDPOPNPFMI = KFPHNKPNIPP;
		PHKPFJOBJFJ.PLPAJEHLGFB = IBKHNIKNMJB;
		PHKPFJOBJFJ.NDHGHLJMJKB = BHHFHOIMIOI.Count;
		PHKPFJOBJFJ.OOBMAFNFHCM();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public KCNDLHJAPDN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		PHKPFJOBJFJ.OOBMAFNFHCM();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		DJACKJOEMAB CS_0024_003C_003E8__locals4 = new DJACKJOEMAB();
		CS_0024_003C_003E8__locals4.data = BHHFHOIMIOI.get_Item(JFDBEBMJNEE);
		((KGNLPFBOOGI)FDMMKGKDJHI.DMLAAAJAFLL).PKBKGFGNFBL(CS_0024_003C_003E8__locals4.data, JFDBEBMJNEE, (CLHFHGJABNF gunCharacterData) =>
		{
			CIAABPGHFNA.KFFOEIHKPHL kFFOEIHKPHL = new CIAABPGHFNA.KFFOEIHKPHL();
			kFFOEIHKPHL.AEHOBKJIEPP.AddRange(Singleton<DMDCDBLCFBL>.Instance.BLFNAHEDFHP(CS_0024_003C_003E8__locals4.data.NLCEOGLCJCH));
			for (int i = 0; i < kFFOEIHKPHL.AEHOBKJIEPP.Count; i++)
			{
				if (kFFOEIHKPHL.AEHOBKJIEPP.get_Item(i).BJHIGAPDGBP == CS_0024_003C_003E8__locals4.data.BJHIGAPDGBP)
				{
					kFFOEIHKPHL.INLLLLLKLDA = i;
					break;
				}
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIArchivesCenterChrPanelV2, kFFOEIHKPHL);
		});
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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
}
