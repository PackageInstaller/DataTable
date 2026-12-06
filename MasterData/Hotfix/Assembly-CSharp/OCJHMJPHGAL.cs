using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCJHMJPHGAL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private GFDCKLEGEHB LBAGFFMFJLC;

	private List<AKJIOJFGFDE> PPLDMADCBKI;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private VirtualListEx HHBHOBDEICA;

	private ScrollListChild NIDLPPKNIDN;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		LBAGFFMFJLC = (GFDCKLEGEHB)MMCIMBBDCPD.CEGOMBCLFEM;
		PPLDMADCBKI = LBAGFFMFJLC.MDOEPDEILIN.CAAFFJJMOFA;
		AGAKLCLLJEN.IBMAIAPBOFM(GDAFPBPJKPG, GPHNFJHIPEF);
		CPABNECANMF(KeyCode.Escape, GDAFPBPJKPG);
		HHBHOBDEICA.ABEOKLHACPO = JECKHOOJMKA;
		HHBHOBDEICA.PLPAJEHLGFB = LNNAMIFPNPF;
		HHBHOBDEICA.NDHGHLJMJKB = PPLDMADCBKI.Count;
		HHBHOBDEICA.OOBMAFNFHCM();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HHBHOBDEICA = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVir_MakeItemLs");
		NIDLPPKNIDN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTran_ItemRoot");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (LBAGFFMFJLC.MAOHHLJACDI.AIPDJMCNPCP())
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(877, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GPHNFJHIPEF()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	private void LNNAMIFPNPF(int JFDBEBMJNEE, OONLPLPJHMF BHMNPODFCKB)
	{
		AKJIOJFGFDE dMLAAAJAFLL = PPLDMADCBKI.get_Item(JFDBEBMJNEE);
		((PLJGKLOOIPM)BHMNPODFCKB.DMLAAAJAFLL).PKBKGFGNFBL(dMLAAAJAFLL, JFDBEBMJNEE, LBAGFFMFJLC);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		AGAKLCLLJEN.IHDPIKDLLLP(GDAFPBPJKPG, GPHNFJHIPEF);
		HBOFFMCBFLO(KeyCode.Escape);
		LBAGFFMFJLC = null;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private OONLPLPJHMF JECKHOOJMKA()
	{
		OONLPLPJHMF oONLPLPJHMF = new OONLPLPJHMF();
		PLJGKLOOIPM pLJGKLOOIPM = new PLJGKLOOIPM(AGAKLCLLJEN.KELFAFLJCMA(NIDLPPKNIDN.childItem.transform, NIDLPPKNIDN.transform));
		oONLPLPJHMF.DNGMPHCIJAM = pLJGKLOOIPM.IIOABMACGMK.gameObject;
		oONLPLPJHMF.DMLAAAJAFLL = pLJGKLOOIPM;
		return oONLPLPJHMF;
	}

	public OCJHMJPHGAL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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
}
