using CommonFrameWork;
using GF2.Message;

public abstract class EHKDLBMHLFP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private AJKNCHEJGEA JDBIKDBIDFG;

	private void PCFANCANBJF()
	{
		if (JDBIKDBIDFG != null)
		{
			JDBIKDBIDFG.OFCHJEBIIKP();
			JDBIKDBIDFG = null;
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		PCFANCANBJF();
		AOGJBPBJKAN();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		EIAEPMGABCM();
		LPIEEBAFLHG();
	}

	private void LPIEEBAFLHG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1416u, IOBFIEHDJFD);
	}

	protected virtual void IOBFIEHDJFD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() == this)
		{
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(260010), (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
	}

	public EHKDLBMHLFP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_0007: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0008: Stack underflow*/ == ((double[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0004: ldloc 45 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ < /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected abstract long DMOHGDOLALP();

	protected virtual void HBAGJAEPFOG(object BPNAMLNEDMJ)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL() == this)
		{
			MessageBox.KMAIKLFCPGD(HOMJKCMHFCE.OEFJKLGKDEC(260007), (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			}, null, MessageBox.MNHIMMPCGOE.eMidBtn);
		}
	}

	private void EIAEPMGABCM()
	{
		if (JDBIKDBIDFG != null)
		{
			JDBIKDBIDFG.OFCHJEBIIKP();
			JDBIKDBIDFG = null;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num2 = DMOHGDOLALP();
		JDBIKDBIDFG = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num2 - num, HBAGJAEPFOG);
	}

	private void AOGJBPBJKAN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1416u, IOBFIEHDJFD);
	}
}
