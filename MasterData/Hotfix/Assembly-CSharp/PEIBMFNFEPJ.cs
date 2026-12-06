using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PEIBMFNFEPJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Button MDOKDHOMPNJ;

	private ScrollListChild JOKCHHEMMMA;

	private SuperGridScrollerController GOHHAFLNAGG;

	private void CIBHKKGJLFC()
	{
		int iMBDBDFDNLH = (int)GHOHHGNBOBH();
		GOHHAFLNAGG.FNDPOPNPFMI = (LoopGridViewItem FDMMKGKDJHI) =>
		{
			IMEGMNLEKDE(FDMMKGKDJHI);
		};
		GOHHAFLNAGG.PLPAJEHLGFB = (int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI) =>
		{
			IBKHNIKNMJB(JFDBEBMJNEE, FDMMKGKDJHI);
		};
		GOHHAFLNAGG.NDHGHLJMJKB = iMBDBDFDNLH;
		GOHHAFLNAGG.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void HGEGKNIDAAD(LoopGridViewItem FDMMKGKDJHI)
	{
		IMEGMNLEKDE(FDMMKGKDJHI);
	}

	[CompilerGenerated]
	private void PMFFHFPNIEH(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		IBKHNIKNMJB(JFDBEBMJNEE, FDMMKGKDJHI);
	}

	protected override void FALCDMCOLAO()
	{
		GOHHAFLNAGG.NDHGHLJMJKB = 0;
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

	private uint GHOHHGNBOBH()
	{
		List<BGLPIEGMLGM> list = LKPKEOCIFAI.FPNGIGMFBFG.GetList();
		return list.get_Item(list.Count - 1).IHCHOJFOAAJ;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		((EPEEMGIEGLN)FDMMKGKDJHI.DMLAAAJAFLL).PKBKGFGNFBL(JFDBEBMJNEE + 1);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		CIBHKKGJLFC();
		uint iMBDBDFDNLH = GHOHHGNBOBH();
		GOHHAFLNAGG.NDHGHLJMJKB = (int)iMBDBDFDNLH;
		GOHHAFLNAGG.OOBMAFNFHCM();
	}

	public PEIBMFNFEPJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		JOKCHHEMMMA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollItem_Element");
		GOHHAFLNAGG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx_List");
	}

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
	}

	private void IMEGMNLEKDE(LoopGridViewItem FDMMKGKDJHI)
	{
		EPEEMGIEGLN iMBDBDFDNLH = new EPEEMGIEGLN(FDMMKGKDJHI.transform);
		FDMMKGKDJHI.DMLAAAJAFLL = iMBDBDFDNLH;
	}
}
