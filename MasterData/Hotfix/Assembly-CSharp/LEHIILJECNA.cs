using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using CommonFrameWork;

public class LEHIILJECNA : Singleton<LEHIILJECNA>
{
	private StringBuilder NPKEFLMFLGG = new StringBuilder();

	private int NFHCAAPNAOO;

	private Dictionary<ADJENHEKGOC, StackTrace> EHPKOBJGMNF = new Dictionary<ADJENHEKGOC, StackTrace>();

	private MLGCBFDMNPA JNENHIICPIH;

	private COFKOADEIAK EDKMOENJOMF;

	private FPKJNKJODNN LKNGDJIPFGE;

	private FPKJNKJODNN LMLKFPMJJLE;

	private static object BLENLANKFOL = new object();

	private NCCLPIIAMKC MANBKBBEAHO = new NCCLPIIAMKC(1f);

	private GKCCEBEOHDF PCJMGBCAPMD;

	public GKCCEBEOHDF DNCDOHPJJLF => PCJMGBCAPMD;

	private void AHLJGPJPEDP(GKCCEBEOHDF JDLAIKFGICN)
	{
		lock (BLENLANKFOL)
		{
			PCJMGBCAPMD = JDLAIKFGICN;
		}
	}

	private void AGOFLAANGMF(MLGCBFDMNPA LBAGFFMFJLC)
	{
		COFKOADEIAK cOFKOADEIAK = (COFKOADEIAK)LBAGFFMFJLC.LEADNIFHFPD;
		LKNGDJIPFGE = cOFKOADEIAK.AKKOFPMMLNN;
	}

	private void GKAOBCKFDOC()
	{
	}

	[Conditional("UNITY_EDITOR")]
	private void BKBJJBJEGAE()
	{
	}

	private void LGOCBJGDAHP(FPKJNKJODNN HBDENOOILBE)
	{
	}

	private unsafe void IBDCOHPBJEK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xFB*/;
	}

	[Conditional("UNITY_EDITOR")]
	private void LBNFHDLLNNO()
	{
	}

	[Conditional("UNITY_EDITOR")]
	private void FNDFDGOGJGH(ADJENHEKGOC MIDNFOKJBLK)
	{
		StackTrace value = new StackTrace();
		EHPKOBJGMNF.set_Item(MIDNFOKJBLK, value);
	}

	public void GCOIBHGFMOC()
	{
	}

	private void JDINOEMHHEB(FPKJNKJODNN HAIOIODFIDE)
	{
	}

	public void OFCHJEBIIKP()
	{
		GKAOBCKFDOC();
	}

	public unsafe void MHDJBJPOMJB()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xFB*/;
	}

	private void GHDDOPKKEKD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((StageSide)DKMPBDOFJNA.PGLIFEADPLM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
		{
			GKAOBCKFDOC();
		}
	}

	private void GANPMHJMGFM(INNEPKDCCGK LBAGFFMFJLC)
	{
	}

	private unsafe FPKJNKJODNN LLGFMNANJDO()
	{
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		uint num = *(uint*)(nint)/*Error near IL_0006: Stack underflow*/;
		if (1 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (num != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(long*)(nint)/*Error near IL_000b: Stack underflow*/;
		/*Error: End of method reached without returning.*/;
	}

	public void NPDMGKJOMDO(MLGCBFDMNPA LBAGFFMFJLC)
	{
	}

	public void Update()
	{
		switch (PCJMGBCAPMD)
		{
		case GKCCEBEOHDF.Init:
		case GKCCEBEOHDF.TakeSnapshot:
		case GKCCEBEOHDF.TakeSnapshotFinished:
		case GKCCEBEOHDF.RestoreSnapshot:
		case GKCCEBEOHDF.Estimate:
		case GKCCEBEOHDF.Finished:
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	private bool ABHKGPEFKNN()
	{
		if (LKNGDJIPFGE != null && LKNGDJIPFGE.HDLLEENHECA.StageInto != null)
		{
			return LKNGDJIPFGE.HDLLEENHECA.StageStart != null;
		}
		return false;
	}
}
