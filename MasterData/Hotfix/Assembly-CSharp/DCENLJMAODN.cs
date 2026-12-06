using System;
using CommonFrameWork;
using GF2.Message;

public class DCENLJMAODN : EJPIMCCPBIG
{
	private bool PJIOLHLHHBL;

	private bool KBBIHMFKNLD;

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public DCENLJMAODN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		OIMEJMGKMHF oIMEJMGKMHF = OHLLHOPBMBI.DECEDDDPLJD;
		if (oIMEJMGKMHF == null)
		{
			return false;
		}
		switch (oIMEJMGKMHF.PPHBJGEFPIH)
		{
		case OIMEJMGKMHF.BKNMIBNPLEC.IDKBNPCCFEI.Goods:
			KBBIHMFKNLD = true;
			PJIOLHLHHBL = true;
			break;
		case OIMEJMGKMHF.BKNMIBNPLEC.IDKBNPCCFEI.FreshCount:
			PJIOLHLHHBL = true;
			break;
		}
		return true;
	}

	protected override void JDNDCPNFJNA()
	{
		PJIOLHLHHBL = false;
		KBBIHMFKNLD = false;
	}

	protected override void JOHJGKBFNNJ()
	{
		if (PJIOLHLHHBL)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(43019u, KBBIHMFKNLD);
		}
	}
}
